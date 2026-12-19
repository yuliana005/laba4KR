# Послойная модель архитектуры

Учебный сервис учёта заказов предприятия общественного питания. Архитектура реализована как слоистый монолит: серверные слои находятся в одном процессе .NET, зависимости связываются через DI. Postman — внешний клиент; SQLite — локальный файл, отдельного сервера СУБД нет.

```mermaid
flowchart TB
    Client["Клиент: Postman Desktop<br/>HTTP/1.1 + JSON, localhost:5050"]
    subgraph Server["Сервис: C# / .NET 9 / ASP.NET Core / Kestrel"]
        Controllers["Слой API: app/controllers<br/>DishesController, OrdersController<br/>Маршрутизация, HTTP-коды"]
        Schemas["Схемы: app/schemas<br/>DishRequest/Response, OrderRequest/Response<br/>OrderItemRequest/Response, StatusRequest<br/>DataAnnotations + System.Text.Json"]
        Services["Бизнес-логика: app/services<br/>DishService, OrderService<br/>Цены, суммы, позиции, переходы статусов"]
        Repos["Доступ к данным: app/repositories<br/>IDishRepository, DishRepository, OrderRepository<br/>LINQ + Entity Framework Core 9"]
        ORM["Хранение: app/data + app/models + app/migrations<br/>CateringDbContext; Dish, Order, OrderItem<br/>EF Core Sqlite; миграция InitialCreate"]
        Cross["Сквозные механизмы<br/>Внедрение зависимостей: ASP.NET Core DI, Scoped<br/>Ошибки: ServiceException → Problem Details<br/>Журналирование: ILogger + HTTP/MVC logs<br/>Конфигурация адреса: WebApplicationBuilder"]
    end
    DB[("SQLite: catering.db<br/>Dishes, Orders, OrderItems<br/>FK, CHECK, индексы, история миграций")]
    Client -->|"HTTP-запрос / JSON-ответ"| Controllers
    Controllers <-->|"Контракты ввода и вывода"| Schemas
    Controllers --> Services
    Services --> Repos
    Services -.->|"Используют DTO"| Schemas
    Repos --> ORM
    ORM -->|"SQL / Microsoft.Data.Sqlite"| DB
    Cross -.-> Controllers
    Cross -.-> Services
    Cross -.-> Repos
```

## Ответственность и связи

Контроллеры принимают HTTP и вызывают сервисы; SQL и правила расчёта в контроллерах отсутствуют. DTO задают внешний контракт, отделяя JSON от EF-сущностей и предотвращая циклическую сериализацию навигационных свойств. Сервисы проверяют бизнес-условия, преобразуют модели в ответы и вызывают репозитории. Репозитории выполняют операции EF Core. Контекст задаёт схему и связи, SQLite обеспечивает сохранение и ограничения.

На запрос создаётся один scoped-контекст: репозитории одной операции используют общую единицу работы. При создании заказа его позиции сохраняются одним SaveChanges с транзакцией EF Core. Связь заказа с позициями — каскадное удаление; удаление блюда, на которое ссылаются позиции, ограничено.

Сквозные механизмы не являются дополнительной последовательной ступенью обработки. Они обслуживают несколько слоёв: DI создаёт зависимости; middleware переводит ServiceException в HTTP-ошибку; ILogger записывает исключения; MVC выполняет валидацию и JSON-сериализацию. Аутентификация и авторизация в учебном сервисе не реализованы: запуск предназначен для локальной демонстрации.

## Пример: создание заказа

Postman → POST /api/orders → OrdersController → OrderService → DishRepository (проверка блюд и цены) → OrderRepository (сохранение) → CateringDbContext → SQLite. В ответе 201 возвращаются номер, позиции, фиксированные цены и рассчитанная сумма.

## Пример: запрет удаления блюда

DELETE /api/dishes/{id} → DishesController → DishService → DishRepository. Если блюдо используется в заказах, репозиторий отклоняет удаление; сервис формирует ServiceException(409), middleware возвращает Problem Details. На уровне SQLite дополнительно действует ограничение внешнего ключа.

Консольный режим ЛР №4 сохранён как дополнительный клиент внутри приложения (`--console`); он обращается к репозиторию/контексту напрямую. Основная показанная схема относится к REST API ЛР №5.

![Послойная модель](architecture.svg)
