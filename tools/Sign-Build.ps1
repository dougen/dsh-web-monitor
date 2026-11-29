<#
.SYNOPSIS
  给发布产物（默认 dist\DshWebMonitor.exe）加 Authenticode 代码签名并校验结果。

.DESCRIPTION
  证书来源优先级：
    1. -Thumbprint 指定的当前用户 / 本机证书存储中的证书；
    2. -PfxPath 指定的 .pfx（密码读环境变量 DSHWM_PFX_PASSWORD，避免出现在命令行历史）；
    3. 按 -Subject 在证书存储中查找带私钥的代码签名证书（取最新一张）。

  正式发布应使用 CA 签发的代码签名证书（OV / EV），未受信任的证书无法消除 SmartScreen 提示。

.EXAMPLE
  pwsh tools/Sign-Build.ps1 -Thumbprint 0123ABCD...

.EXAMPLE
  $env:DSHWM_PFX_PASSWORD = '...'; pwsh tools/Sign-Build.ps1 -PfxPath C:\secure\dshwm.pfx
#>
[CmdletBinding()]
param(
    [string]$Path = (Join-Path $PSScriptRoot '..\dist\DshWebMonitor.exe'),
    [string]$Thumbprint = '',
    [string]$Subject = 'dsh Web Monitor',
    [string]$PfxPath = '',
    [string]$TimestampUrl = 'http://timestamp.digicert.com'
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path $Path)) {
    throw "找不到待签名文件：$Path（请先执行 dotnet publish）"
}

$file = (Resolve-Path $Path).Path
$certificate = $null

if ($Thumbprint) {
    foreach ($store in @('Cert:\CurrentUser\My', 'Cert:\LocalMachine\My')) {
        $candidate = Get-Item (Join-Path $store $Thumbprint) -ErrorAction SilentlyContinue
        if ($candidate) {
            $certificate = $candidate
            break
        }
    }

    if (-not $certificate) {
        throw "证书存储中找不到指纹为 $Thumbprint 的证书"
    }
}
elseif ($PfxPath) {
    $passwordText = $env:DSHWM_PFX_PASSWORD
    if ([string]::IsNullOrEmpty($passwordText)) {
        throw '使用 -PfxPath 时必须先设置环境变量 DSHWM_PFX_PASSWORD'
    }

    $securePassword = ConvertTo-SecureString -String $passwordText -AsPlainText -Force
    $certificate = Import-PfxCertificate -FilePath $PfxPath -CertStoreLocation 'Cert:\CurrentUser\My' -Password $securePassword
}
else {
    $certificate = Get-ChildItem 'Cert:\CurrentUser\My', 'Cert:\LocalMachine\My' |
        Where-Object { $_.HasPrivateKey -and $_.Subject -like "*$Subject*" } |
        Sort-Object NotAfter -Descending |
        Select-Object -First 1

    if (-not $certificate) {
        throw "证书存储中找不到主题包含「$Subject」且带私钥的证书；请指定 -Thumbprint 或 -PfxPath"
    }
}

$signature = Set-AuthenticodeSignature -FilePath $file -Certificate $certificate -TimestampServer $TimestampUrl -HashAlgorithm SHA256

# 用 CA 证书签名后状态应为 Valid；若为 UnknownError / NotTrusted，说明证书链不受信任。
$signature | Format-List Status, StatusMessage, Path
$signature.SignerCertificate | Format-List Subject, Thumbprint, NotAfter
