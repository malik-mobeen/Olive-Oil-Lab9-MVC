using Microsoft.AspNetCore.Mvc;
using Store.Data;
using Store.Models;
namespace Store.Controllers;
public class ProductsController(ApplicationDbContext db) : Controller {
    public IActionResult Index() => View(db.Products.OrderBy(p => p.Id).ToList());
    public IActionResult Create() => View(new OliveOil());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Category,VolumeMl,Price,Stock")] OliveOil product) {
        if (!ModelState.IsValid) return View(product);
        db.Products.Add(product); db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Edit(int id) {
        var product = db.Products.Find(id);
        return product == null ? NotFound() : View(product);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Name,Category,VolumeMl,Price,Stock")] OliveOil input) {
        var product = db.Products.Find(id);
        if (product == null) return NotFound();
        input.Id = id;
        if (!ModelState.IsValid) return View(input);
        product.Name=input.Name; product.Category=input.Category; product.VolumeMl=input.VolumeMl;
        product.Price=input.Price; product.Stock=input.Stock; db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Delete(int id) {
        var product = db.Products.Find(id);
        return product == null ? NotFound() : View(product);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id) {
        var product = db.Products.Find(id);
        if (product == null) return NotFound();
        db.Products.Remove(product); db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
