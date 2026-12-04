// The skin and density picker in the navbar.
// A skin restyles both the EasyData widgets (easydata.skin.<id>.css, from the library) and this
// demo's own page (css/skins/<id>.css). easydata.ui.applySkin() swaps both stylesheets, sets
// data-ed-skin / data-ed-density on <html> and has every grid on the page measure itself again.
// The choice is kept in localStorage; the script in _Layout's <head> applies it on the next page.
(function () {
    var ui = window.easydata && window.easydata.ui;
    var cfg = window.edDemoSkins;
    var picker = document.getElementById('skinPicker');
    if (!picker || !cfg) return;

    if (!ui || !ui.applySkin) {
        // an easydata.js without skins (an older version from the CDN): no picker, and no saved skin
        try { localStorage.removeItem('ed-demo-skin'); localStorage.removeItem('ed-demo-density'); } catch (e) { }
        return;
    }

    var select = document.getElementById('skinSelect');
    var densityButtons = picker.querySelectorAll('[data-density]');

    var groups = { light: 'Light', dark: 'Dark' };
    Object.keys(groups).forEach(function (mode) {
        var group = document.createElement('optgroup');
        group.label = groups[mode];
        ui.builtInSkins.filter(function (s) { return s.mode === mode; }).forEach(function (s) {
            var option = document.createElement('option');
            option.value = s.id;
            option.textContent = s.name;
            group.appendChild(option);
        });
        select.appendChild(group);
    });

    function save(state) {
        try {
            localStorage.setItem('ed-demo-skin', state.skin || '');
            localStorage.setItem('ed-demo-density', state.density);
        } catch (e) { }
    }

    function show() {
        var state = ui.getSkin();
        select.value = state.skin || '';
        if (select.value !== (state.skin || '')) select.value = '';   // an unknown saved skin
        densityButtons.forEach(function (b) {
            b.setAttribute('aria-pressed', String(b.getAttribute('data-density') === state.density));
        });
    }

    function apply(change) {
        return ui.applySkin(Object.assign({
            baseUrl: cfg.libraryBase,
            minified: cfg.minified,
            extraStylesheets: function (skin) { return [cfg.demoBase + skin + '.css']; }
        }, change)).then(function () {
            save(ui.getSkin());
            show();
        });
    }

    select.addEventListener('change', function () { apply({ skin: select.value || null }); });
    densityButtons.forEach(function (b) {
        b.addEventListener('click', function () { apply({ density: b.getAttribute('data-density') }); });
    });

    show();
    picker.hidden = false;
})();
