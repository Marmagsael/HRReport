window.printElement = function (id, title) {
    var el = document.getElementById(id);
    if (!el) return;
    var w = window.open('', '_blank', 'width=900,height=700');
    if (!w) return;
    w.document.write('<!doctype html><html><head><title>' + title + '</title><style>' +
        'body{font-family:Arial,sans-serif;font-size:12px;margin:24px;color:#111}' +
        'h3{margin:0 0 4px 0;font-size:16px}.sub{margin-bottom:12px;color:#444}' +
        '.row{display:flex;border-bottom:1px solid #999}.row>div{padding:4px 6px;box-sizing:border-box}' +
        '.fw-bold{font-weight:bold;border-bottom:2px solid #000}' +
        '.col-1{width:8.33%}.col-2{width:16.66%}.col-3{width:25%}.col-4{width:33.33%}.d-flex{display:flex}.border-bottom{border-bottom:1px solid #999}' +
        '.p-1{padding:4px 6px;box-sizing:border-box}.border{border:1px solid #999}' +
        '</style></head><body>' + el.innerHTML + '</body></html>');
    w.document.close();
    w.focus();
    setTimeout(function () { w.print(); }, 300);
};

window.printHtml = function (title, html) {
    var w = window.open('', '_blank', 'width=900,height=800');
    if (!w) return;
    w.document.write('<!doctype html><html><head><title>' + title + '</title><style>@page{size:A4;margin:0}html,body{margin:0;padding:0}body{padding:12mm;box-sizing:border-box}</style></head><body>' + html + '</body></html>');
    w.document.close();
    w.focus();
    setTimeout(function () { w.print(); }, 300);
};
