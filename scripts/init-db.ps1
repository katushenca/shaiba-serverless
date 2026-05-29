. "$PSScriptRoot/config.ps1"


$image = "${IMAGE_NAME}:latest"

docker run --rm `
  -e YDB_ENDPOINT="$YDB_ENDPOINT" `
  -e YDB_DATABASE="$YDB_DATABASE" `
  -e SA_KEY_FILE="/sa-key.json" `
  -v "${env:USERPROFILE}/.yc/sa-key.json:/sa-key.json:ro" `
  $image `
  dotnet Shaiba.dll --init-db

