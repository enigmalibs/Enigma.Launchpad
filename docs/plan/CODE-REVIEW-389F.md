# CODE-REVIEW-389F — [High] Huge images decoded as icons

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-389f-icon-dimensions`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Read the dimensions from the image's header and refuse too many pixels before decoding.

## The finding

- **Severity:** High
- **Rule:** SEC — input used before it is bounded
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Services/IconPng.cs:30`
  - `src/Enigma.Launchpad.Desktop/Services/ShortcutIcons.cs:129,210`
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIcons.cs:181`

**Why it matters.** An icon file is bounded in bytes, not in pixels, and is decoded whole before it is scaled to 48
pixels. A small file can declare huge dimensions. One arriving in an import is kept in `launchpad.json`, so it is
decoded again at every start: a crafted export can make the launchpad unusable.

**Evidence.** Probe: a 249 KB PNG of 16,000 × 16,000 pixels, under the 256 KB import limit, took 334 MB to decode.

## Steps

1. `IconPng.Decode` reads the size through Skia's codec, the decoder Avalonia uses, and refuses an image over a limit.
2. Kept icons and website icons: 4 megapixels. An image file the user picks: 40 megapixels, enough for a photo.
3. A refused image is handled as one that cannot be decoded: the glyph, or the form's message.
4. Tests: over and under each limit, every supported format still read.

## Acceptance criteria

- An image over the limit is refused without its pixels being decoded.
- PNG, ICO, GIF, JPEG, WebP and BMP icons still work.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Cleaning such icons out of an existing file: they simply no longer show.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| How to read the size | `SKCodec` | Same decoder and formats as the real decoding | A hand-written header parser per format |
| Limits | 4 and 40 megapixels | 16 MB and 160 MB at most, for a moment | One limit: too low for photos or too high for imports |
