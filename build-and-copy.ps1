#!/usr/bin/env pwsh
<#
.SYNOPSIS
Builds Photino.NET and copies the library into the configured projects.

.DESCRIPTION
The targets come from a JSON config file, so this script contains no project paths or names.

Create build-and-copy.config.json (git-ignored) from build-and-copy.config.example.json:

    {
      "configuration": "Release",
      "framework": "net11.0",
      "libsDirectory": "Libs",
      "targets": [
        { "name": "MyApp", "path": "../MyApp/MyApp" }
      ]
    }

Each target gets <target>/<libsDirectory>/Photino.NET.dll. A target that does not take the library
from a project reference (the apps that ship it as a binary) needs that copy.

.PARAMETER Config
Config file. Defaults to build-and-copy.config.json next to this script.

.EXAMPLE
pwsh ./build-and-copy.ps1
#>
[CmdletBinding()]
param(
    [string]$Config = (Join-Path $PSScriptRoot 'build-and-copy.config.json')
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path $Config)) {
    throw "Config not found: $Config. Copy build-and-copy.config.example.json to build-and-copy.config.json and edit it."
}

$settings = Get-Content $Config -Raw | ConvertFrom-Json
$configuration = if ($settings.configuration) { $settings.configuration } else { 'Release' }
$framework = if ($settings.framework) { $settings.framework } else { 'net11.0' }
$libsDefault = if ($settings.libsDirectory) { $settings.libsDirectory } else { 'Libs' }

$project = Join-Path $PSScriptRoot 'Photino.NET/Photino.NET.csproj'
if (-not (Test-Path $project)) { throw "Project not found: $project" }

Write-Host "Building Photino.NET ($configuration, $framework)..." -ForegroundColor Cyan
dotnet build $project -c $configuration -f $framework --nologo
if ($LASTEXITCODE -ne 0) { throw 'dotnet build failed' }

$source = Join-Path $PSScriptRoot "Photino.NET/bin/$configuration/$framework/Photino.NET.dll"
if (-not (Test-Path $source)) { throw "Library not found: $source" }

$sourceHash = (Get-FileHash $source -Algorithm SHA256).Hash
$version = [Reflection.AssemblyName]::GetAssemblyName($source).Version

foreach ($target in $settings.targets) {
    $libs = if ($target.libsDirectory) { $target.libsDirectory } else { $libsDefault }

    # A target path in the config is relative to this repository, not to wherever the script was
    # started from, so running it from another folder does not silently find nothing.
    $app = [IO.Path]::GetFullPath($target.path, $PSScriptRoot)
    $directory = Join-Path $app $libs

    if (-not (Test-Path $app)) {
        Write-Warning "Skipping $($target.name): $app does not exist"
        continue
    }

    New-Item -ItemType Directory -Force -Path $directory | Out-Null
    $destination = Join-Path $directory 'Photino.NET.dll'

    $currentHash = if (Test-Path $destination) { (Get-FileHash $destination -Algorithm SHA256).Hash } else { '' }
    if ($currentHash -eq $sourceHash) {
        Write-Host "Up to date: $destination" -ForegroundColor DarkGray
        continue
    }

    Copy-Item $source $destination -Force
    Write-Host "Copied $version to $destination" -ForegroundColor Green
}

Write-Host 'Done.' -ForegroundColor Green
