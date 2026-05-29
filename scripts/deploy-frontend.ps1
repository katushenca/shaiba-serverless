. "$PSScriptRoot/config.ps1"

$frontendDir = "$PSScriptRoot/../frontend"

Get-ChildItem -Path $frontendDir -File | ForEach-Object {
    $file = $_.FullName
    $key  = $_.Name

    $contentType = switch ($_.Extension) {
        ".html" { "text/html; charset=utf-8" }
        ".js"   { "application/javascript; charset=utf-8" }
        ".css"  { "text/css; charset=utf-8" }
        default { "application/octet-stream" }
    }

   # загружаем в бакет
    yc storage s3api put-object `
      --bucket $BUCKET_NAME `
      --key $key `
      --body $file `
      --content-type $contentType

    if ($LASTEXITCODE -ne 0) { Write-Error "fail"; exit 1 }
}