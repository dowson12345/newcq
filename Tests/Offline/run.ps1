$u='C:\Program Files\Unity 2021.3.33f1\Editor\Data'
$m="$u\MonoBleedingEdge\bin"
$env:MONO_PATH="${u}\Managed\UnityEngine;${u}\MonoBleedingEdge\lib\mono\4.5\Facades"
$src=(ls Packages\com.sx.websocket\Runtime,Packages\com.sx.protobuf-net\Runtime,Assets\Scripts\Game\Logic\NewCq\Net,Assets\Scripts\Game\Logic\Business -Recurse -Filter '*.cs').FullName
& "$m\mono.exe" "$u\MonoBleedingEdge\lib\mono\4.5\mcs.exe" -unsafe -langversion:latest -define:UNITY_STANDALONE_WIN,UNITY_2021_3_OR_NEWER "-r:$u\Managed\UnityEngine\UnityEngine.CoreModule.dll" "-r:$u\MonoBleedingEdge\lib\mono\4.5\Facades\netstandard.dll" -out:Library/CheckOffline.exe $src Assets/Scripts/Game/Logic/LocalSave.cs Tests/Offline/CheckOffline.cs
if ($LASTEXITCODE) {throw 'Compile failed'}
& "$m\mono.exe" Library/CheckOffline.exe
if ($LASTEXITCODE) {throw 'Tests failed'}

