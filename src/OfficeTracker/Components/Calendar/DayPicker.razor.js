// Opens the day picker as a native modal dialog: the page behind becomes inert,
// focus moves inside, and Escape or a click on the backdrop asks .NET to close it.
let current = null;
let opener = null;

export function open(dialog, dotnet) {
  current = dialog;
  opener = document.activeElement;

  dialog.addEventListener('cancel', (event) => {
    event.preventDefault();
    dotnet.invokeMethodAsync('Close');
  });

  dialog.addEventListener('click', (event) => {
    if (event.target !== dialog) {
      return;
    }

    const box = dialog.getBoundingClientRect();
    const inside = event.clientX >= box.left && event.clientX <= box.right
      && event.clientY >= box.top && event.clientY <= box.bottom;
    if (!inside) {
      dotnet.invokeMethodAsync('Close');
    }
  });

  dialog.showModal();
}

// Runs when the picker is disposed, which can be before Blazor removes the element: the dialog is
// closed first, because the page behind it stays inert, and so unfocusable, while it is open.
export function restoreFocus() {
  if (current?.open) {
    current.close();
  }

  if (opener instanceof HTMLElement && opener.isConnected) {
    opener.focus();
  }

  current = null;
  opener = null;
}
