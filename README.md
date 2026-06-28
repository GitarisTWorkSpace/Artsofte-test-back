# Artsofte test task

Тестовое ASP.NET Core приложение с MVC страницами, REST API, общей бизнес-логикой и переключаемым хранилищем пользователей.

## Архитектура

- `Api` - ASP.NET Core MVC + API controllers, cookie аутентификация, Razor станицы, `Program.cs`.
- `Logic` - use cases приложения: `AccountManager`, bcrypt хеширование.
- `Domain` - сущность `User`, DTO, validation attributes, repository contracts.
- `Infrastructure.InMemory` - хранение пользователей в памяти приложения.
- `Infrastructure.PostgreSQL` - EF Core repository, `AppDbContext`, миграции, авто миграции при старте.
- `Infrastructure.Redis` - Redis repository с JSON user хранилишем and phone/email индексы.

Пароли хранятся через bcrypt (`BCrypt.Net-Next`). MVC и REST API используют одну cookie authentication схему.

## Routes

MVC:

- `GET /account/register`
- `POST /account/register`
- `GET /account/login`
- `POST /account/login`
- `GET /cabinet`
- `POST /account/logout`

REST API:

- `POST /api/account/register`
- `POST /api/account/login`
- `GET /api/account/get-my-info`
- `POST /api/accpunt/logout`
- `POST /api/account/logout`

Swagger UI:

- `/swagger`

## Конфигурация

Storage provider выбирается в `Api/appsettings.json`:

```json
{
  "Storage": {
    "Provider": "InMemory"
  }
}
```

Допустимые значения:

- `InMemory`
- `PostgreSQL`
- `Redis`

Connection strings:

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=artsofte;Username=artsofte;Password=artsofte",
    "Redis": "localhost:6379"
  }
}
```

## Local run

Сборка:

```powershell
dotnet restore Artsofte.slnx
dotnet build Artsofte.slnx --no-restore
```

Запуск по умолчанию с `InMemory` хранилищем:

```powershell
dotnet run --project Api/Api.csproj
```

## Docker

Сборка и запуск API, PostgreSQL, and Redis:

```powershell
docker compose up --build
```

Docker compose сервисы:

- API: `http://localhost:5000`
- PostgreSQL: `localhost:5432`
- Redis: `localhost:6379`

В Docker Compose API использует PostgreSQL по умолчанию:

```yaml
Storage__Provider: PostgreSQL
```
