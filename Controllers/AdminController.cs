using GroundFootball.Models;
using GroundFootball.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace GroundFootball.Controllers
{
    [Route("Admin")]
    public class AdminController : Controller
    {
        [HttpGet("Dashboard")]
        public IActionResult Dashboard()
        {
            // Trả về giao diện Dashboard
            return View("Dashboard");
        }

        [HttpGet("Bookings")]
        public IActionResult Bookings()
        {
            // Trả về giao diện quản lý đặt sân
            return View("AdminBookings");
        }

        [HttpGet("Grounds")]
        public IActionResult Grounds()
        {
            // Để xem giao diện mà không cần dữ liệu từ DB
            var viewModel = new GroundsViewModel
            {
                AvailableCount = 32,
                OccupiedCount = 18,
                MaintenanceCount = 2,
                CleaningCount = 5,
                TotalGrounds = 57,
                Grounds = GetSampleGrounds()
            };

            return View("AdminGrounds", viewModel);
        }

        private List<GroundItemViewModel> GetSampleGrounds()
        {
            return new List<GroundItemViewModel>
    {
        new GroundItemViewModel
        {
            Id = 1,
            Name = "sân Deluxe Hướng Biển",
            GroundType = "Deluxe",
            Price = 2000000,
            Capacity = 2,
            Status = "Trống",
            Floor = 3,
            GroundNumber = "301",
            Rating = 4.8,
            ImageUrl = "/images/Grounds/deluxe-ocean.jpg",
            Description = "sân sang trọng với tầm nhìn ra biển tuyệt đẹp",
            Amenities = new List<string> { "Wi-Fi", "TV", "Minibar", "Két an toàn" }
        },
        // Thêm các sân mẫu khác tương tự
    };
        }

        [HttpGet("Users")]
        public IActionResult Users()
        {
            // Trả về giao diện quản lý khách hàng với dữ liệu mẫu
            var viewModel = new UsersViewModel
            {
                ActiveCount = 458,
                NewCount = 48,
                VipCount = 23,
                InactiveCount = 7,
                TotalUsers = 536,
                Users = GetSampleUsers()
            };

            return View("AdminUsers", viewModel);
        }

        private List<UserItemViewModel> GetSampleUsers()
        {
            return new List<UserItemViewModel>
    {
        new UserItemViewModel
        {
            Id = "1",
            UserId = "#UID001",
            FirstName = "Phạm",
            LastName = "Tuấn",
            Email = "phamtuan@mail.com",
            Phone = "0912345678",
            RegisterDate = DateTime.ParseExact("10/05/2023", "dd/MM/yyyy", CultureInfo.InvariantCulture),
            BookingsCount = 8,
            TotalSpending = 64500000,
            Status = "active",
            UserType = "vip",
            Address = "123 Nguyễn Văn Linh, Quận 7, TP. Hồ Chí Minh",
            LoyaltyPoints = 1450,
            LastLoginDate = DateTime.Now.AddHours(-2)
        },
        new UserItemViewModel
        {
            Id = "2",
            UserId = "#UID002",
            FirstName = "Nguyễn",
            LastName = "Hương",
            Email = "huongnguyen@mail.com",
            Phone = "0976543210",
            RegisterDate = DateTime.ParseExact("15/06/2023", "dd/MM/yyyy", CultureInfo.InvariantCulture),
            BookingsCount = 6,
            TotalSpending = 52800000,
            Status = "active",
            UserType = "vip",
            Address = "456 Lê Lợi, Quận 1, TP. Hồ Chí Minh",
            LoyaltyPoints = 1280,
            LastLoginDate = DateTime.Now.AddDays(-1)
        },
        new UserItemViewModel
        {
            Id = "3",
            UserId = "#UID003",
            FirstName = "Trần",
            LastName = "Linh",
            Email = "tranlinh@mail.com",
            Phone = "0932145678",
            RegisterDate = DateTime.ParseExact("22/07/2023", "dd/MM/yyyy", CultureInfo.InvariantCulture),
            BookingsCount = 5,
            TotalSpending = 48200000,
            Status = "active",
            UserType = "vip",
            Address = "789 Điện Biên Phủ, Quận 3, TP. Hồ Chí Minh",
            LoyaltyPoints = 950,
            LastLoginDate = DateTime.Now.AddDays(-3)
        },
        new UserItemViewModel
        {
            Id = "4",
            UserId = "#UID004",
            FirstName = "Lê",
            LastName = "Hoàng",
            Email = "lehoang@mail.com",
            Phone = "0987654321",
            RegisterDate = DateTime.ParseExact("05/09/2023", "dd/MM/yyyy", CultureInfo.InvariantCulture),
            BookingsCount = 2,
            TotalSpending = 12500000,
            Status = "inactive",
            UserType = "normal",
            Address = "101 Võ Văn Ngân, Thủ Đức, TP. Hồ Chí Minh",
            LoyaltyPoints = 250,
            LastLoginDate = DateTime.Now.AddDays(-10)
        },
        new UserItemViewModel
        {
            Id = "5",
            UserId = "#UID005",
            FirstName = "Vũ",
            LastName = "Minh",
            Email = "vuminh@mail.com",
            Phone = "0901234567",
            RegisterDate = DateTime.ParseExact("18/10/2023", "dd/MM/yyyy", CultureInfo.InvariantCulture),
            BookingsCount = 1,
            TotalSpending = 3200000,
            Status = "pending",
            UserType = "normal",
            Address = "202 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh",
            LoyaltyPoints = 80,
            LastLoginDate = DateTime.Now.AddDays(-5)
        }
    };
        }

        [HttpGet("Reviews")]
        public IActionResult Reviews()
        {
            // Trả về giao diện quản lý đánh giá
            return View("AdminReviews");
        }

        [HttpGet("Promotions")]
        public IActionResult Promotions()
        {
            // Trả về giao diện quản lý khuyến mãi
            return View("AdminPromotions");
        }

        [HttpGet("Reports")]
        public IActionResult Reports()
        {
            // Trả về giao diện báo cáo tổng hợp
            return View("AdminReports");
        }

        [HttpGet("Settings")]
        public IActionResult Settings()
        {
            // Trả về giao diện cài đặt admin
            return View("AdminSettings");
        }

        [HttpGet("AddGround")]
        public IActionResult AddGround()
        {
            return View();
        }

        [HttpPost("AddGround")]
        public async Task<IActionResult> AddGround(GroundCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Xử lý upload hình ảnh (giả lập)
                    string mainImagePath = "/images/Grounds/Ground-placeholder.jpg";
                    if (model.MainImage != null)
                    {
                        // Giả lập đường dẫn ảnh thành công
                        mainImagePath = $"/images/Grounds/{Guid.NewGuid()}.jpg";
                    }

                    // Giả lập thành công và chuyển hướng
                    TempData["SuccessMessage"] = "Thêm sân mới thành công!";
                    return RedirectToAction("Grounds");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Có lỗi khi thêm sân: {ex.Message}");
                }
            }

            return View(model);
        }
    }
}
