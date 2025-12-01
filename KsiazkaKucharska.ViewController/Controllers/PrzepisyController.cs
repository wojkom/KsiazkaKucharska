using Microsoft.AspNetCore.Mvc;
using KsiazkaKucharska.Model;
using KsiazkaKucharska.ViewController.Data;

namespace KsiazkaKucharska.ViewController.Controllers;

public class PrzepisyController : Controller
{
    private readonly AppDbContext _db;

    public PrzepisyController(AppDbContext db) => _db = db;

    public IActionResult Dodaj() => View();

    [HttpPost]
    public IActionResult Dodaj(Przepis przepis)
    {
        if (ModelState.IsValid)
        {
            _db.Przepisy.Add(przepis);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(przepis);
    }

    public IActionResult Index() => View(_db.Przepisy.ToList());
}