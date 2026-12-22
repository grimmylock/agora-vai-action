# Opens the game in Unity (batchmode, with graphics), checks every map and boss, writes Tools/autocheck/_out/<time>/report.md + shots/.
# Unity cannot open one project twice: close the editor on THIS folder first. Usage: powershell -File Tools\autocheck\run.ps1
$root = Resolve-Path "$PSScriptRoot\..\.."
$unity = "C:\Program Files\Unity\Hub\Editor\6000.5.6f1\Editor\Unity.exe"
New-Item -ItemType Directory -Force "$PSScriptRoot\_out" | Out-Null
$p = Start-Process $unity -Wait -PassThru -ArgumentList "-batchmode -projectPath `"$root`" -executeMethod AutoCheck.Run -logFile `"$PSScriptRoot\_out\unity.log`" -screen-width 1280 -screen-height 720"; $LASTEXITCODE = $p.ExitCode
"Unity exited with $LASTEXITCODE. Newest report: " + (Get-ChildItem "$PSScriptRoot\_out" -Directory | Sort-Object Name | Select-Object -Last 1).FullName
