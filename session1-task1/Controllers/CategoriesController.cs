using Microsoft.AspNetCore.Mvc;
using session1_task1.Data;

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
    }
}
