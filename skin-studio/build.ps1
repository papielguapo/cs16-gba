param([string]$Output = "CS16-Skin-Studio.exe")
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $framework = Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319'
    $compiler = Join-Path $framework 'csc.exe'
    if (!(Test-Path -LiteralPath $compiler)) { throw "Windows x64 with .NET Framework 4.8 is required." }
    $options = @('/nologo','/target:winexe','/platform:x64','/codepage:65001','/optimize+','/checked-','/win32icon:Studio.ico',
        "/out:$Output","/lib:$framework\WPF",'/r:WindowsBase.dll','/r:PresentationFramework.dll','/r:PresentationCore.dll',
        '/r:System.Xaml.dll','/r:System.IO.Compression.dll','/resource:Studio.xaml,ui','/resource:Studio.ico,ico',
        '/resource:Dust.bin,scene','/resource:Link4.engine,engine','/resource:AK.grip,ak','/resource:M4.grip,m4')
    & $compiler @options Studio.cs Cart.cs Skin.cs Packages.cs Gold.cs Grips.cs CollectionFile.cs
    if ($LASTEXITCODE) {throw "Build failed ($LASTEXITCODE)."}
    Get-FileHash -LiteralPath $Output
} finally {
    Pop-Location
}
