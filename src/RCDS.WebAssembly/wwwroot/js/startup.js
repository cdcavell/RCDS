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

    // After an update, the browser may still have a script of the previous version, which rejects the new files. Loading the page
    // again would use that script again, so first fetch every file that Blazor does not compare with a hash.
    const unchecked = [
        '_framework/blazor.webassembly.js', '_framework/dotnet.js', '_framework/dotnet.native.js', '_framework/dotnet.runtime.js',
        'css/app.css', 'js/startup.js',
    ];

    const retry = async () => {
        try {
            const options = { cache: 'reload', signal: AbortSignal.timeout(10000) };
            await Promise.allSettled(unchecked.map(async file => (await fetch(file, options)).arrayBuffer()));
        } finally {
            window.location.reload();
        }
    };

    document.getElementById('startup-retry').addEventListener('click', retry);

    if (typeof WebAssembly === 'undefined') {
        showFailure('WebAssembly is not available in this browser.');
    } else if (typeof Blazor === 'undefined') {
        showFailure('_framework/blazor.webassembly.js did not load.');
    } else {
        window.addEventListener('unhandledrejection', onRejection);
        Blazor.start().then(() => window.removeEventListener('unhandledrejection', onRejection), showFailure);
    }
})();
