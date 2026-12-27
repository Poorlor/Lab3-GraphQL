# Кинотеатр на Blazor и GraphQL

Откройте `GraphQL.slnx` в Visual Studio с поддержкой .NET 10 и запустите проект `GraphQL` с профилем `http`.

Для запуска из терминала выполните в папке репозитория команду

```powershell
dotnet run --project GraphQL --launch-profile http
```

Репертуар доступен по адресу `http://localhost:5070`, отчёт по фильму — по адресу `http://localhost:5070/report`, редактор запросов GraphQL — по адресу `http://localhost:5070/graphql`.

При первом запуске сервер создаёт файл `GraphQL/cinema.db` и заполняет его демонстрационными данными. Для работы с PostgreSQL задайте строку подключения в переменной окружения `ConnectionStrings__DefaultConnection`. Локальный контейнер PostgreSQL можно запустить командой `docker compose up -d --wait`. Имя базы, пользователя и пароль для этого контейнера указаны в `docker-compose.yaml`.
