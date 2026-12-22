using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
[Route("manage/[controller]")]
public abstract class CrudController<T>(AppDbContext db, string title) : Controller where T : Entity, new()
{
    protected AppDbContext Db => db;
    protected virtual IQueryable<T> Rows => db.Set<T>();
    protected abstract string Summary(T item);
    protected abstract string? ValidateItem(T item, bool creating);
    protected virtual string? PreventDelete(T item) => null;
    protected virtual void PrepareForm() { }

    [HttpGet("")]
    public IActionResult Index()
    {
        ViewBag.Title = title;
        var rows = Rows.AsNoTracking().OrderByDescending(x => x.Id).AsEnumerable()
            .Select(x => new AdminRow(x.Id, Summary(x))).ToList();
        return View("~/Views/Manage/List.cshtml", rows);
    }

    [HttpGet("create")]
    public IActionResult Create() => Form(new T());

    [HttpGet("{id:int:min(1)}")]
    public IActionResult Edit(int id) => db.Find<T>(id) is T item ? Form(item) : NotFound();

    private IActionResult Form(T item)
    {
        ViewBag.Title = title;
        ViewBag.Fields = "~/Views/Manage/_" + typeof(T).Name + ".cshtml";
        PrepareForm();
        return View("~/Views/Manage/Edit.cshtml", item);
    }

    [HttpPost("create")]
    public Task<IActionResult> CreateRecord() => Save(new T(), true);

    [HttpPost("{id:int:min(1)}")]
    public async Task<IActionResult> Update(int id) =>
        db.Find<T>(id) is T item ? await Save(item, false) : NotFound();

    private async Task<IActionResult> Save(T item, bool creating)
    {
        if (!await TryUpdateModelAsync(item, "")) return Form(item);
        if (ValidateItem(item, creating) is string error)
        {
            ModelState.AddModelError("", error);
            return Form(item);
        }
        if (creating) db.Add(item);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Запись не сохранена. Проверьте связи и уникальность данных.");
            return Form(item);
        }
        TempData["Message"] = "Изменения сохранены";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int:min(1)}/delete")]
    public IActionResult Delete(int id)
    {
        if (db.Find<T>(id) is not T item) return NotFound();
        if (PreventDelete(item) is string reason) TempData["Message"] = reason;
        else
        {
            db.Remove(item);
            try { db.SaveChanges(); TempData["Message"] = "Запись удалена"; }
            catch (DbUpdateException) { TempData["Message"] = "Сначала удалите связанные записи."; }
        }
        return RedirectToAction(nameof(Index));
    }
}
