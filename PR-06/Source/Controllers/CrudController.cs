using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers;

[Route("manage/[controller]")]
public abstract class CrudController<T>(AppDbContext db, string title) : AdminControllerBase where T : Entity, new()
{
    protected AppDbContext Db => db;
    protected virtual IQueryable<T> Rows => db.Set<T>();
    protected abstract AdminRow Summary(T item);
    protected abstract string? ValidateItem(T item, bool creating);
    protected virtual string? PreventDelete(T item) => null;
    protected virtual void PrepareForm(T item) { }
    private T? FindItem(int id) => Rows.SingleOrDefault(x => x.Id == id);

    [HttpGet("")]
    public IActionResult Index(string? q)
    {
        ViewBag.Title = title;
        ViewBag.Section = AdminSection.All.Single(s => s.Title == title);
        ViewBag.Query = q?.Trim();
        var rows = Rows.AsNoTracking().OrderByDescending(x => x.Id).AsEnumerable().Select(Summary);
        if (!string.IsNullOrWhiteSpace(q))
            rows = rows.Where(x => $"#{x.Id} {x.Name} {x.Detail} {x.Value}"
                .Contains(q.Trim(), StringComparison.OrdinalIgnoreCase));
        return View("~/Views/Manage/List.cshtml", rows.ToList());
    }

    [HttpGet("create")]
    public IActionResult Create() => Form(new T());

    [HttpGet("{id:int:min(1)}")]
    public IActionResult Edit(int id) => FindItem(id) is T item ? Form(item) : NotFound();

    private IActionResult Form(T item)
    {
        ViewBag.Title = title;
        ViewBag.Fields = "~/Views/Manage/_" + typeof(T).Name + ".cshtml";
        PrepareForm(item);
        return View("~/Views/Manage/Edit.cshtml", item);
    }

    [HttpPost("create")]
    public Task<IActionResult> CreateRecord() => Save(new T(), true);

    [HttpPost("{id:int:min(1)}")]
    public async Task<IActionResult> Update(int id) =>
        FindItem(id) is T item ? await Save(item, false) : NotFound();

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

    [HttpGet("{id:int:min(1)}/delete")]
    public IActionResult ConfirmDelete(int id)
    {
        if (FindItem(id) is not T item) return NotFound();
        ViewBag.Title = title;
        ViewBag.Reason = PreventDelete(item);
        return View("~/Views/Manage/Delete.cshtml", Summary(item));
    }

    [HttpPost("{id:int:min(1)}/delete")]
    public IActionResult Delete(int id)
    {
        if (FindItem(id) is not T item) return NotFound();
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
