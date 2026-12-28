mergeInto(LibraryManager.library, {
  GateRushReady: function () {
    window.__gateRushReady = true;
    if (typeof window.__gateRushScreens !== 'undefined') {
      window.__gateRushScreens.push(String(UTF8ToString(arguments[0] || 0)));
    }
  }
});
