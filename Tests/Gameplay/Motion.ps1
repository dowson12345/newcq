param([string]$u='C:\Program Files\Unity 2021.3.33f1\Editor\Data')
$ErrorActionPreference='Stop'
$oldPath=$env:MONO_PATH
$exe="$PSScriptRoot\Motion-$PID.exe"
Push-Location "$PSScriptRoot\..\.."
try {
    $gf=(Resolve-Path Library/NewCqCompile).Path
    $m="$u\MonoBleedingEdge\bin\mono.exe"
    $env:MONO_PATH="$gf;${u}\Managed\UnityEngine;${u}\MonoBleedingEdge\lib\mono\4.5\Facades"
    $states = (Get-ChildItem Assets/Scripts/Game/Logic/Creature/MotionStates/Player -Filter *.cs).FullName
    & $m "$u\MonoBleedingEdge\lib\mono\4.5\mcs.exe" -langversion:latest "-r:$gf/GF.Runtime.dll" "-r:$u\MonoBleedingEdge\lib\mono\4.5\Facades\netstandard.dll" "-out:$exe" Assets/Scripts/Game/Logic/Creature/IPlayerActions.cs Assets/Scripts/Game/Logic/Creature/PlayerMotion.cs $states Tests/Gameplay/CheckMotion.cs
    if ($LASTEXITCODE) {throw 'Run Tests/Compile.ps1 before motion tests'}
    & $m $exe
    if ($LASTEXITCODE) {throw 'Motion tests failed'}
} finally {
    $env:MONO_PATH=$oldPath
    Remove-Item $exe -ErrorAction SilentlyContinue
    Pop-Location
}
