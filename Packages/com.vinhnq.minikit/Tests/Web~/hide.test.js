// Runs MiniKitWeb.jslib without a browser: node --test "Packages/com.vinhnq.minikit/Tests/Web~/hide.test.js"
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const source = fs.readFileSync(path.join(__dirname, '../../Runtime/Unity/Web/Plugins/MiniKitWeb.jslib'), 'utf8');

function openPage() {
  const page = { told: [], listeners: {} };
  const listen = (type, action) => (page.listeners[type] ??= []).push(action);
  const context = vm.createContext({
    LibraryManager: { library: {} },
    mergeInto: (library, parts) => Object.assign(library, parts),
    UTF8ToString: text => text,
    SendMessage: (objectName, methodName) => page.told.push(`${objectName}.${methodName}`),
    document: { visibilityState: 'visible', addEventListener: listen },
    window: { addEventListener: listen },
  });
  vm.runInContext(source, context);
  page.library = context.LibraryManager.library;
  // The build turns "$Name" in a library into a global called Name.
  for (const name of Object.keys(page.library)) if (name.startsWith('$')) context[name.slice(1)] = page.library[name];
  page.hide = () => {
    context.document.visibilityState = 'hidden';
    page.listeners.visibilitychange.forEach(action => action());
  };
  page.leave = () => page.listeners.pagehide.forEach(action => action());
  return page;
}

test('hiding and leaving the page each tell the game', () => {
  const page = openPage();
  page.library.MiniKitWeb_ListenForHide('GameRoot', 'OnPageHidden');
  page.hide();
  page.leave();
  assert.deepStrictEqual(page.told, ['GameRoot.OnPageHidden', 'GameRoot.OnPageHidden']);
});

test('after the scene was loaded again only the newest watcher is told, once', () => {
  const page = openPage();
  page.library.MiniKitWeb_ListenForHide('Old', 'OnPageHidden');
  page.library.MiniKitWeb_ListenForHide('New', 'OnPageHidden');
  page.hide();
  assert.deepStrictEqual(page.told, ['New.OnPageHidden']);
  page.leave();
  assert.deepStrictEqual(page.told, ['New.OnPageHidden', 'New.OnPageHidden']);
});
