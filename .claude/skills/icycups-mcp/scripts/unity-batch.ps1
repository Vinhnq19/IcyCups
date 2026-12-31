<#
.SYNOPSIS
  Compile, test or build the project with the Unity Editor closed.
.EXAMPLE
  powershell -ExecutionPolicy Bypass -File .claude/skills/icycups-mcp/scripts/unity-batch.ps1 -Mode editmode
#>
param(
    [ValidateSet('compile', 'editmode', 'playmode', 'web', 'android', 'web-dev', 'android-dev')][string]$Mode = 'compile',
    [string]$Filter
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..\..')).Path

function Find-UnityEditor {
    if ($env:UNITY_EXE) {
        if (Test-Path $env:UNITY_EXE) { return $env:UNITY_EXE }
        throw "UNITY_EXE points to a missing file: $env:UNITY_EXE"
    }
    $versionFile = Get-Content (Join-Path $root 'ProjectSettings/ProjectVersion.txt') -Raw
    $version = [regex]::Match($versionFile, 'm_EditorVersion:\s*(\S+)').Groups[1].Value
    $folders = @(Join-Path $env:ProgramFiles 'Unity\Hub\Editor')
    $custom = Join-Path $env:APPDATA 'UnityHub\secondaryInstallPath.json'
    if (Test-Path $custom) {
        $path = Get-Content $custom -Raw | ConvertFrom-Json
        if ($path) { $folders += $path }
    }
    foreach ($folder in $folders) {
        $exe = Join-Path $folder "$version\Editor\Unity.exe"
        if (Test-Path $exe) { return $exe }
    }
    throw "Unity $version not found. Install it in Unity Hub or set UNITY_EXE."
}

# An open Editor holds this file exclusively; a leftover from a crash can be opened.
$lock = Join-Path $root 'Temp\UnityLockfile'
if (Test-Path $lock) {
    try { [IO.File]::Open($lock, 'Open', 'ReadWrite', 'None').Close() }
    catch { Write-Output 'The Editor has this project open. Use mcp__UnityMCP__* or close it first.'; exit 2 }
}

$unity = Find-UnityEditor
$logs = New-Item -ItemType Directory -Force (Join-Path $root 'Logs')
$log = Join-Path $logs "icycups-$Mode.log"
$results = Join-Path $logs "icycups-$Mode.xml"
Remove-Item $log, $results -ErrorAction SilentlyContinue

$unityArgs = "-batchmode -nographics -projectPath `"$root`" -logFile `"$log`""
$builds = @{
    'web' = 'WebGL', 'Web'; 'web-dev' = 'WebGL', 'WebDevelopment'
    'android' = 'Android', 'Android'; 'android-dev' = 'Android', 'AndroidDevelopment'
}
if ($Mode -eq 'compile') { $unityArgs += ' -quit' }
elseif ($builds.ContainsKey($Mode)) {
    $target, $method = $builds[$Mode]
    $output = Join-Path $root "Build\$method"
    # Old files would stay next to the new ones, because their names contain a hash.
    if (Test-Path $output) { Remove-Item $output -Recurse -Force }
    $unityArgs += " -buildTarget $target -executeMethod IcyCups.Tools.PlayerBuilds.$method -buildOutput `"$output`""
}
else {
    $unityArgs += " -runTests -testPlatform $Mode -testResults `"$results`""
    if ($Filter) { $unityArgs += " -testFilter `"$Filter`"" }
}
$process = Start-Process -FilePath $unity -ArgumentList $unityArgs -PassThru -Wait
$code = $process.ExitCode

$compileErrors = @()
if (Test-Path $log) { $compileErrors = @(Select-String -Path $log -Pattern 'error CS\d+' | ForEach-Object Line | Sort-Object -Unique) }
if ($compileErrors) {
    $compileErrors | Select-Object -First 20
    Write-Output "FAILED: $($compileErrors.Count) compile error(s)"
    exit 1
}
if ($builds.ContainsKey($Mode)) {
    Select-String -Path $log -Pattern '^\[build\]|^Error building|error: ' | Select-Object -First 30 | ForEach-Object Line
}
elseif ($Mode -ne 'compile') {
    if (-not (Test-Path $results)) { Write-Output "FAILED: no test results, Unity exit code $code. Log: Logs/icycups-$Mode.log"; exit 1 }
    [xml]$xml = Get-Content $results -Raw
    $run = $xml.'test-run'
    $xml.SelectNodes("//test-case[@result='Failed']") | Select-Object -First 20 | ForEach-Object {
        Write-Output "FAIL $($_.fullname): $($_.failure.message.InnerText)"
    }
    Write-Output "Tests: $($run.total) total, $($run.passed) passed, $($run.failed) failed"
    if ([int]$run.total -eq 0) { Write-Output 'FAILED: no test ran'; exit 1 }
}
if ($code -ne 0) { Write-Output "FAILED: Unity exit code $code. Log: Logs/icycups-$Mode.log"; exit 1 }
Write-Output "OK: $Mode"
