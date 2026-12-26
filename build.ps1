[CmdletBinding()]
param([switch]$Test, [switch]$LiveWeather, [switch]$RebuildIcon)

$ErrorActionPreference = 'Stop'
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (!(Test-Path -LiteralPath "$fx\csc.exe")) {
    $fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
}
if (!(Test-Path -LiteralPath "$fx\csc.exe")) {
    throw '需要 Windows 和 .NET Framework 4.8。'
}
$refs = @(
    "/lib:$fx\WPF"
    '/r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll,System.Windows.Forms.dll,System.Drawing.dll,System.Web.Extensions.dll'
    '/utf8output'
    '/nologo'
    '/optimize+'
    '/win32manifest:src\app.manifest'
)

function Invoke-ClockCompiler {
    & "$fx\csc.exe" @refs @args
    if ($LASTEXITCODE -ne 0) { throw "编译失败，退出码 $LASTEXITCODE" }
}
function Invoke-ClockCheck {
    param([string]$Executable, [string[]]$Options = @())
    & $Executable @Options
    if ($LASTEXITCODE -ne 0) { throw "$Executable 执行失败，退出码 $LASTEXITCODE" }
}
Push-Location -LiteralPath $PSScriptRoot
try {
    New-Item -ItemType Directory -Force -Path build | Out-Null
    if ($RebuildIcon) {
        Invoke-ClockCompiler /out:build\MakeIcon.exe tools\MakeIcon.cs
        Invoke-ClockCheck .\build\MakeIcon.exe
    }
    Invoke-ClockCompiler /target:winexe /win32icon:assets\clock.ico /out:build\东八区时钟.exe src\Face.cs src\App.cs src\Weather.cs src\WeatherUI.cs src\Sky.cs
    Write-Output "已生成 $PSScriptRoot\build\东八区时钟.exe"
    if ($Test -or $LiveWeather) {
        Invoke-ClockCompiler /out:build\CalendarTests.exe src\Face.cs tests\CalendarTests.cs
        Invoke-ClockCheck .\build\CalendarTests.exe
        Invoke-ClockCompiler /out:build\WeatherTests.exe src\Face.cs src\Sky.cs src\Weather.cs tests\WeatherTests.cs
        Invoke-ClockCheck .\build\WeatherTests.exe
        if ($LiveWeather) { Invoke-ClockCheck .\build\WeatherTests.exe -Options @('live') }
    }
} finally {
    Pop-Location
}
