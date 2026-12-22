# Практическая 2. База и CRUD

Файл App_Data/leonida.db создаётся при первом запуске. Модели лежат в Models, подключение SQLite в Program.cs, связи и заполнение в Data/AppDbContext.cs. Здесь используется EF Core Code First с EnsureCreated. При изменении схемы существующей БД нужна отдельная миграция.

Откройте /manage/articles, добавьте тестовую статью, найдите её в /wiki, исправьте заголовок и удалите тестовую запись. В Controllers/ArticlesController.cs находятся правила для статей, общие CreateRecord, Index, Update и Delete — в Controllers/CrudController.cs. После перезапуска изменения сохраняются.


В SQL/schema.sql находится схема без данных. В SQL/Scaffold находятся классы, выгруженные из неё через dotnet ef dbcontext scaffold.