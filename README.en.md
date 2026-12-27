# EastEightClock

A transparent desktop clock for Windows 10 and 11. Keep UTC+8 time, the Gregorian date and the Chinese lunar calendar visible, even if your PC uses a different time zone. Optional weather animations play behind the digits.

[Try the interactive demo](https://fishan031201-coder.github.io/EastEightClock/en/) · [Download for Windows](https://github.com/fishan031201-coder/EastEightClock/releases/latest) · [简体中文](README.md) · [MIT license](LICENSE)

[![Clock preview with animated moonlight, rain, a thunderstorm and snow](docs/demo.gif)](https://fishan031201-coder.github.io/EastEightClock/en/)

*The wallpaper and weather are simulated. The desktop widget has a transparent background. The Windows app uses Simplified Chinese menus.*

## Get started

1. Download the file ending in `-Windows.zip` under **Assets** on the [latest release](https://github.com/fishan031201-coder/EastEightClock/releases/latest). The app requires .NET Framework 4.8.
2. Extract the ZIP and launch `东八区时钟.exe`. Drag the digits to position the clock. It remembers its location. Click the system tray icon to bring it back into view.
3. Right-click the clock for settings. To preview an animation offline, select **天气动画 → 预览动画**. To use a forecast, select **天气动画 → 更改地点**, search for a city and click **使用此地点**.

| Menu label | Action |
| --- | --- |
| 深色文字 | Use dark text on a light wallpaper |
| 时钟大小 | Change the size |
| 始终置顶 | Keep the clock above other windows |
| 跟随当前天气 | Show current conditions instead of the daily forecast |
| 退出时钟 | Quit the app |

To launch at sign-in, put a shortcut to the executable in your Windows Startup folder.

## Weather and privacy

The clock and calendar work offline. There is no automatic geolocation or preset city. Searching for a city sends the search term to [Open-Meteo](https://open-meteo.com/en/docs/geocoding-api). With a location selected and animations enabled, the clock typically sends the selected coordinates to the [forecast service](https://open-meteo.com/en/docs) every 30 minutes. Turn off **显示天气动画** to pause automatic updates.

Settings and cached weather are stored in `%LOCALAPPDATA%\EastEightClock`. Use **更改地点 → 清除地点和缓存** to clear the location and forecast. Weather data is subject to [Open-Meteo's terms](https://open-meteo.com/en/terms).

## Build and test

Run these commands from the repository root on Windows with PowerShell 5.1 and .NET Framework 4.8. No NuGet packages are needed.

~~~powershell
.\build.ps1
.\build.ps1 -Test
~~~

The executable is written to `build\东八区时钟.exe`. The offline checks cover the date rollover, lunar new year, leap months and weather opt-in. Use `.\build.ps1 -LiveWeather` for an optional network test at a fixed test point.

If the clock is useful to you, consider starring the project. For [bug reports](https://github.com/fishan031201-coder/EastEightClock/issues/new), include your Windows version and steps to reproduce. Remove location details and personal information from screenshots.
