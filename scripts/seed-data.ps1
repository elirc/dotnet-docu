param(
    [string]$BaseUrl = "https://localhost:7001",
    [string]$Email = "avery@netdocu.local",
    [string]$Password = "NetDocu123!",
    [string]$Name = "Avery Stone"
)

$ErrorActionPreference = "Stop"

function Invoke-NetDocuJson {
    param(
        [string]$Method,
        [string]$Path,
        [object]$Body,
        [string]$Token
    )

    $headers = @{}
    if ($Token) {
        $headers.Authorization = "Bearer $Token"
    }

    $json = $null
    if ($null -ne $Body) {
        $json = $Body | ConvertTo-Json -Depth 10
    }

    Invoke-RestMethod -Method $Method -Uri "$BaseUrl$Path" -Headers $headers -ContentType "application/json" -Body $json
}

try {
    $auth = Invoke-NetDocuJson -Method Post -Path "/api/v1/auth/register" -Body @{
        name = $Name
        email = $Email
        password = $Password
    }
}
catch {
    $auth = Invoke-NetDocuJson -Method Post -Path "/api/v1/auth/login" -Body @{
        email = $Email
        password = $Password
    }
}

$token = $auth.token
$document = Invoke-NetDocuJson -Method Post -Path "/api/v1/documents" -Token $token -Body @{
    name = "Mutual NDA - Northwind.pdf"
}

$envelope = Invoke-NetDocuJson -Method Post -Path "/api/v1/envelopes" -Token $token -Body @{
    subject = "Mutual NDA for signature"
    message = "Please review and sign before Friday."
    documentId = $document.id
    recipients = @(
        @{
            name = "Jordan Lee"
            email = "jordan@northwind.local"
            routingOrder = 1
        }
    )
}

$sent = Invoke-NetDocuJson -Method Post -Path "/api/v1/envelopes/$($envelope.id)/send" -Token $token
$fields = @($sent.fields | ForEach-Object {
    @{
        id = $_.id
        label = $_.label
        signedValue = if ($_.label -eq "Date") { (Get-Date).ToString("yyyy-MM-dd") } else { "Jordan Lee" }
    }
})

$signed = Invoke-NetDocuJson -Method Post -Path "/api/v1/envelopes/$($envelope.id)/sign" -Token $token -Body @{
    fields = $fields
}

$signed | ConvertTo-Json -Depth 10
