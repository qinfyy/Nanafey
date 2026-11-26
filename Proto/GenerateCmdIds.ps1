$ErrorActionPreference = 'Stop'
$commands = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'cmdid.json') -Raw | ConvertFrom-Json -AsHashtable
$names = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
$lines = [System.Collections.Generic.List[string]]::new()
$lines.Add('// Generated from cmdid.json by GenerateCmdIds.ps1.')
$lines.Add('namespace Ellen.Proto;')
$lines.Add('')
$lines.Add('public enum CmdIds : ushort')
$lines.Add('{')
$lines.Add('    None = 0,')
foreach ($entry in ($commands.GetEnumerator() | Sort-Object { [int]$_.Key })) {
    $id = [int]$entry.Key
    $name = [string]$entry.Value
    if ($id -lt 1 -or $id -gt 65535 -or $name -notmatch '^[A-Za-z_][A-Za-z0-9_]*$' -or !$names.Add($name)) {
        throw "Invalid command entry: $id / $name"
    }
    $lines.Add("    $name = $id,")
}
$lines.Add('}')
[System.IO.File]::WriteAllText((Join-Path $PSScriptRoot 'CmdIds.cs'), ($lines -join "`n") + "`n", [System.Text.UTF8Encoding]::new($false))
