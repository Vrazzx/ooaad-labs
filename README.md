# Объектно-ориентированный анализ и проектирование

Игровой сервер на C# для лабораторных работ №2–5. Код находится в `GameServer`, тесты в `GameServer.Tests`.

Для сборки и запуска тестов нужен .NET 10 SDK.

```sh
dotnet test GameServer.sln --configuration Release
```

[Требования курса](https://wiki.pmifi.ru/ru/disciplines/ooaad)

## Игровая сессия

Зарегистрируйте сервисы через `services.AddGameServer()` и создайте сессию через `GameSessionFactory.CreateAsync()`.
Каждая сессия обрабатывает команды в собственной ограниченной очереди и области DI. Команды `StartAsync` и
`StopAsync` принимают имя операции `Move` или `Rotate`. Обычный корабль добавляется через `AddShipAsync`.
Для вооружённого корабля укажите отдельный `TorpedoLoadout` в `AddArmedShipAsync`. `FireAsync` проверяет владельца
и расходует одну торпеду. `TickAsync` выполняет шаг активных операций и снарядов и возвращает снимок игры.
