using GroundFootball.Data;
using GroundFootball.Models;
using GroundFootball.ViewModels.Account;
using GroundFootball.ViewModels.Booking;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroundFootball.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Create(int GroundId, DateTime? checkin, DateTime? checkout, int guests = 1)
        {
            var model = new BookingViewModel
            {
                GroundId = 1,
                GroundName = "Sân Bóng Đá Mini Cỏ Nhân Tạo",
                GroundType = "Sân 7 người",
                GroundImageUrl = "/images/grounds/san-bong-mini.jpg",
                CheckInDate = DateTime.Today.AddHours(18), 
                CheckOutDate = DateTime.Today.AddHours(20),
                GuestCount = 10,
                MaxGuests = 14,
                GroundPrice = 500000, 
                Discount = 0,
                FirstName = "Nguyen",
                LastName = "Van A",
                Email = "nguyenvana@example.com",
                Phone = "0123456789"
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var pendingStatus = await _context.BookingStatuses
                    .FirstOrDefaultAsync(s => s.Name == "Chờ xác nhận");

                if (pendingStatus == null)
                {
                    ModelState.AddModelError("", "Lỗi hệ thống: Không tìm thấy trạng thái đặt sân.");
                    return View(model);
                }

                var booking = new Booking
                {
                    GroundId = model.GroundId,
                    CheckIn = model.CheckInDate,
                    CheckOut = model.CheckOutDate,
                    Guests = model.GuestCount,
                    TotalPrice = model.TotalPrice,
                    CreatedDate = DateTime.Now,
                    BookingStatusId = pendingStatus.Id,
                };

                if (User.Identity.IsAuthenticated)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
                    if (user != null)
                    {
                        booking.UserId = user.Id;
                    }
                }
                else
                {
                    // TODO: Xử lý đặt sân cho khách không đăng nhập
                }

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                return RedirectToAction("Confirmation", new { id = booking.Id });
            }

            var Ground = await _context.Grounds.FindAsync(model.GroundId);
            if (Ground != null)
            {
                model.GroundName = Ground.Name;
                model.GroundType = Ground.GroundType;
                model.GroundImageUrl = Ground.ImageUrl;
            }

            return View(model);
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Ground)
                .Include(b => b.BookingStatus)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        public async Task<IActionResult> Index(string status = null)
        {
            var viewModel = new BookingListViewModel
            {
                Status = status,
                Bookings = GetSampleBookings()
            };

            return View(viewModel);
        }

        // Explicitly use GroundFootball.ViewModels.Booking.BookingItemViewModel to resolve ambiguity
        private List<GroundFootball.ViewModels.Booking.BookingItemViewModel> GetSampleBookings()
        {
            return new List<GroundFootball.ViewModels.Booking.BookingItemViewModel>
            {
                new GroundFootball.ViewModels.Booking.BookingItemViewModel
                {
                    Id = 1,
                    BookingNumber = "SB001-2023",
                    GroundName = "Sân Cỏ Nhân Tạo 7 Người",
                    GroundImageUrl = "/images/grounds/san-7nguoi.jpg",
                    CheckInDate = DateTime.Now.AddDays(2).AddHours(18), // ngày + giờ bắt đầu
                    CheckOutDate = DateTime.Now.AddDays(2).AddHours(20), // giờ kết thúc
                    GuestsCount = 14, // số cầu thủ
                    TotalPrice = 600000, // giá thuê 2 tiếng
                    Status = "Chờ xác nhận",
                    BookingDate = DateTime.Now.AddDays(-1),
                    HasReview = false
                },
                new GroundFootball.ViewModels.Booking.BookingItemViewModel
                {
                    Id = 2,
                    BookingNumber = "SB002-2023",
                    GroundName = "Sân Mini 5 Người",
                    GroundImageUrl = "/images/grounds/san-5nguoi.jpg",
                    CheckInDate = DateTime.Now.AddDays(-10).AddHours(17),
                    CheckOutDate = DateTime.Now.AddDays(-10).AddHours(19),
                    GuestsCount = 10,
                    TotalPrice = 400000,
                    Status = "Hoàn thành",
                    BookingDate = DateTime.Now.AddDays(-12),
                    HasReview = true
                },
                new GroundFootball.ViewModels.Booking.BookingItemViewModel
                {
                    Id = 3,
                    BookingNumber = "SB003-2023",
                    GroundName = "Sân 11 Người Cỏ Tự Nhiên",
                    GroundImageUrl = "/images/grounds/san-11nguoi.jpg",
                    CheckInDate = DateTime.Now.AddDays(-3).AddHours(15),
                    CheckOutDate = DateTime.Now.AddDays(-3).AddHours(17),
                    GuestsCount = 22,
                    TotalPrice = 1200000,
                    Status = "Đã xác nhận",
                    BookingDate = DateTime.Now.AddDays(-5),
                    HasReview = false
                },
                new GroundFootball.ViewModels.Booking.BookingItemViewModel
                {
                    Id = 4,
                    BookingNumber = "SB004-2023",
                    GroundName = "Sân Phủi Buổi Tối",
                    GroundImageUrl = "/images/grounds/san-phui.jpg",
                    CheckInDate = DateTime.Now.AddDays(1).AddHours(19),
                    CheckOutDate = DateTime.Now.AddDays(1).AddHours(21),
                    GuestsCount = 12,
                    TotalPrice = 500000,
                    Status = "Đã hủy",
                    BookingDate = DateTime.Now.AddDays(-7),
                    HasReview = false
                },
                new GroundFootball.ViewModels.Booking.BookingItemViewModel
                {
                    Id = 5,
                    BookingNumber = "SB005-2023",
                    GroundName = "Sân 7 Người Có Đèn",
                    GroundImageUrl = "/images/grounds/san-7nguoi-den.jpg",
                    CheckInDate = DateTime.Now.AddDays(5).AddHours(20),
                    CheckOutDate = DateTime.Now.AddDays(5).AddHours(22),
                    GuestsCount = 14,
                    TotalPrice = 700000,
                    Status = "Đã xác nhận",
                    BookingDate = DateTime.Now,
                    HasReview = false
                }
            };
        }


        public IActionResult Details(int id)
        {
            // Cho mục đích demo, tạo dữ liệu mẫu
            var viewModel = new BookingDetailsViewModel
            {
                Id = id,
                BookingNumber = $"B{id:D3}-2023",
                Status = "Đã xác nhận",
                BookingDate = DateTime.Now.AddDays(-5),

                // Thông tin sân
                GroundId = 1,
                GroundName = "sân Deluxe Hướng Biển",
                GroundType = "Deluxe",
                GroundDescription = "sân sang trọng với tầm nhìn tuyệt đẹp ra biển và các tiện nghi hiện đại.",
                GroundImageUrl = "/images/Grounds/deluxe-ocean.jpg",
                GroundRating = 4.8,
                GroundCapacity = 2,
                GroundSize = 45,
                BedType = "1 Giường King",
                Floor = "3",
                Building = "Tòa chính",

                // Thông tin lưu trú
                CheckInDate = DateTime.Now.AddDays(3),
                CheckOutDate = DateTime.Now.AddDays(6),
                GuestsCount = 2,
                SpecialRequests = "Tôi muốn sân trên tầng cao và xa thang máy.",

                // Thông tin khách hàng
                GuestName = "Nguyễn Văn A",
                GuestEmail = "nguyenvana@example.com",
                GuestPhone = "0912345678",

                // Thông tin thanh toán
                GroundPrice = 6000000,
                ServiceFee = 600000,
                TaxFee = 480000,
                Discount = 0,
                TotalPrice = 7080000,
                PaymentMethod = "Thanh toán tại khách sạn",
                PaymentStatus = "Chờ thanh toán",
                PaymentDetails = null,

                // Chính sách hủy sân
                IsCancellable = true,
                FreeCancellationDeadline = DateTime.Now.AddDays(1),

                // Đánh giá
                CanReview = false,
                HasReview = false,

                // Lịch sử hoạt động
                BookingActivities = new List<BookingActivityViewModel>
        {
            new BookingActivityViewModel
            {
                Date = DateTime.Now.AddDays(-5),
                Title = "Đã tạo đặt sân",
                Description = "Đơn đặt sân đã được tạo thành công.",
                Type = "create"
            },
            new BookingActivityViewModel
            {
                Date = DateTime.Now.AddDays(-4),
                Title = "Đã xác nhận đặt sân",
                Description = "Đơn đặt sân đã được xác nhận.",
                Type = "confirm"
            },
            new BookingActivityViewModel
            {
                Date = DateTime.Now.AddDays(-3),
                Title = "Cập nhật yêu cầu đặc biệt",
                Description = "Thêm yêu cầu đặc biệt về vị trí sân.",
                Type = "update"
            }
        }
            };

            return View(viewModel);
        }
    }
}
