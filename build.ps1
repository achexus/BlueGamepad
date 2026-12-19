$ErrorActionPreference="Stop"
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path $csc)){throw 'Missing .NET Framework x64 compiler'}
& $csc /nologo /platform:x64 /out:GamepadTester.exe GamepadTester.cs
if($LASTEXITCODE){throw 'Reader compile failed'}
$ref=(Get-ChildItem C:\Windows\Microsoft.NET\Framework64\v4.0.30319 -Recurse -Filter netstandard.dll|Select-Object -First 1).FullName;& $csc /nologo /resource:Controller.png,Controller.png /platform:x64 /target:winexe "/r:$ref" /r:Nefarius.ViGEm.Client.dll /out:BlueGamepad.exe BlueGamepad.cs
if($LASTEXITCODE){throw 'Application compile failed'}

