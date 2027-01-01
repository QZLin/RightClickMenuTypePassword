# RightClickMenuTypePassword

> A KeePass plugin that adds a "Type Password" option to the entry context menu.

## Usage

If the plugin is installed correctly, you can find an option at the right-click-menu.

## Icon

The entry menu uses the embedded `Resources/icon.png` because KeePass menu items
use raster images. `icon.svg` is the editable source; after changing it, run
`.\convert_icon.ps1` with Inkscape installed to regenerate the 16x16 PNG.

## Builds and releases

Every push builds the plugin and publishes its DLL and PLGX package as a GitHub Actions artifact. Pushing a tag also creates a GitHub release with both files attached.

