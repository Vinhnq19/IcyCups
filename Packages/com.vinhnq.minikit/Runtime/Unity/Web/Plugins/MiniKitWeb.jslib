mergeInto(LibraryManager.library, {
  // The page outlives the scene: it listens once, and tells whoever asked last.
  $MiniKitWebPage: { tell: null },

  // Answers '+text' when found, '-' when there is none, '!' when the browser refuses (private mode, blocked cookies).
  MiniKitWeb_Read: function (keyPointer) {
    var answer;
    try {
      var text = window.localStorage.getItem(UTF8ToString(keyPointer));
      answer = text === null ? '-' : '+' + text;
    } catch (error) {
      answer = '!';
    }
    var size = lengthBytesUTF8(answer) + 1;
    var buffer = _malloc(size);
    stringToUTF8(answer, buffer, size);
    return buffer;
  },

  MiniKitWeb_Write: function (keyPointer, textPointer) {
    try {
      window.localStorage.setItem(UTF8ToString(keyPointer), UTF8ToString(textPointer));
      return 1;
    } catch (error) {
      return 0;
    }
  },

  MiniKitWeb_Delete: function (keyPointer) {
    try {
      window.localStorage.removeItem(UTF8ToString(keyPointer));
      return 1;
    } catch (error) {
      return 0;
    }
  },

  // Phones can kill a hidden page without another word, so hiding is the last safe moment to save.
  MiniKitWeb_ListenForHide__deps: ['$MiniKitWebPage'],
  MiniKitWeb_ListenForHide: function (objectPointer, methodPointer) {
    var objectName = UTF8ToString(objectPointer);
    var methodName = UTF8ToString(methodPointer);
    var isListening = MiniKitWebPage.tell !== null;
    MiniKitWebPage.tell = function () { SendMessage(objectName, methodName); };
    if (isListening) return;

    document.addEventListener('visibilitychange', function () {
      if (document.visibilityState === 'hidden') MiniKitWebPage.tell();
    });
    window.addEventListener('pagehide', function () { MiniKitWebPage.tell(); });
  }
});
