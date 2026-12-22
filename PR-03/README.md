# Практическая работа № 3. Регистрация, вход и cookie

Покупатель создаёт учётную запись. Сервер проверяет пароль, выдаёт cookie и сверяет данные пользователя при следующих запросах.

[Отчёт Word](PR-03.docx?raw=true) · [Все исходники](Source) · [Скачать работу](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/PR-03.zip)

## Основные файлы

- [Controllers/AccountController.cs](Source/Controllers/AccountController.cs)
- [Views/Account/Form.cshtml](Source/Views/Account/Form.cshtml)
- [Security/AccountEvents.cs](Source/Security/AccountEvents.cs)
- [Program.cs](Source/Program.cs)

## Запуск

В папке Source откройте WebApplication2.slnx в Visual Studio с поддержкой .NET 10 или выполните `dotnet run`. При первом восстановлении пакетов нужен интернет.

Для запуска без установки программ [скачайте полный комплект](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/Leonida-01-06.zip). Распакуйте его и откройте PR-03/Start-Leonida.cmd. Общая среда запуска находится в PR-06/Runtime.

[Все шесть работ](../README.md)
