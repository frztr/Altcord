# Altcord Deployment

Директория `deployment/` содержит всё необходимое для развёртывания Altcord на VPS через Docker Compose.

В обычном сценарии папку `deployment/` можно скопировать на VPS как есть и изменить только `.env`.

## Состав

Поднимаются следующие сервисы:

- `postgres` — PostgreSQL.
- `minio` — S3-совместимое хранилище вложений.
- `minio-init` — создание bucket в MinIO.
- `livekit-config` — генерация LiveKit config из `.env`.
- `livekit` — self-hosted LiveKit.
- `altcord-webapp` — backend API, образ `frztr/altcord:dev`.
- `altcord-client` — frontend, образ `frztr/altcord-client:dev`.
- `nginx` — reverse proxy и HTTPS.
- `certgen` — генерация self-signed сертификата под IP VPS.
- `firewall-init` — открытие нужных портов через `iptables`.

## Требования к VPS

Минимально:

- Linux VPS с публичным IPv4.
- Docker.
- Docker Compose plugin.
- 2 GB RAM или 1 GB RAM + swap.

Для VPS с 1 GB RAM рекомендуется добавить swap:

```bash
sudo fallocate -l 2G /swapfile
sudo chmod 600 /swapfile
sudo mkswap /swapfile
sudo swapon /swapfile
echo '/swapfile none swap sw 0 0' | sudo tee -a /etc/fstab
free -h