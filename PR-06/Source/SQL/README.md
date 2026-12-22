# Выгрузка моделей из готовой SQLite

[Схема](schema.sql) содержит определения шести таблиц и индексов без записей. В каталоге [Scaffold](Scaffold) лежит результат работы EF Core 10.0.16 с пустой копией этой схемы. Сгенерированные файлы исключены из компиляции веб-проекта, чтобы их было удобно сравнивать с рабочими классами из [Models](../Models).

## Как повторить

В отдельной пустой папке рядом с копией schema.sql выполните команды. Для них нужны .NET 10 SDK и консольная программа sqlite3.

```powershell
dotnet new classlib -n SchemaDemo -o .
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.16
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.16
dotnet new tool-manifest
dotnet tool install dotnet-ef --version 10.0.16
sqlite3 schema.db ".read schema.sql"
dotnet ef dbcontext scaffold "Data Source=schema.db;Mode=ReadOnly" Microsoft.EntityFrameworkCore.Sqlite --output-dir Scaffold --context LeonidaSchemaContext --no-onconfiguring
dotnet build
```

## Что сравнить

- В [LeonidaSchemaContext](Scaffold/LeonidaSchemaContext.cs) найдите шесть DbSet. В таблице Lines внешние ключи OrderId и ProductId указывают на заказ и товар. ProductCategories.ProductId уникален.
- Таблице Lines соответствует сгенерированный класс Line и рабочий класс OrderLine. Свойства Subtotal и Total приложение вычисляет, отдельных колонок в SQLite для них нет.
- SQLite хранит признак владельца как целое число. В рабочей модели это bool с закрытым сеттером. В schema.sql видно условие частичного индекса `WHERE IsAdmin = 1`. При обратной генерации условие не перенеслось в описание индекса. Рабочий [AppDbContext](../Data/AppDbContext.cs) создаёт его отдельной SQL-командой. Поэтому можно иметь много покупателей и только одного владельца.

Веб-приложение создаёт новую БД из рабочих моделей через EnsureCreated. Обратная выгрузка служит для проверки и демонстрации структуры. Для старой базы предусмотрен перенос значений Products.Category в ProductCategories с сохранением ID товаров.
