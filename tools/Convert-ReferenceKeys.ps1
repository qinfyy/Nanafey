#requires -Version 7.0
param(
    [string]$ReferenceRoot = (Join-Path $PSScriptRoot '../..'),
    [string]$OutputDirectory = (Join-Path $PSScriptRoot '../Ellen/Keys'),
    [string]$ClientDumpPath = 'D:\Games\NexusAnima Game\DUMP\Script_IDA\il2cpp.json',
    [string]$PatchAssetsDirectory = (Join-Path $PSScriptRoot '../../ABCPatch/assets')
)

$ErrorActionPreference = 'Stop'
$null = New-Item -ItemType Directory -Path $OutputDirectory -Force
$utf8 = [System.Text.UTF8Encoding]::new($false)

function Export-ReferenceKey([string]$Source, [string]$Name, [string]$Format) {
    $rsa = [System.Security.Cryptography.RSA]::Create()
    $der = [System.IO.File]::ReadAllBytes((Join-Path $ReferenceRoot $Source))
    try {
        $read = 0
        switch ($Format) {
            'Pkcs8' { $rsa.ImportPkcs8PrivateKey($der, [ref]$read) }
            'Pkcs1Private' { $rsa.ImportRSAPrivateKey($der, [ref]$read) }
            default { throw '未知的参考密钥格式。' }
        }
        if ($read -ne $der.Length) { throw '参考密钥包含未读取的数据。' }
        Write-KeyXml $Name $rsa
        Write-PatchPublicKey $Name $rsa
    }
    finally {
        [System.Security.Cryptography.CryptographicOperations]::ZeroMemory($der)
        $rsa.Dispose()
    }
}

function Write-RsaXml([string]$Path, [System.Security.Cryptography.RSA]$Rsa, [bool]$IncludePrivateParameters) {
    $xml = [System.Xml.Linq.XElement]::Parse($Rsa.ToXmlString($IncludePrivateParameters))
    $settings = [System.Xml.XmlWriterSettings]::new()
    $settings.Indent = $true
    $settings.IndentChars = '    '
    $settings.OmitXmlDeclaration = $true
    $text = [System.Text.StringBuilder]::new()
    $writer = [System.Xml.XmlWriter]::Create($text, $settings)
    try { $xml.Save($writer) }
    finally { $writer.Dispose() }
    [System.IO.File]::WriteAllText($Path, $text.ToString() + [Environment]::NewLine, $utf8)
}

function Write-KeyXml([string]$Name, [System.Security.Cryptography.RSA]$Rsa) {
    $path = Join-Path $OutputDirectory ($Name + 'PrivateKey.xml')
    Write-RsaXml $path $Rsa $true
    Get-Item -LiteralPath $path | Select-Object Name, Length
}

function Write-PatchPublicKey([string]$Name, [System.Security.Cryptography.RSA]$Rsa) {
    $fileName = switch ($Name) {
        'Sdk' { 'sdk_public_key.xml' }
        'Dispatch' { 'server_public_key.xml' }
        default { throw '未知的 Patch 公钥类型。' }
    }
    $null = New-Item -ItemType Directory -Path $PatchAssetsDirectory -Force
    $path = Join-Path $PatchAssetsDirectory $fileName
    Write-RsaXml $path $Rsa $false
    Get-Item -LiteralPath $path | Select-Object Name, Length
}

function Export-ClientPrivateKey {
    $reference = [System.Security.Cryptography.RSA]::Create()
    $client = [System.Security.Cryptography.RSA]::Create()
    $dump = $null
    try {
        $der = [System.IO.File]::ReadAllBytes((Join-Path $ReferenceRoot 'parayaya-ns/dispatch-server/client_public_key.der'))
        $read = 0
        $reference.ImportRSAPublicKey($der, [ref]$read)
        if ($read -ne $der.Length) { throw '参考客户端公钥包含未读取的数据。' }
        $expected = $reference.ToXmlString($false)
        $dump = [System.Text.Json.JsonDocument]::Parse([System.IO.File]::ReadAllText($ClientDumpPath))
        $found = $false
        foreach ($literal in $dump.RootElement.GetProperty('addressMap').GetProperty('stringLiterals').EnumerateArray()) {
            $xml = $literal.GetProperty('string').GetString()
            if (!$xml.TrimStart().StartsWith('<RSAKeyValue>') -or !$xml.Contains('<D>')) { continue }
            $client.FromXmlString($xml)
            if ($client.ToXmlString($false) -cne $expected) { continue }
            if ($found) { throw '客户端 Dump 中存在重复的 Dispatch 私钥。' }
            Write-KeyXml 'DispatchClient' $client
            $found = $true
        }
        if (!$found) { throw '客户端 Dump 中没有与参考服公钥配套的 Dispatch 私钥。' }
    }
    finally {
        if ($null -ne $dump) { $dump.Dispose() }
        $client.Dispose()
        $reference.Dispose()
    }
}

Export-ReferenceKey 'hoyo-sdk/rsa/private_key.der' 'Sdk' 'Pkcs8'
Export-ReferenceKey 'parayaya-ns/dispatch-server/server_private_key.der' 'Dispatch' 'Pkcs1Private'
Export-ClientPrivateKey
