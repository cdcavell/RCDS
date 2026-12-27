// Starts the Blazor runtime and shows the static failure message when it cannot start.
// Browser interaction only: no RCDS input handling or calculation belongs here.
(() => {
    'use strict';

    // Blazor reports a file that cannot be loaded as an unhandled rejection; the promise from start() then never settles.
    const onRejection = event => showFailure(event.reason);

    const showFailure = error => {
        window.removeEventListener('unhandledrejection', onRejection);
        console.error('The RCDS browser client did not start.', error);
        document.getElementById('startup-status')?.remove();
        document.getElementById('blazor-error-ui').style.display = 'block';
    };

    document.getElementById('startup-retry').addEventListener('click', () => window.location.reload());

    if (typeof WebAssembly === 'undefined') {
        showFailure('WebAssembly is not available in this browser.');
    } else if (typeof Blazor === 'undefined') {
        showFailure('_framework/blazor.webassembly.js did not load.');
    } else {
        window.addEventListener('unhandledrejection', onRejection);
        Blazor.start().then(() => window.removeEventListener('unhandledrejection', onRejection), showFailure);
    }
})();
