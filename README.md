# FreeSWITCH PBX Management System

ASP.NET Core 8 tabanlı, Linux/Docker hedefli PBX yönetim MVP'si. Sistem FreeSWITCH ESL ile entegre olacak şekilde tasarlandı; MSSQL, JWT, SignalR, Serilog, Hangfire ve modüler Clean Architecture iskeleti hazırdır.

## Monorepo

- `backend/src/PbxManager.Domain`
- `backend/src/PbxManager.Application`
- `backend/src/PbxManager.Persistence`
- `backend/src/PbxManager.Infrastructure`
- `backend/src/PbxManager.Api`
- `frontend/src/PbxManager.WebUI`
- `docker`
- `docs`
- `scripts`

## Docker Setup

```bash
docker compose up -d --build
```

Servisler:

- API: `http://localhost:5000/swagger`
- WebUI: `http://localhost:5001`
- MSSQL: `localhost,1433`
- FreeSWITCH ESL: `localhost:8021`
- Redis: `localhost:6379`

Varsayılan admin:

- Kullanıcı: `admin`
- Şifre: `ChangeMe123!`

## Migration

```bash
dotnet tool install --global dotnet-ef
./scripts/create-migration.sh
dotnet ef database update --project backend/src/PbxManager.Persistence --startup-project backend/src/PbxManager.Api
```

API başlangıçta `Database.MigrateAsync()` çalıştırır.

## FreeSWITCH ESL

Docker konfigürasyonu:

- `docker/freeswitch/autoload_configs/event_socket.conf.xml`
- ESL port: `8021`
- Varsayılan parola: `ClueCon`

Production ortamında ESL parolasını değiştirin ve sadece güvenilir local network üzerinden erişime açın.

## Recordings

Ses kayıtları veritabanına binary olarak yazılmaz. Dosya sistemi hedefi:

```text
/recordings/YYYY/MM/DD/
```

MSSQL metadata alanları: `FileName`, `FilePath`, `FileSize`, `Duration`, `Format`, `CreatedAt`.

## MVP API

- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `GET/POST/PUT/DELETE /api/extensions`
- `GET /api/calls/active`
- `POST /api/calls/originate`
- `POST /api/calls/{uuid}/hangup`
- `POST /api/calls/{uuid}/transfer`
- `GET /api/cdr`
- `GET /api/queues`
- `GET /api/recordings`
- `GET /api/dashboard`

## Next Sprint

- Refresh token persistence and session management
- XML dialplan generation endpoints
- Queue agent assignment UI
- Recording MP3 conversion job
- SignalR push from ESL worker
- CSV/Excel export
- WebRTC and softphone module
