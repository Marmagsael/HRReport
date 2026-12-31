(function () {
    var fallback = { '/12/102': 'Dashboard', '/12/110': 'Quick Links', '/15/502': 'Payroll Entry' };
    var timer = null;

    function norm(p) { return '/' + (p || '').replace(/^\/+|\/+$/g, '').toLowerCase(); }

    function fromMenu() {
        var here = norm(location.pathname);
        var links = document.querySelectorAll('.report-left-menu a[href], a.pf-mini, a.ql-tile');
        for (var i = 0; i < links.length; i++) {
            if (norm(links[i].getAttribute('href')) === here) return (links[i].textContent || '').trim().replace(/\s+/g, ' ');
        }
        return '';
    }

    function pick() {
        var t = fallback[location.pathname.replace(/\/+$/, '')] || fromMenu();
        if (t) return t;
        var h = document.querySelector('#mb-body .card-header h5') || document.querySelector('.card-header h5');
        t = h ? (h.textContent || '').trim() : '';
        return t === '-' ? '' : t;
    }

    function apply() {
        var t = pick();
        if (t && document.title !== t) document.title = t;
    }

    function schedule() {
        if (timer) clearTimeout(timer);
        timer = setTimeout(apply, 150);
    }

    function start() {
        apply();
        new MutationObserver(schedule).observe(document.body, { childList: true, subtree: true, characterData: true });
    }

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', start); else start();
})();
