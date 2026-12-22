# Практическая работа № 5. Права доступа и панель администратора

Для доступа к /manage нужна роль Admin. В этой версии пять таблиц. Контроллеры разделов наследуют общую проверку доступа.

[Отчёт Word](PR-05.docx?raw=true) · [Все исходники](Source) · [Скачать работу](https://github.com/diubes/Leonida-Wiki/releases/download/v1.3.2/PR-05.zip)

## Основные файлы

- [Controllers/ManageController.cs](Source/Controllers/ManageController.cs)
- [Controllers/CrudController.cs](Source/Controllers/CrudController.cs)
- [Controllers/ProductsController.cs](Source/Controllers/ProductsController.cs)
- [Controllers/MembersController.cs](Source/Controllers/MembersController.cs)
- [Controllers/OrdersController.cs](Source/Controllers/OrdersController.cs)
- [Controllers/LinesController.cs](Source/Controllers/LinesController.cs)

## Запуск

В папке Source откройте WebApplication2.slnx в Visual Studio с поддержкой .NET 10 или выполните `dotnet run`. При первом восстановлении пакетов нужен интернет.

Для запуска без установки программ [скачайте полный комплект](https://github.com/diubes/Leonida-Wiki/releases/download/v1.3.2/Leonida-01-06.zip). Распакуйте его и откройте PR-05/Start-Leonida.cmd. Общая среда запуска находится в PR-06/Runtime.

[Все шесть работ](../README.md)

Для первого назначения укажите мастер-пароль при регистрации. Если аккаунт уже есть, в профиле выберите «Получить права администратора», введите пароль аккаунта и мастер-пароль владельца. После назначения владельца повторный доступ к форме закрывается.
