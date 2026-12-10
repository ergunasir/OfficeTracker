FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json nuget.config Directory.Build.props Directory.Packages.props stylecop.json .editorconfig ./
# Restore needs the .razor files: without them the SDK skips the package that ships
# _framework/blazor.web.js, and the published app is never interactive.
COPY src/ src/
RUN dotnet publish src/OfficeTracker/OfficeTracker.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "OfficeTracker.dll"]
