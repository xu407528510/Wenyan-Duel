param([string]$OutputPath = (Join-Path $PSScriptRoot 'WenyanQuiz.exe'))

$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    throw 'The Windows .NET Framework C# compiler is required.'
}

$sourceFiles = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' -File)
$manifest = Join-Path $PSScriptRoot 'src\app.manifest'
$artwork = Join-Path $PSScriptRoot 'assets\landscape.png'
$characters = Join-Path $PSScriptRoot 'assets\characters.png'
$compilerArguments = @(
    '/nologo', '/codepage:65001', '/target:winexe', '/platform:anycpu', '/optimize+',
    '/reference:System.Windows.Forms.dll', '/reference:System.Drawing.dll',
    "/win32manifest:$manifest", "/resource:$artwork,landscape.png",
    "/resource:$characters,characters.png", "/out:$OutputPath"
)
$compilerArguments += $sourceFiles.FullName
foreach ($name in 'quiz-music.wav', 'correct-a.wav', 'correct-b.wav', 'correct-both.wav') {
    $audioFile = Join-Path $PSScriptRoot "assets\$name"
    $compilerArguments += "/resource:$audioFile,$name"
}
& $compiler @compilerArguments
if ($LASTEXITCODE -ne 0) { throw "C# compilation failed (exit code $LASTEXITCODE)." }
Get-Item -LiteralPath $OutputPath
