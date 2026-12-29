Set-Location $PSScriptRoot
$ErrorActionPreference="Stop"
if(!(Get-Command g++ -ErrorAction SilentlyContinue)){
    $tools=Get-ChildItem "$env:ProgramFiles\JetBrains" -Directory -Filter 'CLion *'|Sort-Object Name -Descending|Select-Object -First 1
    $env:Path="$($tools.FullName)\bin\mingw\bin;$($tools.FullName)\bin\cmake\win\x64\bin;$($tools.FullName)\bin\ninja\win\x64;$env:Path"
}
cmake -S native -B out -G Ninja -DCMAKE_BUILD_TYPE=Release
if($LASTEXITCODE){throw 'CMake configure failed'}
cmake --build out
if($LASTEXITCODE){throw 'Native build failed'}
ctest --test-dir out --output-on-failure
if($LASTEXITCODE){throw 'Native tests failed'}
Copy-Item out\BlueGamepadCore.dll . -Force
$ErrorActionPreference="Stop"
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path $csc)){throw 'Missing .NET Framework x64 compiler'}
& $csc /nologo /platform:x64 /out:GamepadTester.exe GamepadTester.cs
if($LASTEXITCODE){throw 'Reader compile failed'}
$ref=(Get-ChildItem C:\Windows\Microsoft.NET\Framework64\v4.0.30319 -Recurse -Filter netstandard.dll|Select-Object -First 1).FullName;& $csc /nologo /resource:Controller.png,Controller.png /platform:x64 /target:winexe "/r:$ref" /r:Nefarius.ViGEm.Client.dll /out:BlueGamepad.exe BlueGamepad.cs Theme.cs MouseMode.cs CoreBridge.cs Background.cs Multiplayer.cs Lobby.cs Routes.cs Display.cs
if($LASTEXITCODE){throw 'Application compile failed'}

