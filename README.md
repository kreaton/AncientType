# AncientType

![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Installable web app](https://img.shields.io/badge/PWA-installable-lightgrey)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/AncientType?style=flat&logo=github&color=yellow)](https://github.com/kreaton/AncientType/stargazers)

⭐ If AncientType helps you read old books, church records or letters, [star it on GitHub](https://github.com/kreaton/AncientType). It's free, made by one developer, and stars are how other people find it. I'd also be grateful if you [buy me a coffee ☕](https://www.buymeacoffee.com/phejndorf) to show your appreciation.

![AncientType: a German church-book word in Fraktur above the on-screen keyboard](images/banner.png)

**Learn to read and write German Fraktur, English blackletter, early modern roman with the long s, Carolingian minuscule and uncial by typing them.**

▶️ **Try it:** <https://kreaton.github.io/AncientType/>

It is a Blazor WebAssembly app (.NET 10) that runs entirely in the browser, with no server or backend. Your settings are saved in the browser.

## What's in it

**Trainer**
- A word, phrase or Bible verse appears and you type it on the on-screen keyboard, or on your own keyboard.
- Four exercises:

  | Exercise | Text shown in | Keyboard drawn in |
  |---|---|---|
  | **Read** | the old script | modern letters |
  | **Write** | modern type | the old script, so you have to find each letter |
  | **Mixed** | Read or Write, at random for each text | |
  | **Expert** | the old script | the old script |

- Six scripts: **Fraktur** (German and Danish print until the 1900s), **Roman** (English and French books of the 1600s–1700s, with the long s), **Textura** (Gutenberg and early English printing), **Gotisch**, **Carolingian** minuscule and **Uncial**.
- Five languages: German, Danish, English, French and Latin; and four lengths: single letters, words, phrases and verses.
- **Shift** works like a phone keyboard: tap once for one capital, twice to lock. **àé** switches to the French accents. There is a key for the long **ſ**.
- A wrong key flashes red and the letter is marked; you carry on from the same place. **Hint** shows the next letter and lights up its key. Punctuation and digits are filled in for you.
- A plain `s` is accepted for the long `ſ`, unless *Strict long s* is on.
- Accuracy, a perfect-in-a-row count and your most-missed *trouble letters* are shown under the keyboard.

**Alphabet**
- Every capital and small letter of each script with its modern form, the long-s rule, and the letters that look alike (f/ſ, k/t, r/x, B/V/W, I/J and others).

**Texts**
- The whole collection, in any script, for reading practice; hover or tap a line for the modern form.

### Texts and the CSV

All texts live in [`src/AncientType/wwwroot/data/texts.csv`](src/AncientType/wwwroot/data/texts.csv): about 220 lines from Luther's Bible (1545), the King James Bible (1611), Danish Bibles printed in Fraktur, French Protestant Bibles and the Vulgate, plus Chaucer, Villon, Shakespeare, Descartes, Newton, Pope, Defoe, Johnson, Voltaire, Rousseau, Caesar, Virgil, proverbs and words you meet in church records and old notices.

It is semicolon-separated so it opens directly in Excel with Danish or German settings (save it as *CSV UTF-8*):

```
language;kind;text;translation;source
de;verse;Am anfang ſchuff Gott Himel vnd Erden.;In the beginning God created the heaven and the earth.;Luther Bible 1545, Gen 1:1
```

| Column | Meaning |
|---|---|
| `language` | `de`, `da`, `en`, `fr` or `la` |
| `kind` | `word`, `phrase` or `verse`; the trainer's *Length* filter uses it |
| `text` | the text exactly as it should be typed, in old spelling; use `ſ` for the long s |
| `translation` | shown after the text is typed (optional) |
| `source` | shown under the translation (optional) |

Columns are matched by their header names, so they can be reordered. Put a field in double quotes if it contains a semicolon. A line whose language starts with `#` is ignored.

## Caveats

- The old spellings follow the printed editions as closely as possible, but they were not checked line by line against facsimiles; some are approximated, and the `source` column says so.
- The fonts are modern digital revivals, not scans. Real prints and manuscripts vary more, and handwriting (Kurrent, gotisk håndskrift) is a different skill.
- Uncial has no long s, so it is shown and typed as a round s in that script.

## Project layout

```
AncientType.slnx
src/AncientType/
  Data/              Texts CSV reader, scripts and languages, keyboard layout, settings (localStorage)
  Components/        The on-screen keyboard
  Pages/             Trainer (Home), Alphabet, Texts
  Layout/            Top bar and footer
  BuildInfo.cs       Version, build time and commit shown in the footer
  wwwroot/
    index.html       Host page, <base href>
    css/app.css      All styling, and the @font-face rules
    js/ancienttype.js  Forwards the physical keyboard to the trainer
    data/texts.csv   The texts
    fonts/           The six OFL fonts and OFL.txt
    manifest.webmanifest
    icons/           App icons and favicon, rendered from art/icon.svg
art/icon.svg         Source of the app icon
tools/
  make-icons.ps1     Renders the PNG icons and favicon.ico from art/icon.svg
  make-banner.ps1    Takes the README banner (images/banner.png) from the running app
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/AncientType
```

Then open http://localhost:5147.

Stop the app before building it again. A running dev server keeps the list of files it started with, and after a rebuild the page can hang while loading.

## Publishing

Pushing to `main` builds the app and deploys it to GitHub Pages (<https://kreaton.github.io/AncientType/>) with [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). The version is `1.0.<run number>`, set in [`Directory.Build.props`](Directory.Build.props).

Pages serves the app from `/AncientType/`, so the workflow rewrites `<base href="/" />` in `index.html` to match.

## Icons and banner

Both are made with Windows PowerShell and headless Edge:

```bash
powershell -File tools/make-icons.ps1
powershell -File tools/make-banner.ps1   # with the app running on localhost:5147
```

The icon is the Fraktur capital K of UnifrakturMaguntia, converted to an outline, in rubric red on parchment.

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/AncientType/blob/changelog/CHANGELOG.md) for what changed in each deployed version. It is rebuilt from the commit history after every deploy (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

AncientType is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by the font authors, Bible publishers, Microsoft or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and text source the project uses, with version, licence, source and whether it was modified. The six fonts are under the SIL Open Font License. It also records where the icons and images came from and how they are licensed.
<!-- notices:end -->
