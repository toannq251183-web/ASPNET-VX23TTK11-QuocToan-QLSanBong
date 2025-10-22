using GroundFootball.ViewModels.Account;
using Microsoft.AspNetCore.Mvc;

namespace GroundFootball.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Profile()
        {
            // Tạo dữ liệu mẫu cho trang profile
            var model = new ProfileViewModel
            {
                FirstName = "Nguyễn",
                LastName = "Văn A",
                Email = "nguyenvana@gmail.com",
                PhoneNumber = "0987654321",
                Birthdate = new DateTime(1990, 1, 1),
                Gender = "male",
                Address = "123 Nguyễn Văn Linh",
                City = "Hồ Chí Minh",
                State = "TP.HCM",
                ZipCode = "70000",
                CreatedAt = DateTime.Now.AddMonths(-6),
                BookingsCount = 5,
                ReviewsCount = 3,
                LoyaltyPoints = 250,
                LoyaltyTier = "Silver",
                NextTier = "Gold",
                PointsToNextTier = 150,
                NextTierProgress = 62,
                TwoFactorEnabled = false,

                // Thêm dữ liệu đặt sân mẫu
                Bookings = new List<BookingItemViewModel>
        {
            new BookingItemViewModel
            {
                Id = 1,
                BookingNumber = "SB001",
                GroundName = "Sân Cỏ Nhân Tạo 7 Người",
                GroundImageUrl = "/images/grounds/san-7nguoi.jpg",
                CheckInDate = DateTime.Now.AddDays(3).AddHours(18),
                CheckOutDate = DateTime.Now.AddDays(3).AddHours(20),
                GuestsCount = 14,
                TotalPrice = 600000,
                Status = "Confirmed",
                BookingDate = DateTime.Now.AddDays(-10),
                HasReview = false
            },
            new BookingItemViewModel
            {
                Id = 2,
                BookingNumber = "SB002",
                GroundName = "Sân Mini 5 Người",
                GroundImageUrl = "/images/grounds/san-5nguoi.jpg",
                CheckInDate = DateTime.Now.AddDays(-14).AddHours(17),
                CheckOutDate = DateTime.Now.AddDays(-14).AddHours(19),
                GuestsCount = 10,
                TotalPrice = 400000,
                Status = "Completed",
                BookingDate = DateTime.Now.AddDays(-25),
                HasReview = true
            }
        },

                // Thêm đánh giá mẫu
                Reviews = new List<ReviewItemViewModel>
        {
            new ReviewItemViewModel
            {
                Id = 1,
                GroundName = "Sân Mini 5 Người",
                Rating = 5,
                Comment = "Sân đẹp, cỏ mới, đèn sáng. Nhân viên hỗ trợ nhiệt tình.",
                CreatedAt = DateTime.Now.AddDays(-9)
            },
            new ReviewItemViewModel
            {
                Id = 2,
                GroundName = "Sân 11 Người Cỏ Tự Nhiên",
                Rating = 4,
                Comment = "Sân rộng, phù hợp thi đấu. Tuy nhiên phòng thay đồ hơi nhỏ.",
                CreatedAt = DateTime.Now.AddDays(-45)
            }
        },

                // Thêm sân yêu thích mẫu
                FavoriteGrounds = new List<FavoriteGroundViewModel>
        {
            new FavoriteGroundViewModel
            {
                Id = 1,
                Name = "Sân 11 Người",
                ImageUrl = "/images/grounds/san-11nguoi.jpg",
                Price = 1200000,
                Rating = 5.0,
                Capacity = 22,
                GroundType = "Cỏ tự nhiên"
            },
            new FavoriteGroundViewModel
            {
                Id = 2,
                Name = "Sân 7 Người Có Đèn",
                ImageUrl = "/images/grounds/san-7nguoi-den.jpg",
                Price = 700000,
                Rating = 4.5,
                Capacity = 14,
                GroundType = "Cỏ nhân tạo"
            }
        },

                // Thêm lịch sử điểm thưởng mẫu
                LoyaltyPointsHistory = new List<LoyaltyPointHistoryViewModel>
        {
            new LoyaltyPointHistoryViewModel
            {
                Date = DateTime.Now.AddDays(-10),
                Description = "Đặt sân SB001",
                Points = 60,
                Status = "Completed"
            },
            new LoyaltyPointHistoryViewModel
            {
                Date = DateTime.Now.AddDays(-25),
                Description = "Đặt sân SB002",
                Points = 40,
                Status = "Completed"
            },
            new LoyaltyPointHistoryViewModel
            {
                Date = DateTime.Now.AddDays(-60),
                Description = "Điểm thưởng chào mừng",
                Points = 50,
                Status = "Completed"
            }
        },

                // Thêm hoạt động đăng nhập mẫu
                LoginActivities = new List<LoginActivityViewModel>
        {
            new LoginActivityViewModel
            {
                Device = "Windows Chrome 115.0.5790",
                Location = "Hồ Chí Minh, Việt Nam",
                IpAddress = "203.113.148.XX",
                Time = DateTime.Now.AddHours(-1),
                Status = "Current"
            },
            new LoginActivityViewModel
            {
                Device = "iPhone Safari iOS 16.5",
                Location = "Hồ Chí Minh, Việt Nam",
                IpAddress = "42.116.83.XX",
                Time = DateTime.Now.AddDays(-2),
                Status = "Success"
            },
            new LoginActivityViewModel
            {
                Device = "Android Chrome 115.0.5790",
                Location = "Hà Nội, Việt Nam",
                IpAddress = "14.241.224.XX",
                Time = DateTime.Now.AddDays(-7),
                Status = "Success"
            }
        }
            };

            return View(model);
        }


        [HttpPost]
        public IActionResult Logout()
        {
            // Xử lý đăng xuất
            return RedirectToAction("Index", "Home");
        }
    }
}
