. "$PSScriptRoot/config.ps1"
$tag = "${IMAGE_NAME}:${BACKEND_VERSION}"
$tagLatest = "${IMAGE_NAME}:latest"

# билдим образ
docker build -t $tag -t $tagLatest "$PSScriptRoot/../backend"
if ($LASTEXITCODE -ne 0) { exit 1 }


# пушим в cr
yc container registry configure-docker
if ($LASTEXITCODE -ne 0) { exit 1 }
docker push $tag
docker push $tagLatest
if ($LASTEXITCODE -ne 0) { exit 1 }

# деплоим
yc serverless container revision deploy `
  --container-id $CONTAINER_ID `
  --image $tagLatest `
  --cores 1 `
  --memory 256MB `
  --concurrency 16 `
  --execution-timeout 30s `
  --min-instances 2 `
  --service-account-id $SERVICE_ACCOUNT_ID `
  --environment "BACKEND_VERSION=$BACKEND_VERSION,YDB_ENDPOINT=$YDB_ENDPOINT,YDB_DATABASE=$YDB_DATABASE"

if ($LASTEXITCODE -ne 0) { exit 1 }
