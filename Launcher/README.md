# LauncherVL

Soluzione WPF (.NET Framework 4.8) con architettura a **cruscotto fisso (Shell)** + **modulo UI dinamico** scaricabile da GitHub Releases.

## Struttura
- `LauncherVL.Contracts`: Contratto condiviso (`ILauncherModule`)
- `LauncherVL.Shell`: Eseguibile leggero principale (`LauncherVL.Shell.exe`), scarica la DLL da GitHub e la carica in cache locale
- `LauncherVL.UI.Module`: Libreria WPF (`LauncherVL.UI.Module.dll`) con lettura chiavi di registro ed estrazione icone

## Configurazione rapida
1. Apri `LauncherVL.sln` in Visual Studio.
2. In `LauncherVL.Shell/MainWindow.xaml.cs`, sostituisci `TUO_USER_OR_ORG` e `TUO_REPO` con il tuo repository GitHub.
3. Compila in `Release` e pubblica `LauncherVL.UI.Module.dll` come asset in una **GitHub Release**.
