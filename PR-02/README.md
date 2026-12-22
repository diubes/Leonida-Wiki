# Практическая работа № 2. База данных, выгрузка моделей и CRUD

На этом этапе статьи хранятся в SQLite. При добавлении статьи появляется новый номер, при редактировании номер сохраняется. Классы в SQL/Scaffold выгружены из схемы без записей.

[Отчёт Word](PR-02.docx?raw=true) · [Все исходники](Source) · [Скачать работу](https://github.com/diubes/Leonida-Wiki/releases/download/v1.3.2/PR-02.zip)

## Основные файлы

- [Program.cs](Source/Program.cs)
- [Data/AppDbContext.cs](Source/Data/AppDbContext.cs)
- [SQL/schema.sql](Source/SQL/schema.sql)
- [SQL/Scaffold/LeonidaSchemaContext.cs](Source/SQL/Scaffold/LeonidaSchemaContext.cs)
- [Controllers/CrudController.cs](Source/Controllers/CrudController.cs)
- [Controllers/ArticlesController.cs](Source/Controllers/ArticlesController.cs)

## Запуск

В папке Source откройте WebApplication2.slnx в Visual Studio с поддержкой .NET 10 или выполните `dotnet run`. При первом восстановлении пакетов нужен интернет.

Для запуска без установки программ [скачайте полный комплект](https://github.com/diubes/Leonida-Wiki/releases/download/v1.3.2/Leonida-01-06.zip). Распакуйте его и откройте PR-02/Start-Leonida.cmd. Общая среда запуска находится в PR-06/Runtime.

[Все шесть работ](../README.md)
