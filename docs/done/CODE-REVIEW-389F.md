# CODE-REVIEW-389F — [High] Huge images decoded as icons

**Item:** CODE-REVIEW-389F — [High] Huge images decoded as icons
**Branch:** `review/code-review-389f-icon-dimensions`
**Run:** feature/2026-12-31-packages-review-release

## Summary

An icon's dimensions are now read from its header, by the decoder Avalonia draws with, before any pixel is decoded. A
website's icon, or one kept with a shortcut, may have 4 million pixels; an image file the user picks, 40 million, and
the form says why a larger one is refused. A kept icon over the limit shows the tile's glyph instead.

## Files/modules touched

- Modified:
  - `Directory.Packages.props`
  - `README.md`
  - `src/Enigma.Launchpad.Desktop/Enigma.Launchpad.Desktop.csproj`
  - `src/Enigma.Launchpad.Desktop/Services/IconPng.cs`
  - `src/Enigma.Launchpad.Desktop/Services/ShortcutIcons.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/IconPngTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/Infrastructure/TestImages.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-389F.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How SkiaSharp is referenced | Through `Avalonia.Skia`, now named by the application's project | The application already ships it; its version stays coupled to Avalonia's |
| Bytes that are no image | Refused by the same check, with the same message as before | The codec recognises the formats first |

## Deviations & follow-ups

- The README's paragraph on export files names the new limit.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,058 tests: 1,051 passed, 7 skipped (Windows only), 0 failed.
- The defect was reproduced before the fix by a probe: 334 MB for a 249 KB file.
- Nine tests added: a small file declaring 16,000 pixels a side, the exact limit, a photo of 24 million pixels, and
  each of the six formats the file picker offers.
- Fix budget: 0 cycles used.

## Documentation sweep

- `README.md`, *Export files*: the limit on an icon's pixels.
