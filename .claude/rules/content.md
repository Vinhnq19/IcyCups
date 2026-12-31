---
paths:
  - "Assets/Levels/**"
  - "Assets/Art/**"
  - "Assets/Localization/**"
  - "Assets/Audio/**"
---
# Levels, art and audio

- All cups in one level have the same capacity. Cups times capacity equals the grains in the picture.
- `pic` in `levels.json` is the picture exactly as drawn. Border shifts go to `tune`, never into `pic`.
- `levels.json` and `plan50.json` were exported from the HTML prototype, which lives outside this repo. Regenerate there instead of editing by hand.
- The LumaSprite Studio project is the master of the 50 pictures, and the user retouched some by hand. Never regenerate or overwrite a picture without being asked.
- Write a level's one-line intent before laying out its cups. A bot says how hard it is; only a player says whether it is fun.
- Nothing is copied from Sand Loop: no levels, names, images or sounds.
- Every asset gets a line in `CREDITS.md`: name, source, licence, AI-made or not. Audio samples are CC0.
