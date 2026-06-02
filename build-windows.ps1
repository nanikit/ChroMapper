$Workspace = $PSScriptRoot

$ErrorActionPreference = "Stop"

$versionFile = Join-Path $Workspace "ProjectSettings/ProjectVersion.txt"
$editorVersionLine = Get-Content -LiteralPath $versionFile |
    Where-Object { $_ -like "m_EditorVersion:*" } |
    Select-Object -First 1

if ([string]::IsNullOrWhiteSpace($editorVersionLine)) {
    throw "Could not find m_EditorVersion in $versionFile."
}

$editorVersion = $editorVersionLine -replace "^m_EditorVersion:\s*", ""
$unityExe = $env:UNITY_EXE

if ([string]::IsNullOrWhiteSpace($unityExe)) {
    $unityExe = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$editorVersion/Editor/Unity.exe"
}

if (!(Test-Path -LiteralPath $unityExe)) {
    throw "Unity executable not found. Set UNITY_EXE or install Unity $editorVersion through Unity Hub."
}

$defaultBuildPath = Join-Path $Workspace "Build/ChroMapper.exe"
if ([string]::IsNullOrWhiteSpace($env:CM_BUILD_PATH)) {
    $env:CM_BUILD_PATH = $defaultBuildPath
}

$buildDirectory = Split-Path -Parent $env:CM_BUILD_PATH
if (!(Test-Path -LiteralPath $buildDirectory)) {
    New-Item -ItemType Directory -Path $buildDirectory -Force | Out-Null
}

& $unityExe -batchmode -quit -projectPath $Workspace -executeMethod "LocalBuild.BuildWindows" -logFile - | Write-Output
exit $LASTEXITCODE
