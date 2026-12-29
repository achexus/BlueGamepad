Set-Location $PSScriptRoot
$s=Get-Content BlueGamepad.cs -Raw -Encoding UTF8
$s=$s.Replace('if(args.Contains("--test"))w.Test();','if(args.Contains("--suite"))w.Suite();else if(args.Contains("--test"))w.Test();')
$s|Set-Content SuiteMain.tmp.cs -Encoding UTF8
$ref=(Get-ChildItem C:\Windows\Microsoft.NET\Framework64\v4.0.30319 -Recurse -Filter netstandard.dll|Select-Object -First 1).FullName
$csc='C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$opts=@()
if(Test-Path DriftTests.cs){$opts=@('/define:DRIFT','DriftTests.cs')}
& $csc /nologo /resource:Controller.png,Controller.png /platform:x64 /target:winexe "/r:$ref" /r:Nefarius.ViGEm.Client.dll /out:Suite.exe SuiteMain.tmp.cs RegressionTests.cs Theme.cs MouseMode.cs CoreBridge.cs Background.cs Multiplayer.cs Lobby.cs Routes.cs Display.cs @opts
if($LASTEXITCODE){throw 'Compile error'}
$p=Start-Process .\Suite.exe -ArgumentList '--suite' -WindowStyle Hidden -PassThru -Wait
if($p.ExitCode){throw 'Suite failure'}
$r=Get-Content cases.tsv; $r.Count;$r|Where-Object {$_ -like 'FAIL*'}
if($r -match '^FAIL'){throw 'Test failure'}




$p=Start-Process .\BlueGamepad.exe -ArgumentList '--test' -WindowStyle Hidden -PassThru -Wait
if($p.ExitCode){throw 'SDL integration failed'}
