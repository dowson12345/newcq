param([string]$u='C:\Program Files\Unity 2021.3.33f1\Editor\Data')
$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot\..\.."
$oldPath=$env:MONO_PATH
$exe="$PSScriptRoot\Gameplay-$PID.exe"
try {
    python -B Protocol/generate_gameplay.py --check
    if ($LASTEXITCODE) {throw 'Generation check failed'}
    $m="$u\MonoBleedingEdge\bin\mono.exe"
    $env:MONO_PATH="${u}\Managed\UnityEngine;${u}\MonoBleedingEdge\lib\mono\4.5\Facades"
    $src=(Get-ChildItem Packages\com.sx.protobuf-net\Runtime,Assets\Scripts\Game\Logic\Business -Recurse -Filter '*.cs').FullName
    $src += 'Assets/Scripts/Game/Logic/Skill/SkillBar.cs', 'Assets/Scripts/Game/Logic/Skill/OfflineSkills.cs', 'Assets/Scripts/Game/Logic/Skill/SkillDamage.cs'
    $src += 'Assets/Scripts/Game/Logic/Creature/PlayerStats.cs', 'Assets/Scripts/Game/Logic/Skill/OnlineSkills.cs', 'Assets/Scripts/Game/Logic/Skill/SkillSlot.cs', 'Assets/Scripts/Game/Logic/Skill/BuffKind.cs'
    $src += 'Assets/Scripts/Game/Logic/Creature/MonsterStats.cs', 'Assets/Scripts/Game/Logic/Creature/SkillArea.cs'
    $src += (Get-ChildItem Assets/Scripts/Game/Logic/Config -Filter '*.cs').FullName
    python -B Tests/Gameplay/SkillCatalog.py "$exe.cs"
    if ($LASTEXITCODE) {throw 'Skill fixture failed'}
    $src += "$exe.cs"
    $src += 'Assets/Scripts/Game/Logic/Map/Grid.cs' , 'Assets/Scripts/Game/Logic/Map/MapBounds.cs'
    & $m "$u\MonoBleedingEdge\lib\mono\4.5\mcs.exe" -unsafe -langversion:latest -define:UNITY_STANDALONE_WIN,UNITY_2021_3_OR_NEWER "-r:$u\Managed\UnityEngine\UnityEngine.CoreModule.dll" "-r:$u\MonoBleedingEdge\lib\mono\4.5\Facades\netstandard.dll" "-out:$exe" $src Tests/Gameplay/CheckGameplay.cs
    if ($LASTEXITCODE) {throw 'Compilation failed'}
    & $m $exe
    if ($LASTEXITCODE) {throw 'Gameplay tests failed'}
} finally {
    if (Test-Path "$exe.cs") {Remove-Item "$exe.cs"}
    if (Test-Path $exe) {Remove-Item $exe}
    $env:MONO_PATH=$oldPath
    Pop-Location
}
