# Leonida Wiki для GTA VI

Учебный проект на ASP.NET Core MVC и Razor (.NET 10). В энциклопедии 12 статей, атлас, галерея и закладки. В магазине можно оформить учебный заказ, проверить статус и распечатать чек. Оплата и доставка не выполняются.

**[Скачать все шесть работ с отчётами](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/Leonida-01-06.zip)** · [Только итоговый сайт для Windows x64](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/PR-06.zip)

## Запуск

1. Распакуйте ZIP в доступную для записи папку. Для общего архива оставьте папки PR-01 — PR-06 рядом.
2. Откройте **PR-06 → Start-Leonida.cmd**. В Windows x64 интернет и установка .NET для показа не нужны. В браузере откроется сайт. Если этого не произошло, перейдите по адресу из консоли.
3. Для показа отдельного этапа откройте Start-Leonida.cmd в его папке. Остановить работающий сервер можно сочетанием Ctrl+C.

У каждой работы свой отчёт Word и отдельное решение в Source. Общая среда запуска хранится в PR-06/Runtime один раз. Если скачиваете один из этапов 1–5, положите рядом распакованную PR-06 или используйте .NET 10 SDK.

## Практические работы

[Открыть код всех этапов и скачать отчёты Word по отдельности](https://github.com/diubes/Leonida-Wiki/tree/practices)

| Скачать | Задание | Что проверить | Исходники | Отчёт |
|---|---|---|---|---|
| [ПР 1](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/PR-01.zip) | [Razor и ViewBag](docs/01-razor.md) | Общий шаблон и количество статей на главной | [Код](https://github.com/diubes/Leonida-Wiki/tree/practices/PR-01) | [Word](https://github.com/diubes/Leonida-Wiki/raw/refs/heads/practices/PR-01/PR-01.docx) |
| [ПР 2](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/PR-02.zip) | [SQLite и CRUD](docs/02-data.md) | Изменение статьи, связи и выгрузка моделей в SQL/Scaffold | [Код](https://github.com/diubes/Leonida-Wiki/tree/practices/PR-02) | [Word](https://github.com/diubes/Leonida-Wiki/raw/refs/heads/practices/PR-02/PR-02.docx) |
| [ПР 3](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/PR-03.zip) | [Регистрация и вход](docs/03-account.md) | Cookie сеанса и вход на 14 дней | [Код](https://github.com/diubes/Leonida-Wiki/tree/practices/PR-03) | [Word](https://github.com/diubes/Leonida-Wiki/raw/refs/heads/practices/PR-03/PR-03.docx) |
| [ПР 4](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/PR-04.zip) | [Магазин и корзина](docs/04-store.md) | Фильтр, сортировка, оформление заказа | [Код](https://github.com/diubes/Leonida-Wiki/tree/practices/PR-04) | [Word](https://github.com/diubes/Leonida-Wiki/raw/refs/heads/practices/PR-04/PR-04.docx) |
| [ПР 5](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/PR-05.zip) | [Защита панели](docs/05-admin.md) | Ограничение доступа и CRUD пяти таблиц | [Код](https://github.com/diubes/Leonida-Wiki/tree/practices/PR-05) | [Word](https://github.com/diubes/Leonida-Wiki/raw/refs/heads/practices/PR-05/PR-05.docx) |
| [ПР 6](https://github.com/diubes/Leonida-Wiki/releases/download/v1.2.0/PR-06.zip) | [Маршрутизация](docs/06-routes.md) | Все задания, адреса статей и товаров, обработка 404 | [Код](https://github.com/diubes/Leonida-Wiki/tree/practices/PR-06) | [Word](https://github.com/diubes/Leonida-Wiki/raw/refs/heads/practices/PR-06/PR-06.docx) |

Папки в релизе содержат последовательные версии. В ветке main и в инструкциях по ссылкам разобран итоговый сайт. В нём появилась шестая таблица ProductCategories. Если убрать привязку товара к разделу, сам товар остаётся в каталоге.

![Главная страница](docs/home.png)

## Запуск из кода

В корне репозитория откройте WebApplication2.slnx в Visual Studio с поддержкой .NET 10 или выполните команду в терминале. Для первого восстановления пакетов нужен доступ к NuGet.

```sh
dotnet run --project WebApplication2.csproj
```

Перейдите по адресу из терминала. По умолчанию это [127.0.0.1:5186](http://127.0.0.1:5186). При запуске через Start-Leonida.cmd приложение подбирает свободный порт, если стандартный занят.

## Вход и демонстрация

Обычная регистрация создаёт покупателя. Владелец открывает панель из профиля. У гостя /manage запрашивает вход, у покупателя возвращает 403. В открытом архиве нет учётных записей и личной базы.

В работах 5 и 6 файл Show-Admin.cmd позволяет владельцу провести показ на другом компьютере по коду приглашения. Программа создаёт отдельную базу SQLite в оперативной памяти и выводит временные данные входа в консоли. После остановки сервера они исчезают. Этот режим не меняет обычную базу и не предоставляет прав в ней.

Проект предназначен для локального запуска. В ранних работах защита ещё не реализована.

## Что посмотреть

В поиске по вики введите «сити вайс». Сайт находит слова в любом порядке, ставит совпадения по заголовку выше и подбирает отрывок из текста. При возврате из статьи сохраняются поиск и выбранный раздел. В атласе отмечайте изученные локации и следите за прогрессом.

В магазине выберите аксессуары, отсортируйте их по цене и добавьте два набора значков. Оформите заказ, откройте его в профиле и проверьте печатную версию. Если у заказов разные статусы, в профиле появится фильтр.

![Каталог сувениров](docs/catalog.png)

## Данные

Entity Framework Core создаёт структуру SQLite при первом запуске. Исходники и готовая версия PR-06 используют PR-06/App_Data. Каждая предыдущая работа хранит данные отдельно. [Схема и выгрузка классов](SQL/README.md) не содержат записей пользователей.

| Таблица | Данные |
|---|---|
| Articles | Заголовок, раздел, иллюстрация и текст |
| Members | Имя, почта, хеш пароля, права и версия авторизации |
| Products | Сувенир, описание, фото и цена |
| ProductCategories | Связь товара с одним из разделов магазина |
| Orders | Владелец, получатель, дата и статус |
| Lines | Ссылки на заказ и товар, количество и цена на момент заказа |

У аккаунта может быть несколько заказов, у заказа — несколько позиций. При удалении заказа удаляются его позиции. Ссылочные ограничения защищают товары и пользователей с историей заказов. Список допустимых названий разделов и статусы заданы в моделях. Удаление привязки оставляет товар в общем каталоге. Закладки хранятся в localStorage конкретного браузера, корзина — в серверной сессии, заказы — в SQLite.

## Материалы

Справочные тексты написаны по мотивам [официального сайта GTA VI](https://www.rockstargames.com/VI/) и [Only in Leonida](https://www.rockstargames.com/VI/only-in-leonida/ambrosia). Для статей взяты игровые кадры, для витрины — изображения из Rockstar Store. [Список источников](docs/images.md). Схема атласа условная. Товарные знаки принадлежат правообладателям. Проект не связан с Rockstar Games.

Шрифты [Manrope](wwwroot/fonts/manrope-LICENSE.txt) и [Oswald](wwwroot/fonts/oswald-LICENSE.txt) распространяются по SIL Open Font License.
