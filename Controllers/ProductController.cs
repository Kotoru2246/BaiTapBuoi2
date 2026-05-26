using Microsoft.AspNetCore.Mvc;

namespace bai2_Routing_ThamSo.Controllers
{
    /// <summary>
    /// ProductController - Xử lý các yêu cầu liên quan đến sản phẩm
    /// Demonstration của Routing và Parameter Binding trong ASP.NET Core MVC
    /// </summary>
    public class ProductController : Controller
    {
        /// <summary>
        /// Action 1: Detail
        /// Route Pattern: /Product/Detail/{id}
        /// Nhận tham số từ URL segment (Route Parameter)
        /// 
        /// Ví dụ:
        /// - /Product/Detail/5  -> Product ID = 5
        /// - /Product/Detail/10 -> Product ID = 10
        /// </summary>
        /// <param name="id">ID của sản phẩm, được truyền từ URL route</param>
        /// <returns>View hiển thị Product ID</returns>
        public IActionResult Detail(int id)
        {
            // ViewData được dùng để truyền dữ liệu từ Controller tới View
            if (id == null || id <= 0)
            { 
                return BadRequest("Invalid product ID");
            }
            // Hoặc có thể dùng ViewBag (dynamic approach)
            ViewBag.Id = id;

            return View();
        }

        /// <summary>
        /// Action 2: Category
        /// Route Pattern: /Product/Category?name=Laptop
        /// Nhận tham số từ Query String (bằng cách khai báo parameter cùng tên)
        /// 
        /// Ví dụ:
        /// - /Product/Category?name=Laptop -> Category = Laptop
        /// - /Product/Category?name=Phone  -> Category = Phone
        /// 
        /// ASP.NET Core tự động bind query string parameter vào method parameter
        /// </summary>
        /// <param name="name">Tên danh mục, được truyền từ query string (?name=...)</param>
        /// <returns>View hiển thị Category Name</returns>
        public IActionResult Category(string name)
        {
            // Truyền dữ liệu sang View qua ViewData
            ViewData["CategoryName"] = name;

            // Hoặc dùng ViewBag
            ViewBag.CategoryName = name;

            return View();
        }
    }
}
