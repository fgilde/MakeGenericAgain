# Run with pwsh after building the net10.0 target.
param([string]$Tool = "$PSScriptRoot/../MakeGenericAgain/bin/Debug/net10.0/MakeGenericAgain.dll")
$ErrorActionPreference = 'Stop'
$source = [IO.Path]::GetTempFileName()
$output = [IO.Path]::GetTempFileName()
try {
    $cases = @(
        'BoxOfString a; BoxOfStringBuilder b; LegacyBoxOfString c;'
        'PageOfListOfInteger d; DateTimeOffset e;'
        'NS.BoxOfStringBuilder f; BoxOfString g;'
    )
    $expected = @(
        'Box<string> a; Box<StringBuilder> b; LegacyBoxOfString c;'
        'Page<List<int>> d; DateTimeOffset e;'
        'NS.Box<StringBuilder> f; Box<string> g;'
    )
    [IO.File]::WriteAllLines($source, $cases)
    dotnet $Tool -f $source -o $output -i LegacyBoxOfString
    if ($LASTEXITCODE -ne 0) { throw "Tool exited with $LASTEXITCODE" }
    $actual = [IO.File]::ReadAllLines($output)
    if (($actual -join "`n") -cne ($expected -join "`n")) {
        throw "Unexpected output`n$($actual -join [Environment]::NewLine)"
    }
}
finally {
    [IO.File]::Delete($source)
    [IO.File]::Delete($output)
}
