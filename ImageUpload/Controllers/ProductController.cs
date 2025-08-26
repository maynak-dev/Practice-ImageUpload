using ImageUpload.Models;
using Microsoft.AspNetCore.Mvc;

namespace ImageUpload.Controllers
{
    public class ProductController : Controller
    {
        private readonly ImageDbContext context;
        private readonly IWebHostEnvironment env;
        public ProductController(ImageDbContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;
        }
        public IActionResult Index()
        {
            return View(context.Products.ToList());
        }
        public IActionResult AddProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddProduct(ProductViewModel prod)
        {
            string fileName = "";
            if (prod.Photo != null)
            {
                var ext = Path.GetExtension(prod.Photo.FileName);
                var size = prod.Photo.Length;
                if (ext.Equals(".jpg") || ext.Equals(".png") || ext.Equals(".jpeg"))
                {
                    if (size <= 1048576)
                    {
                        string folder = Path.Combine(env.WebRootPath, "images");
                        fileName = Guid.NewGuid().ToString() + "_" + prod.Photo.FileName;
                        string filePath = Path.Combine(folder, fileName);
                        prod.Photo.CopyTo(new FileStream(filePath, FileMode.Create));
                        Product p = new Product()
                        {
                            Name = prod.Name,
                            Price = prod.Price,
                            ImagePath = fileName
                        };
                        context.Products.Add(p);
                        context.SaveChanges();
                        TempData["Success"] = "Product Added Successfully";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["Size_Error"] = "File size must be less than 1MB";
                    }
                }
                else
                {
                    TempData["Ext_Error"] = "Only .jpg, .png and .jpeg files are allowed";
                }
            }
            return View();
        }
    }
}
