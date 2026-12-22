# Практическая работа № 1. Перенос вёрстки на Razor и работа с ViewBag

В Index контроллер выбирает четыре статьи и передаёт их общее число. ViewBag.Title читает общий шаблон, а ViewBag.Featured получает шаблон карточек.

[Отчёт Word](PR-01.docx?raw=true) · [Все исходники](Source) · [Скачать работу](https://github.com/diubes/Leonida-Wiki/releases/download/v1.3.0/PR-01.zip)

## Основные файлы

- [Controllers/HomeController.cs](Source/Controllers/HomeController.cs)
- [Views/Home/Index.cshtml](Source/Views/Home/Index.cshtml)
- [Views/Shared/_Cards.cshtml](Source/Views/Shared/_Cards.cshtml)
- [Views/Shared/_Layout.cshtml](Source/Views/Shared/_Layout.cshtml)

## Запуск

В папке Source откройте WebApplication2.slnx в Visual Studio с поддержкой .NET 10 или выполните `dotnet run`. При первом восстановлении пакетов нужен интернет.

Для запуска без установки программ [скачайте полный комплект](https://github.com/diubes/Leonida-Wiki/releases/download/v1.3.0/Leonida-01-06.zip). Распакуйте его и откройте PR-01/Start-Leonida.cmd. Общая среда запуска находится в PR-06/Runtime.

[Все шесть работ](../README.md)
