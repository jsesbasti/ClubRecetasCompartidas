// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener('click', (e) => {
    document.querySelectorAll('details[open]').forEach(d => {
        if (!d.contains(e.target)) d.removeAttribute('open');
    });
});

document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') {
        document.querySelectorAll('details[open]').forEach(d => d.removeAttribute('open'));
    }
});

/// Restaurar la posición exacta del scroll tras marcar favorito
window.addEventListener('load', () => {
    const scrollPos = sessionStorage.getItem('scrollPos');
    if (scrollPos !== null) {
        if ('scrollRestoration' in history) {
            history.scrollRestoration = 'manual';
        }
        window.scrollTo({ top: parseInt(scrollPos, 10), behavior: 'instant' });
        sessionStorage.removeItem('scrollPos');
    }
});


