document.addEventListener('DOMContentLoaded', function () {
    var form = document.getElementById('mainSearchForm');
    if (!form) return;

    form.addEventListener('submit', function () {
        ['color', 'type', 'rarity'].forEach(function (group) {
            var checked = Array.prototype.slice.call(
                form.querySelectorAll('input[type="checkbox"][name="' + group + '"]:checked')
            ).map(function (cb) { return cb.value; });

            var hidden = document.getElementById('hidden' + group.charAt(0).toUpperCase() + group.slice(1));
            if (hidden) hidden.value = checked.join(',');

            form.querySelectorAll('input[type="checkbox"][name="' + group + '"]').forEach(function (cb) {
                cb.disabled = true;
            });
        });
    });

    var params = new URLSearchParams(window.location.search);
    ['color', 'type', 'rarity'].forEach(function (group) {
        var val = params.get(group);
        if (!val) return;
        val.split(',').forEach(function (v) {
            var cb = form.querySelector('input[type="checkbox"][name="' + group + '"][value="' + v.replace(/"/g, '\\"') + '"]');
            if (cb) cb.checked = true;
        });
    });
});