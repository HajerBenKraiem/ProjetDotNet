using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.IO;
using System.Linq;
using tp2.Models;
using tp2.Models.Repositories;
using tp2.ViewModels;

namespace tp2.Controllers
{
    [Authorize]
    [Authorize(Roles = "Admin,Manager")]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategorieRepository _categoryRepository;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ProductController(IProductRepository productRepository, ICategorieRepository categoryRepository,
            IWebHostEnvironment hostingEnvironment)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _hostingEnvironment = hostingEnvironment;
        }

        // GET: Product
        [AllowAnonymous]
        public IActionResult Index(int? categoryId, int page = 1)
        {
            int pageSize = 4; // Nombre de produits par page

            var categories = _categoryRepository.GetAll();
            ViewData["Categories"] = categories;

            var productsQuery = _productRepository.GetAllProducts(); // IQueryable<Product>

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            var totalProducts = productsQuery.Count();
            var products = productsQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.CategoryId = categoryId;

            return View(products);
        }

        // GET: Product/Details/5
        [AllowAnonymous]
        public IActionResult Details(int id)
        {
            ViewData["Categories"] = _categoryRepository.GetAll();
            var product = _productRepository.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: Product/Create
        public IActionResult Create()
        {
            ViewData["Categories"] = _categoryRepository.GetAll();
            ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName");
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                string uniqueFileName = null;

                if (model.ImagePath != null)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var ext = Path.GetExtension(model.ImagePath.FileName).ToLower();
                    if (!allowedExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("ImagePath", "Le fichier doit être une image (.jpg, .jpeg, .png, .gif)");
                        ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", model.CategoryId);
                        return View(model);
                    }

                    string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.ImagePath.CopyTo(fileStream);
                    }
                }

                Product newProduct = new Product
                {
                    Name = model.Name,
                    Price = model.Price,
                    QteStock = model.QteStock,
                    CategoryId = model.CategoryId,
                    Image = uniqueFileName
                };

                _productRepository.Add(newProduct);
                return RedirectToAction("Details", new { id = newProduct.ProductId });
            }

            ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", model.CategoryId);
            return View(model);
        }

        // GET: Product/Edit/5
        public IActionResult Edit(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null) return NotFound();

            ViewData["Categories"] = _categoryRepository.GetAll();

            var model = new EditViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                QteStock = product.QteStock,
                CategoryId = product.CategoryId,
                ExistingImagePath = product.Image
            };

            ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", product.CategoryId);
            return View(model);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = _productRepository.GetById(model.ProductId);
                if (product == null) return NotFound();

                string uniqueFileName = product.Image;

                if (model.ImagePath != null)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var ext = Path.GetExtension(model.ImagePath.FileName).ToLower();
                    if (!allowedExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("ImagePath", "Le fichier doit être une image (.jpg, .jpeg, .png, .gif)");
                        ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", model.CategoryId);
                        return View(model);
                    }

                    string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.ImagePath.CopyTo(fileStream);
                    }

                    if (!string.IsNullOrEmpty(product.Image))
                    {
                        string oldFilePath = Path.Combine(uploadsFolder, product.Image);
                        if (System.IO.File.Exists(oldFilePath))
                            System.IO.File.Delete(oldFilePath);
                    }
                }

                product.Name = model.Name;
                product.Price = model.Price;
                product.QteStock = model.QteStock;
                product.CategoryId = model.CategoryId;
                product.Image = uniqueFileName;

                _productRepository.Update(product);
                return RedirectToAction(nameof(Details), new { id = product.ProductId });
            }

            ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName", model.CategoryId);
            return View(model);
        }

        // GET: Product/Delete/5
        public IActionResult Delete(int id)
        {
            ViewData["Categories"] = _categoryRepository.GetAll();

            var product = _productRepository.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _productRepository.GetById(id);
            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.Image))
                {
                    string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "images");
                    string filePath = Path.Combine(uploadsFolder, product.Image);
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }

                _productRepository.Delete(id);
            }

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public IActionResult Search(string val)
        {
            ViewData["Categories"] = _categoryRepository.GetAll();

            if (string.IsNullOrEmpty(val))
            {
                var allProducts = _productRepository.GetAll();
                ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName");
                return View("Index", allProducts);
            }

            var result = _productRepository.GetAll()
                .Where(p => p.Name.Contains(val) || p.Category.CategoryName.Contains(val))
                .ToList();

            ViewBag.Categories = new SelectList(_categoryRepository.GetAll(), "CategoryId", "CategoryName");
            return View("Index", result);
        }
    }
}
