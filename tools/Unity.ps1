param([switch]$Test, [string]$Editor)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$project=Join-Path $root 'MISPRINT'
$version=((Get-Content "$project/ProjectSettings/ProjectVersion.txt" -First 1) -split ': ')[1]
if(!$Editor) {
    $Editor=@("$env:LOCALAPPDATA/Unity/Editors/$version/Editor/Unity.exe","$env:ProgramFiles/Unity/Hub/Editor/$version/Editor/Unity.exe") |
        Where-Object {Test-Path -LiteralPath $_} | Select-Object -First 1
}
if(!$Editor -or !(Test-Path -LiteralPath $Editor)) {throw "Install Unity $version or pass -Editor with the path to its Unity.exe."}
if(Test-Path "$project/Temp/UnityLockfile"){throw 'Close this project in the editor before running the command-line build.'}
$logs=Join-Path $root 'Workshop'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
function Invoke-MisprintCheck([string]$file,[string]$options,[string]$name,[string]$success) {
    $log=Join-Path $logs "$name.log"
    $process=Start-Process -FilePath $file -WindowStyle Hidden -PassThru -WorkingDirectory $root -ArgumentList "$options -logFile `"$log`""
    if(!$process.WaitForExit(900000)){throw "$name took more than 15 minutes. See $log."}
    if($process.ExitCode -ne 0 -or !(Select-String -LiteralPath $log -Pattern $success -Quiet) -or
        (Select-String -LiteralPath $log -Pattern 'Shader error in|error CS[0-9]' -Quiet)){
        throw "$name failed. See $log."
    }
    Select-String -LiteralPath $log -Pattern $success | ForEach-Object {$_.Line}
}
Invoke-MisprintCheck $Editor "-batchmode -nographics -quit -projectPath `"$project`" -executeMethod PrintEdition.Build" 'build' 'EDITION READY'
if($Test){
    $checks=[ordered]@{campaign='CAMPAIGN COMPLETE 0 failures';controls='CONTROLS COMPLETE 0 errors';range='RANGE COMPLETE 0 errors';proof='PROOF COMPLETE';tour='TOUR COMPLETE'}
    foreach($name in $checks.Keys) {
        $argsForGame="-screen-fullscreen 0 -screen-width 1280 -screen-height 720 -$name"
        if($name -in 'campaign','tour','range'){$argsForGame+=' -batchmode -nographics -samples'}
        Invoke-MisprintCheck "$root/Play/MISPRINT.exe" $argsForGame $name $checks[$name]
    }
}
