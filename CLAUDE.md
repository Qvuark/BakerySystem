## Документація

Vault: `/Users/dev/DEV/brain/bakery_vault/`

Читай тільки коли потрібно:

- `13_Execution_Roadmap.md` — **детальний пошаговий план: що робити, в якому порядку, checkpoints, ловушки**
- `04_Data_Model.md` — таблиці, типи, constraints
- `05_API_Contract.md` — ендпоінти, request/response, коди помилок
- `06_Business_Logic.md` — алгоритми сервісів крок за кроком (головний файл логіки)
- `12_Architecture.md` — структура проекту, слої, DI, exception mapping

## Правила — не порушувати

- `decimal` для всіх грошей і кількостей. Ніколи float/double
- `Guid` для всіх PK, генерується в C# до збереження
- Async/await скрізь, `CancellationToken ct = default` в кожному методі
- `Bakery.Core` — нульові зовнішні залежності (ні EF Core, ні SignalR)
- Бізнес-логіка тільки в сервісах. Контролери — тонкі
- Транзакції через `IUnitOfWork` в сервісах
- Виключення кидаються з сервісів → `ExceptionHandlingMiddleware` → HTTP

## Поточний статус

<!-- Оновлюй після кожного завершеного кроку -->

- [ ] Phase 0 — Scaffolding + Docker
- [ ] Phase 1 — Entities + перша міграція
- [ ] Phase 2 — Shared infrastructure (exceptions, IUnitOfWork, middleware)
- [ ] Phase 3 — Catalog CRUD (products, ingredients, рецептури, cost, low-stock)
- [ ] Phase 4 — PlaceOrder (перевірка залишків + списання в транзакції)
- [ ] Phase 5 — Order management (статуси + відміна)
- [ ] Phase 6 — Inventory (supply + audit log)
- [ ] Phase 7 — Промокоди + інтеграція в PlaceOrder
- [ ] Phase 8 — SignalR real-time
- [ ] Phase 9 — Background job + Rate limiting + Serilog + Health
- [ ] Phase 10 — Тести фінал
- [ ] Phase 11 — Frontend (вайбкодинг)
- [ ] Phase 12 — Docker фінал + README + демо

## Як працювати

**На початку кожної сесії:**

1. Прочитай цей файл
2. Прочитай `13_Execution_Roadmap.md` — знайди першу незакінчену Phase
3. Відкрий секцію цієї Phase і читай покроково
4. Якщо Phase потребує деталей з логіки — читай `06_Business_Logic.md`
5. Якщо потребує деталей з API — читай `05_API_Contract.md`
   **Після завершення кожної Phase:**

- Постав `[x]` в статусі вище
- Запиши commit з назви Phase (вони прописані в роадмапі)

**Якщо щось не вирішується архітектурно — питання до користувача, не вигадуй самостійно.**
