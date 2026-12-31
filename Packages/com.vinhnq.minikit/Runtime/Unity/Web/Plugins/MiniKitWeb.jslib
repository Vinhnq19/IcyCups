mergeInto(LibraryManager.library, {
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
  MiniKitWeb_ListenForHide: function (objectPointer, methodPointer) {
    var objectName = UTF8ToString(objectPointer);
    var methodName = UTF8ToString(methodPointer);
    var tell = function () { SendMessage(objectName, methodName); };
    document.addEventListener('visibilitychange', function () {
      if (document.visibilityState === 'hidden') tell();
    });
    window.addEventListener('pagehide', tell);
  }
});
