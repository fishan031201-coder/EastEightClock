# 东八区时钟 · EastEightClock

**Windows 透明桌面时钟**，把东八区时间、公历、农历和天气动画放在同一块桌面上。免安装，时钟与日历可离线使用。

[在线体验](https://fishan031201-coder.github.io/EastEightClock/) · [下载 Windows 便携版](https://github.com/fishan031201-coder/EastEightClock/releases/latest) · [English guide](README.en.md) · [MIT 许可证](LICENSE)

[![东八区时钟演示，依次展示晴夜、下雨、雷雨和飘雪，天气动画位于数字后方](docs/demo.gif)](https://fishan031201-coder.github.io/EastEightClock/)

*演示使用模拟壁纸和天气。实际窗口背景透明，时间固定为 UTC+8，不受电脑所选时区影响。*

## 开始使用

1. 在[发布页](https://github.com/fishan031201-coder/EastEightClock/releases/latest)的 **Assets** 中下载文件名以 `-Windows.zip` 结尾的便携包。支持安装了 .NET Framework 4.8 的 Windows 10 和 11。
2. 解压到固定目录，双击 `东八区时钟.exe`。按住时间或日期拖动，松开后自动记住位置。再次打开程序会唤起已有时钟。
3. 右键选择 **天气动画 → 更改地点**，搜索城市并选择「使用此地点」。只想看看效果，可以直接选择「预览动画」，无需联网。

| 想做什么 | 怎么操作 |
| --- | --- |
| 在浅色壁纸上看清数字 | 右键勾选「深色文字」 |
| 调整大小或固定在窗口上方 | 右键选择「时钟大小」或「始终置顶」 |
| 显示此刻的天气 | 在「天气动画」中勾选「跟随当前天气」。默认展示全天预报，可能与当下天气不同 |
| 登录时启动 | 将 EXE 的快捷方式放入当前用户的 Windows 启动文件夹 |
| 找回被其他窗口遮住的时钟 | 单击系统托盘中的时钟图标 |

<details>
<summary>查看九种天气和配色示例</summary>

![晴天、晴夜、多云、阴天、小雨、雪、雾、雷雨和浅色壁纸](docs/weather.png)

</details>

## 天气与隐私

- 首次使用不预设城市，程序不会自动定位。未选择地点或关闭「显示天气动画」时，时钟不会自动查询天气。
- 搜索城市会把输入的地名发送给 [Open-Meteo 地理编码服务](https://open-meteo.com/en/docs/geocoding-api)。开启天气后，程序通常每 30 分钟用所选地点的经纬度[查询预报](https://open-meteo.com/en/docs)。断网时优先使用当天的缓存。
- 设置与预报保存在本机的 `%LOCALAPPDATA%\EastEightClock` 目录。点击「更改地点 → 清除地点和缓存」可删除已选地点和预报。
- 农历通过 .NET 的 `ChineseLunisolarCalendar` 计算，在支持范围以外显示提示。

## 反馈

如果它让你的桌面更好用，欢迎点亮 **Star**。遇到显示或天气问题，欢迎[提交 Issue](https://github.com/fishan031201-coder/EastEightClock/issues/new)，附上 Windows 版本和复现步骤即可。请隐去截图中的地点和个人信息。

## 从源码编译

使用 Windows 10 或 11、.NET Framework 4.8 和 Windows PowerShell 5.1。编译使用系统自带的 C# 编译器，无需安装 NuGet 包。在项目根目录运行以下命令。

~~~powershell
.\build.ps1
& '.\build\东八区时钟.exe'
~~~

将生成的单个 EXE 放在固定目录即可使用。

## 测试

~~~powershell
.\build.ps1 -Test
.\build.ps1 -LiveWeather
~~~

第一条命令离线检查东八区跨日、春节换年、闰月以及农历日期格式，并在 `build` 目录生成日历和天气预览图。第二条命令额外联网查询测试点（零经度、零纬度），检查预报序列化和跨日逻辑。

图标生成器在 `tools\MakeIcon.cs` 中。修改后可以用 `.\build.ps1 -RebuildIcon` 重新生成图标并编译。

## 许可证

本项目采用 [MIT 许可证](LICENSE)。天气与地理编码数据由 [Open-Meteo](https://open-meteo.com/) 提供，使用这些服务时请参阅其[使用条款](https://open-meteo.com/en/terms)。
