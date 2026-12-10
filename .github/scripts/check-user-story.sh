#!/usr/bin/env bash
# Passes when a pull request is opened by an exempt author (the repository owner by default)
# or closes an open issue in this repository that carries the user-story label.
# Required environment: GITHUB_TOKEN, REPO (owner/name), PR_NUMBER.
set -euo pipefail

: "${GITHUB_TOKEN:?}" "${REPO:?}" "${PR_NUMBER:?}"
LABEL="${STORY_LABEL:-user-story}"
EXEMPT="${EXEMPT_ASSOCIATIONS-OWNER}"
API="${GITHUB_API_URL:-https://api.github.com}"

api() {
  curl -fsSL \
    -H "Authorization: Bearer $GITHUB_TOKEN" \
    -H "Accept: application/vnd.github+json" \
    -H "X-GitHub-Api-Version: 2022-11-28" \
    "$@"
}

fail() {
  echo "::error::$1"
  echo "$1" >> "${GITHUB_STEP_SUMMARY:-/dev/null}"
  exit 1
}

pr=$(api "$API/repos/$REPO/pulls/$PR_NUMBER")
association=$(jq -r '.author_association' <<< "$pr")

for exempt in $EXEMPT; do
  if [[ "$association" == "$exempt" ]]; then
    echo "Opened by $association; no user story needed."
    exit 0
  fi
done

# Issues named with a closing keyword in the description...
from_body=$(jq -r '.body // ""' <<< "$pr" \
  | grep -oiE '(^|[^[:alnum:]])(close[sd]?|fix(e[sd])?|resolve[sd]?):?[[:space:]]+#[0-9]+' \
  | grep -oE '[0-9]+$' || true)

# ...and issues linked from the pull request's Development sidebar.
owner="${REPO%%/*}"
name="${REPO##*/}"
query='query($owner:String!,$name:String!,$number:Int!){repository(owner:$owner,name:$name){pullRequest(number:$number){closingIssuesReferences(first:25){nodes{number repository{nameWithOwner}}}}}}'
payload=$(jq -n --arg q "$query" --arg owner "$owner" --arg name "$name" --argjson number "$PR_NUMBER" \
  '{query: $q, variables: {owner: $owner, name: $name, number: $number}}')
from_links=$(api -X POST "$API/graphql" --data-binary "$payload" \
  | jq -r --arg repo "$REPO" \
    '.data.repository.pullRequest.closingIssuesReferences.nodes[]? | select(.repository.nameWithOwner == $repo) | .number')

candidates=$(printf '%s\n%s\n' "$from_body" "$from_links" | grep -E '^[0-9]+$' | sort -un || true)
[[ -n "$candidates" ]] || fail "Link an open user story: add 'Closes #<issue number>' to the pull request description."

for number in $candidates; do
  issue=$(api "$API/repos/$REPO/issues/$number" 2> /dev/null) || continue
  if jq -e --arg label "$LABEL" \
    '(has("pull_request") | not) and .state == "open" and any(.labels[]; .name == $label)' <<< "$issue" > /dev/null; then
    echo "User story #$number is open and labelled $LABEL."
    exit 0
  fi
  echo "Issue #$number is not an open user story."
done

fail "None of the linked issues ($(echo $candidates | tr '\n' ' ')) is an open issue labelled '$LABEL'. Open one with the User story template."
