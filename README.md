**Живой адрес:** https://www.katushensa-project.work.gd

Работает так:
Browser -> API Gateway -> /api/* -> Serverless Container
                       ->/* -> Object Storage (статический фронт)
### 1. Заполнить конфиг

Открыть `scripts/config.ps1` и заполнить все значения:

- `FOLDER_ID` - `yc config get folder-id`
- `REGISTRY_ID` - `yc container registry get --name shaiba-registry`
- `CONTAINER_ID` - `yc serverless container get --name shaiba-backend`
- `SERVICE_ACCOUNT_ID` - `yc iam service-account get --name shaiba-sa`
- `GATEWAY_ID` - `yc serverless api-gateway get --name shaiba-gateway`
- `YDB_DATABASE`- `yc ydb database get --name shaiba-db` путь из поля `endpoint`

### 2. Создать SA key для локального запуска скриптов

```bash
mkdir -p ~/.yc
yc iam key create --service-account-name shaiba-sa --output ~/.yc/sa-key.json
```

### 3. Задеплоить бэкенд

```powershell
powershell -ExecutionPolicy Bypass -File ./scripts/deploy-backend.ps1
```

### 4. Создать схему в YDB

```powershell
powershell -ExecutionPolicy Bypass -File ./scripts/init-db.ps1
```

### 5. Задеплоить фронтенд

```powershell
powershell -ExecutionPolicy Bypass -File ./scripts/deploy-frontend.ps1
```
