# DIRJAM / 定向干扰

Standalone [BepInEx](https://github.com/BepInEx/BepInEx) plugin for [Nuclear Option](https://store.steampowered.com/app/2167580/Nuclear_Option/).

Lock a hostile within 15 km, select the jammer, press the countermeasure key: an arrow board. No lock keeps hold-to-jam ECM (Oritasy radar warfare, if that pack is loaded).

- Arrow count: random **40–456**
- Timer: random **80–500** seconds
- Success: eject a locked aircraft, or silence non-aircraft weapons for 1 minute
- Fail / timeout: eject the player
- Cooldown: 30 seconds

## Oritasy

If [Oritasy](https://github.com/iallemege/Oritasy-System) is also installed and F8 Profile **DIRJAM** is **ON**, this plugin yields. Turn that switch **OFF** to let standalone DIRJAM run.

## Build

Nuclear Option + BepInEx on the machine. Default game path in `build.bat`:

`d:\Steam\steamapps\common\Nuclear Option`

C# 5, `csc` from .NET Framework 4.0:

```bat
build.bat
```

Installs `Dirjam.dll` to `BepInEx\plugins`. Fully quit Steam after swapping the DLL.

## License

Use at your own risk. Nuclear Option is © Shockfront Studios.
