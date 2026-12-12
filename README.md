# Editor Window Color

Tell open Unity projects apart by the color of their title bars. The main Editor window and floating windows with native Windows title bars share a color derived from the project folder name. Text switches between black and white for contrast.

## Install

Requires Unity 6.3 (6000.3) or later on Windows 11. In **Window → Package Manager**, choose **+ → Install package from git URL** and paste

```text
https://github.com/xsharov/editor-window-color.git#v1.0.0
```

You can also add this entry to `dependencies` in `Packages/manifest.json`.

```json
"com.xsharov.editor-window-color": "https://github.com/xsharov/editor-window-color.git#v1.0.0"
```

For local development, use **Install package from disk** and select this repository's `package.json`.

## Behavior

- Colors apply automatically. Renaming the project folder can change its color. Paths and letter case do not affect it.
- Projects with the same folder name get the same color. Different names may share a hue from the 360-color palette.
- The package targets the current Editor process. Docked tabs and custom title bars keep their own appearance.
- Removing the package restores the system title bar colors. Batch mode, player builds and other platforms are unaffected.

## Tests

Add `"testables": ["com.xsharov.editor-window-color"]` at the top level of the consuming project's `Packages/manifest.json` to expose the package tests. Run `XSharov.EditorWindowColor.Editor.Tests` in the EditMode tab of Unity Test Runner.
