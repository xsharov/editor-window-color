# Editor Window Color

Tell open Unity projects apart at a glance. A badge on the main toolbar shows the project folder name. Hover over the badge to see the full path.

![Unity 6.3 toolbar with the orange guild-game badge and matching Windows title bar](Documentation~/Images/toolbar.png)

The badge keeps the same color in Play Mode. Unity still tints the rest of the toolbar.

![The badge and title bar retain the same orange while Play Mode is active](Documentation~/Images/play-mode.png)

On Windows 11 the main Editor window and floating windows with native title bars share the badge color. Here is the Package Manager window from the same project.

![Floating Package Manager window with a matching orange title bar](Documentation~/Images/floating-window.png)

**macOS support is experimental.** The package applies the badge color to standard AppKit title bars on the main Editor window and floating windows. It selects a light or dark appearance for contrast. macOS controls the final text color and inactive window effects.

## Install

Requires Unity 6.3 (6000.3) or later. The badge is available across Editor platforms. Native title bar colors are available on Windows 11 and experimentally on macOS.

In **Window → Package Manager**, choose **+ → Install package from git URL** and paste

```text
https://github.com/xsharov/editor-window-color.git#v1.2.0
```

You can also add this entry to `dependencies` in `Packages/manifest.json`.

```json
"com.xsharov.editor-window-color": "https://github.com/xsharov/editor-window-color.git#v1.2.0"
```

For local development, use **Install package from disk** and select this repository's `package.json`.

## Behavior

- The badge appears on the right on first install. Use **Editor Window Color → Project Badge** in the main toolbar menu to show or hide it. Unity saves its visibility with the layout.
- The project folder name determines the color. Letter case and parent directories do not affect it. Different names may share one of 360 hues.
- Text switches between black and white for contrast. Long names are shortened visually and the tooltip retains the full path.
- Only windows in the current Editor process change color. Docked tabs and custom title bars keep their own appearance.
- On macOS, the package looks for AppKit's internal `NSTitlebarView` above the close button. If that view or its backing layer is missing, the window keeps its original appearance. This can vary across macOS versions. The package skips full-screen windows, sheets and file panels when applying colors.
- Removing the package restores the system title bar colors. Batch mode and player builds are unaffected.

## Tests

Add `"testables": ["com.xsharov.editor-window-color"]` at the top level of the consuming project's `Packages/manifest.json` to expose the package tests. Run `XSharov.EditorWindowColor.Editor.Tests` in the EditMode tab of Unity Test Runner.

Run the macOS title bar tests with the main Editor window visible and out of full screen. They check the native layer color, the title bar appearance and restoration after repeated updates. They skip batch mode.
