using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using tp2.Models;
using tp2.Models.Repositories;


namespace tp2.Controllers
{
    [Authorize]
    [Authorize(Roles = "Admin,Manager")]
    public class CategoryController : Controller
    {
        private readonly ICategorieRepository _categoryRepository;

        public CategoryController(ICategorieRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // GET: Category
        [AllowAnonymous]

        public IActionResult Index()
        {
            var categories = _categoryRepository.GetAll();
            return View(categories);
        }

        // GET: Category/Details/5
        public IActionResult Details(int id)
        {

            // Récupérer toutes les catégories
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;

            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // GET: Category/Create
        public IActionResult Create()
        {
            // Récupérer toutes les catégories
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;

            return View();
        }

        // POST: Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine(error.ErrorMessage); // Affiche les erreurs dans la console
                }
                return View(category);
            }

            _categoryRepository.Add(category);
            return RedirectToAction(nameof(Index));
        }


        // GET: Category/Edit/5
        public IActionResult Edit(int id)
        {
            // Récupérer toutes les catégories
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;


            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category category)
        {
            if (id != category.CategoryId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _categoryRepository.Update(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Category/Delete/5
        public IActionResult Delete(int id)
        {

            // Récupérer toutes les catégories
            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;

            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Category/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _categoryRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
