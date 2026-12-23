# Работа №3 — SOLID и DI

Windows, Visual Studio 2022, SDK .NET 8, компонент «Разработка классических приложений .NET».
Откройте ZenlessZoneZero.sln. Назначьте запускаемым проектом WinFormsView или ConsoleView.

## Две сущности
Agent и Faction реализуют IDomainObject. Для обеих используются IRepository<T>, EntityRepository<T> и DapperRepository<T>. DAL, Model и представления перенесены из работы 2 без изменений, кроме точки запуска.

## Ninject и SOLID
SimpleConfigModule в BusinessLogic регистрирует IRepository<Agent> и IRepository<Faction>. Оба репозитория зарегистрированы в Singleton scope. Logic, AgentStatisticsService и FactionLogic получают нужные зависимости через конструкторы. WinForms/консоль получают ILogic и IFactionLogic через kernel.Get.

- SRP: Logic — операции с агентами, FactionLogic — операции с фракциями, AgentStatisticsService — фильтрация/группировка.
- OCP: можно добавить реализацию IRepository<T> без изменения бизнес-логики.
- LSP: обе реализации репозитория выполняют одинаковые CRUD-операции.
- ISP: IRepository<T>, ILogic и IFactionLogic разделяют назначение интерфейсов.
- DIP: бизнес-логика зависит от интерфейсов, а не от реализаций репозитория.

Для переключения EF/Dapper измените _isEntityFramework в BusinessLogic/SimpleConfigModule.cs и пересоберите.

## Интерфейс и база
Новая кнопка «Фракции» открывает самостоятельный справочник с CRUD, в консоли — пункт 8. Существующее строковое поле Agent.Faction не менялось на внешний ключ: справочник является отдельной сущностью. Сохранены оформление и все изображения.
%LOCALAPPDATA%/ZZZAgentArchive/agents_factions.db — общая база работ 2 и 3. Старый agents.db сохранён отдельно; изменения старых записей не переносятся автоматически.

Проверены SQL-запросы CRUD на обеих таблицах, ссылки проектов, обработчики и сохранность изображений. Полноценная сборка и запуск Windows не проверены (в среде подготовки отсутствует SDK .NET).
