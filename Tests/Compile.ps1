param([string]$Unity='C:\Program Files\Unity 2021.3.33f1\Editor\Data',[switch]$EditorMode)
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot\..").Path
Push-Location $root
try {
  $out='Library/NewCqCompile'
  New-Item -Force -ItemType Directory $out | Out-Null
  $env:DOTNET_ROLL_FORWARD='Major'
  $flags='UNITY_2021_3_OR_NEWER,UNITY_2021_2_OR_NEWER,UNITY_2021_1_OR_NEWER,UNITY_2020_3_OR_NEWER,UNITY_2020_2_OR_NEWER,UNITY_2019_4_OR_NEWER,UNITY_STANDALONE_WIN,UNITY_STANDALONE,UNITY_5_3_OR_NEWER,NET_STANDARD_2_0,NET_STANDARD_2_1,ENABLE_MONO'
  $refs=@("$Unity/NetStandard/ref/2.1.0/netstandard.dll") + (Get-ChildItem "$Unity/NetStandard/compat/2.1.0/shims/netstandard" -Filter '*.dll').FullName + (Get-ChildItem "$Unity/NetStandard/compat/2.1.0/shims/netfx" -Filter '*.dll').FullName + (Get-ChildItem "$Unity/Managed/UnityEngine" -Filter '*.dll').FullName
  if($EditorMode){$flags+=',UNITY_EDITOR,UNITY_EDITOR_WIN'; $refs+=(Get-ChildItem "$Unity/Managed" -Filter 'UnityEditor.*Module.dll').FullName}
  function Build($name,$folder,$deps){
    $argsList=@('-nologo','-target:library','-nostdlib','-unsafe','-langversion:9',"-define:$flags","-out:$out/$name.dll")
    $argsList+=($refs+$deps | ForEach-Object { '-r:"'+$_+'"' })
    $argsList+=Get-ChildItem $folder -Filter '*.cs' -Recurse | Where-Object { $_.FullName -notlike '*\Editor\*' } | ForEach-Object { '"'+$_.FullName+'"' }
    $argsList | Set-Content "$out/$name.rsp" -Encoding UTF8
    dotnet "$(Join-Path $Unity 'DotNetSdkRoslyn/csc.dll')" "@$out/$name.rsp"
    if($LASTEXITCODE){throw "Failed $name"}
    Write-Host "PASS $name"
  }
  Build 'protobuf-net' 'Packages/com.sx.protobuf-net/Runtime' @()
  Build 'UnityWebSocket.Runtime' 'Packages/com.sx.websocket/Runtime' @()
  Build 'HybridCLR.Runtime' 'Packages/com.code-philosophy.hybridclr/Runtime' @()
  Build 'YooAsset' 'Packages/com.tuyoogame.yooasset/Runtime' @()
  $ui=@('Library/ScriptAssemblies/UnityEngine.UI.dll','Library/ScriptAssemblies/Unity.TextMeshPro.dll',"$out/YooAsset.dll",'Packages/com.unity.nuget.newtonsoft-json/Runtime/Newtonsoft.Json.dll')
  Build 'GF.Runtime' 'Assets/Scripts/Foundation' $ui
  Build 'ExceptionCatcher' 'Assets/Scripts/ExceptionCatcher' $ui
  Build 'Bind' 'Assets/Scripts/Behaviour' $ui
  Build 'NewCq.AOT' 'Assets/Scripts/AOT' ($ui + @("$out/GF.Runtime.dll","$out/HybridCLR.Runtime.dll","$out/ExceptionCatcher.dll"))
  Build 'Game'  'Assets/Scripts/Game' @("$out/Bind.dll","$out/ExceptionCatcher.dll",'Packages/com.unity.nuget.newtonsoft-json/Runtime/Newtonsoft.Json.dll',"$out/GF.Runtime.dll",'Library/ScriptAssemblies/Unity.TextMeshPro.dll',"$out/protobuf-net.dll","$out/UnityWebSocket.Runtime.dll","$out/YooAsset.dll",'Library/ScriptAssemblies/UnityEngine.UI.dll')
} finally {Pop-Location}




