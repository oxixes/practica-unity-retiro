mergeInto(LibraryManager.library, {
  RetiroSetPointerCursor: function (on) {
    var canvas = Module.canvas || document.querySelector("#unity-canvas");
    if (canvas) canvas.style.cursor = on ? "pointer" : "";
  },

  RetiroPrefersReducedMotion: function () {
    return window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches ? 1 : 0;
  }
});
