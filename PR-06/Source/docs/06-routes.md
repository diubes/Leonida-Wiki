# Практическая 6. Маршрутизация

Итоговый проект содержит все шесть работ. В [Program.cs](../Program.cs) проследите порядок UseRouting, UseSession, UseAuthentication и UseAuthorization. MapControllers подключает маршруты, заданные атрибутами. MapControllerRoute задаёт шаблоны с явным выбором контроллера и метода.

| Запрос | Что показать |
|---|---|
| GET / и /Home/Index | Главная и перенаправление со старого адреса |
| GET /wiki/2 | Номер статьи попадает в параметр id метода Read |
| GET /wiki?q=Lucia | Поиск через строку запроса |
| GET /guide/places и /guide/places/keys | Именованный маршрут Guide. Первый сегмент выбирает раздел, второй необязательный выбирает статью |
| GET /atlas и /atlas/keys | Именованный маршрут Atlas с необязательным параметром place |
| GET /shop?sort=asc | Сортировка каталога |
| GET /shop/6 | Именованный маршрут Product из Program.cs вызывает StoreController.Details |
| GET /checkout и POST /checkout | Один адрес для показа формы и создания заказа. Требуется вход |
| GET /orders/1 | Страница заказа для владельца этого заказа |
| GET /manage/products/1 | Форма редактирования товара с проверкой роли |

В [HomeController](../Controllers/HomeController.cs) шаблон `/wiki/{id:int:min(1)}` принимает целые числа от единицы. Введите /wiki/abc. Из-за ограничения метод Read не вызывается. Теперь введите /wiki/99999. Если такой записи нет, маршрут подходит, а Read возвращает NotFound. В обоих случаях итоговый код 404, причины разные.

В [карточках каталога](../Views/Store/_ProductGrid.cshtml) атрибуты asp-route="Product" и asp-route-id формируют адрес товара. На [главной](../Views/Home/Index.cshtml) asp-route="Guide" и asp-route-section строят путь к разделу. В адресе /guide/places/keys параметр topic равен keys. Знак вопроса в шаблоне `{topic:alpha?}` разрешает пропустить этот сегмент.
