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

    // After an update, the browser may still have a script of the previous version, which rejects the new files.
    // Refresh unhashed assets before reloading; keep the failure view available if refreshing fails.
    const unchecked = [
        '_framework/blazor.webassembly.js', '_framework/dotnet.js', '_framework/dotnet.native.js', '_framework/dotnet.runtime.js',
        'css/app.css', 'js/startup.js',
    ];

    const retryButton = document.getElementById('startup-retry');
    const retry = async () => {
        retryButton.disabled = true;
        try {
            const options = { cache: 'reload', signal: AbortSignal.timeout(10000) };
            await Promise.all(unchecked.map(async file => {
                const response = await fetch(file, options);
                if (!response.ok) throw new Error(`Could not refresh ${file}: HTTP ${response.status}`);
                await response.arrayBuffer();
            }));
            window.location.reload();
        } catch (error) {
            console.error('Could not refresh the RCDS browser client. Try again when the connection is available.', error);
            retryButton.disabled = false;
        }
    };

    retryButton.addEventListener('click', retry);

    if (typeof WebAssembly === 'undefined') {
        showFailure('WebAssembly is not available in this browser.');
    } else if (typeof Blazor === 'undefined') {
        showFailure('_framework/blazor.webassembly.js did not load.');
    } else {
        window.addEventListener('unhandledrejection', onRejection);
        Blazor.start().then(() => window.removeEventListener('unhandledrejection', onRejection), showFailure);
    }
})();
