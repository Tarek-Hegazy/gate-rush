mergeInto(LibraryManager.library, {
  GateRushReady: function (screenPtr) {
    window.__gateRushReady = true;
    window.__gateRushScreen = screenPtr ? UTF8ToString(screenPtr) : 'unknown';
  },
  GateRushCaptureParam: function () {
    var m = new RegExp('[?&]capture=([^&]+)').exec(window.location.search);
    if (!m) return 0;
    var s = decodeURIComponent(m[1]);
    var size = lengthBytesUTF8(s) + 1;
    var buf = _malloc(size);
    stringToUTF8(s, buf, size);
    return buf;
  }
});
