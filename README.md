<p align="center"><img src="docs/popete.gif" width="720" alt="Popete in action: a rectangle around a line of a bill, number 1 and the question typed in its card."></p>

# Popete · visual notes for AI

**English** · [Español](README.es.md)

Point at your screen, write one note per number, and paste it all into your AI chat.

**[Get it free on the Microsoft Store](https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=readme)** · [Website](https://omarqui.github.io/popete-anotador-capturas/en/)

Explaining what you see on screen to an AI shouldn't take three paragraphs. Popete is a Windows tray app that lets you point instead of describe: you mark up a capture, give each mark a note, and paste the image together with the list of notes into ChatGPT, Claude, Copilot or any AI chat.

## How it works

1. **Capture in place.** Press Win+Shift+S and pick an area. The capture stays right where it was on screen, at its real size, ready to mark up.
2. **Mark it and write a note.** Circle it, point at it with an arrow or highlight it, and type what you mean. The mark gets a number.
3. **Paste into your AI chat.** Copy with Ctrl+C, the Copy button or a click outside the capture. Popete puts the marked-up image and the numbered list of notes on the clipboard. Depending on the app, Ctrl+V pastes the image, the text or both (in Claude Code, Ctrl+V pastes the notes and Alt+V attaches the image).

## Features

- **Numbered notes:** each mark carries its note. Notes don't clutter the image, but they travel with it when you copy.
- **Quick history with Alt+`:** hold Alt, pick an earlier capture and let go to paste it where you were.
- **Fast markup:** arrows that follow the mouse, rectangles, ovals, lines, pen, highlighter and text; colors change after each stroke; a key for every tool and a radial palette on Space.
- **Crop** without losing the original, undo and redo.
- **Tabs** to work on several captures and pick up any of them from the history. If you prefer, Settings lets every capture (including Print Screen and Snipping Tool) open in the tabbed editor instead of in place.
- **Light and dark themes**, in the Windows 11 style.

From version 1.5.0 on, the interface follows the Windows language (English or Spanish).

## Privacy

Popete has no AI built in and doesn't send your captures anywhere: captures, notes and settings stay on your PC, and you decide where to paste them. No accounts, ads or analytics. The only network call is the Microsoft Store update check. Details in the [privacy policy](PRIVACIDAD.md) (in Spanish).

## Development

It's a WPF project on .NET 10; the code is in `src/`. The full user guide and the detailed publishing notes are in Spanish in [README.es.md](README.es.md), and the project notes for coding agents are in `AGENTS.md`.

### Requirements

- Windows 10 or 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Run

From the repository root:

```powershell
dotnet run --project src        # build and run
dotnet build src                # build only
dotnet test tests/Popete.Tests  # tests for the pure logic
```

If Popete is already running, `dotnet run` exits right away (single instance): quit it from the tray first (**Salir**).

### Publish an .exe

```powershell
dotnet publish src
```

Use the published `.exe` if you turn on **Start with Windows**: with `dotnet run`, the executable lives in `src\bin\` and changes on every build.

### MSIX package (Microsoft Store)

```powershell
powershell -File tools\empaquetar-msix.ps1
```

It builds `artifacts\msix\Popete_1.0.0.0_x64-prueba.msix`, signed with a test certificate the script creates for your user; the script prints the two commands to trust it (as administrator) and install the package. Without the Windows SDK, it downloads `makeappx`, `makepri` and `signtool` once from the official `Microsoft.Windows.SDK.BuildTools` NuGet package.

For the Store, `-Store` uses the identity from **Partner Center › Product identity** and leaves the package unsigned (the Store signs it):

```powershell
powershell -File tools\empaquetar-msix.ps1 -Store -Version 1.0.0.0
```

The version must end in `.0` and go up with every submission. The Partner Center account is Individual (no Store API), so each version is uploaded by hand: `tools\preparar-store.ps1` builds the package and the list of commits, and a `vX.Y.Z` tag marks the last version sent (pushing it also creates the GitHub Release through `.github/workflows/publicar-store.yml`). The step-by-step guide is in [README.es.md](README.es.md).

### Store listing, website and launch material

- `marketing/`: demo screens, real recordings, the Store images and the trailer ([marketing/README.md](marketing/README.md)).
- `sitio/`: the static website, published to GitHub Pages by `.github/workflows/sitio.yml`.
- `marketing/lanzamiento/`: campaign links, Product Hunt material and community posts.
