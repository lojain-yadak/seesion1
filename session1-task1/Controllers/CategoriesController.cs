using Microsoft.AspNetCore.Mvc;
using session1_task1.Data;
using session1_task1.Models;

namespace session1_task1.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index",categories);
        }
        public ViewResult Details(int Id)
        {
            var category = context.Categories.Find(Id);
            return View("Details",category);
        }
        public ViewResult Create()
        {
            return View("Create",new Category());
        }
        public IActionResult Store(Category request)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create", request);

        }

        public RedirectToActionResult Delete(int id) { 
            var category = context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public ViewResult Edit(int id)
        {
            var category = context.Categories.Find(id);
            if (category == null)
            {
                return View("Error");
            }
            return View("Edit", category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category request)
        {
            if (id != request.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                context.Entry(request).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Edit", request);
        }
    }
}
