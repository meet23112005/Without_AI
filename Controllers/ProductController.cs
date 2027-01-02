using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using MyFirstWithoutInternetMVCApp.Models.Data;
using MyFirstWithoutInternetMVCApp.Models.Entity;
using System.Security.Claims;

namespace MyFirstWithoutInternetMVCApp.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly AppDbContext context;
        private readonly IWebHostEnvironment env;

        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;
        }
        [HttpGet]
        public async Task<IActionResult> DisplayProducts()
        {
            return View(await context.Products.Include(p => p.Category).Where(p => p.isAvilable == true).ToListAsync());
        }

        public IActionResult DisplayProduct(Guid Id)
        {
            try
            {
                var product = context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == Id && p.isAvilable == true);
                if (product == null)
                {
                    return NotFound();
                }
                return View(product);
            }catch(Exception ex)
            {
                throw new Exception("An error occurred while retrieving the product: " + ex.Message);
            }
        }

        public IActionResult AddProduct()
        {
            ViewBag.Categories = new SelectList(context.Categories.ToList(),"ID","Name");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(Product product, IFormFile selectedFile)
        {
            if (ModelState.IsValid || (ModelState.ErrorCount == 1 && ModelState["selectedFile"].ValidationState == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid))
            {
                if (selectedFile != null && selectedFile.Length > 0)
                {
                    string folderPath = env.WebRootPath + "\\images";
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string filePath = Path.Combine(folderPath, selectedFile.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await selectedFile.CopyToAsync(stream);
                    }
                    product.Image = selectedFile.FileName;
                }
                product.isAvilable = true;
                await context.Products.AddAsync(product);
                await context.SaveChangesAsync();
                return RedirectToAction("DisplayProducts");
            }
            else
            {
                ViewBag.Categories = new SelectList(context.Categories.ToList(), "ID", "Name");
                return View(product);
            }
            
        }

        public async Task<IActionResult> EditProduct(Guid Id)
        {
            var product = await context.Products.FirstOrDefaultAsync(x => x.Id == Id);
            if(product == null)
            {
                return NotFound("There is no product with this Id");
            }
            TempData["image"] = product.Image;
            ViewBag.Category = new SelectList(context.Categories.ToList(), "ID" , "Name");
            return View("EditProduct", product);
        }

        public async Task<IActionResult> UpdateProduct(Product product, IFormFile selectedFile)
        {
            product.isAvilable = true;
            if (ModelState.IsValid || (ModelState.ErrorCount == 1 && ModelState["selectedFile"].ValidationState == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid))
            {
                if(selectedFile != null)
                {
                    string folderPath = Path.Combine(env.WebRootPath, "\\images");
                    if(!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    var filePath = Path.Combine(folderPath, product.Image);
                    using(FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await selectedFile.CopyToAsync(fs);
                    }
                }else if (TempData["image"] != null)
                {
                    product.Image = TempData["image"].ToString();
                }

                context.Products.Update(product);
                await context.SaveChangesAsync();
                return RedirectToAction("DisplayProducts");
            }
            else
            {
                ViewBag.Category = new SelectList(context.Categories.ToList(), "ID", "Name");
                return View("EditProduct",product);
            }
            
        }

    }
}
