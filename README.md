# 东八区时钟 · EastEightClock

一个 Windows 透明桌面时钟。按 UTC+8 显示时间、公历、星期和农历，在时间数字背后播放天气动画。

**[下载 Windows 便携版](https://github.com/fishan031201-coder/EastEightClock/releases/latest)** · [MIT 许可证](LICENSE)

在发布页的 Assets 中选择文件名以 `-Windows.zip` 结尾的压缩包。解压后双击 `东八区时钟.exe` 即可运行。适用于已安装 .NET Framework 4.8 的 Windows 10 或 11。

![晴天、晴夜、多云、阴天、小雨、雪、雾、雷雨和浅色壁纸上的雨天效果](docs/weather.png)

上图用不同底色模拟壁纸。运行时窗口背景透明。

## 从源码编译

使用 Windows 10 或 11、.NET Framework 4.8 和 Windows PowerShell 5.1。编译使用系统自带的 C# 编译器，无需安装 NuGet 包。在项目根目录运行以下命令。

~~~powershell
.\build.ps1
& '.\build\东八区时钟.exe'
~~~

将生成的单个 EXE 放在固定目录即可使用。再次打开程序会唤起已有时钟。

## 使用

- 按住时间或日期拖动，松开后自动记住位置。
- 右键点击时钟或系统托盘图标，可以调整大小、切换深色文字、置顶、移回右上角或退出。
- 首次使用时不预设城市。右键选择「天气动画 → 更改地点」，搜索城市后选择「使用此地点」。也可以离线预览动画。
- 要在登录时自动运行，可将 EXE 的快捷方式放入当前用户的 Windows 启动文件夹。编译和运行不会自动修改启动项。

## 时间和天气

时钟从系统 UTC 时间计算东八区时间，不受 Windows 所选时区影响。农历使用 .NET 的 ChineseLunisolarCalendar，在该日历支持的范围外显示提示。

天气和地点搜索使用 [Open-Meteo](https://open-meteo.com/) 的[天气预报](https://open-meteo.com/en/docs)和[地理编码](https://open-meteo.com/en/docs/geocoding-api)服务。天气查询使用所选地点的经纬度，地点搜索会发送输入的地名。全天预报的天气代码代表当天最显著的天气现象，可能与此刻的天气不同。

未选择地点或关闭「显示天气动画」时，时钟不会自动请求天气。启用后，预报通常每 30 分钟刷新一次。网络中断时，优先使用缓存中对应日期的预报。没有可用预报时，时间和日期仍正常显示。程序将位置、偏好和天气缓存保存到当前用户的 `%LOCALAPPDATA%\EastEightClock` 目录。

如需移除本机保存的天气地点，请在「天气动画 → 更改地点」中点击「清除地点和缓存」。应用不会自动定位。请勿将个人设置或缓存上传至仓库。

## 测试

~~~powershell
.\build.ps1 -Test
.\build.ps1 -LiveWeather
~~~

第一条命令离线检查东八区跨日、春节换年、闰月以及农历日期格式，并在 `build` 目录生成日历和天气预览图。第二条命令额外联网查询测试点（零经度、零纬度），检查预报序列化和跨日逻辑。

图标生成器在 `tools\MakeIcon.cs` 中。修改后可以用 `.\build.ps1 -RebuildIcon` 重新生成图标并编译。

## 许可证

本项目采用 [MIT 许可证](LICENSE)。天气与地理编码数据由 [Open-Meteo](https://open-meteo.com/) 提供，使用这些服务时请参阅其[使用条款](https://open-meteo.com/en/terms)。
