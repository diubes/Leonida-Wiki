# Практическая работа № 6. Маршрутизация и итоговый сайт

Адрес /shop/6 задан через MapControllerRoute. Адрес /guide/places/keys задан атрибутом в HomeController. В этой версии у привязок товаров к разделам появилась собственная таблица.

[Отчёт Word](PR-06.docx?raw=true) · [Все исходники](Source) · [Скачать работу](https://github.com/diubes/Leonida-Wiki/releases/download/v1.3.1/PR-06.zip)

## Основные файлы

- [Program.cs](Source/Program.cs)
- [Controllers/HomeController.cs](Source/Controllers/HomeController.cs)
- [Controllers/AtlasController.cs](Source/Controllers/AtlasController.cs)
- [Controllers/StoreController.cs](Source/Controllers/StoreController.cs)
- [Controllers/AdminControllerBase.cs](Source/Controllers/AdminControllerBase.cs)
- [Controllers/ProductCategoriesController.cs](Source/Controllers/ProductCategoriesController.cs)
- [Views/Store/Receipt.cshtml](Source/Views/Store/Receipt.cshtml)

## Запуск

В папке Source откройте WebApplication2.slnx в Visual Studio с поддержкой .NET 10 или выполните `dotnet run`. При первом восстановлении пакетов нужен интернет.

Для запуска без установки программ [скачайте полный комплект](https://github.com/diubes/Leonida-Wiki/releases/download/v1.3.1/Leonida-01-06.zip). Распакуйте его и откройте PR-06/Start-Leonida.cmd. Общая среда запуска находится в PR-06/Runtime.

[Все шесть работ](../README.md)

Для первого назначения укажите мастер-пароль при регистрации. Если аккаунт уже есть, в профиле выберите «Получить права администратора», введите пароль аккаунта и мастер-пароль владельца. После назначения владельца повторный доступ к форме закрывается.
