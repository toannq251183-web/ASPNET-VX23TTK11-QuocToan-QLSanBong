using System.ComponentModel.DataAnnotations;

namespace GroundFootball.ViewModels.Booking
{
    public class BookingViewModel
    {
        public int GroundId { get; set; }

        public string GroundName { get; set; }

        public string GroundType { get; set; }

        public string GroundImageUrl { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày nhận sân")]
        [Display(Name = "Ngày nhận sân")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày trả sân")]
        [Display(Name = "Ngày trả sân")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn số khách")]
        [Range(1, 10, ErrorMessage = "Số khách phải từ 1 đến 10 người")]
        [Display(Name = "Số khách")]
        public int GuestCount { get; set; }

        [Display(Name = "Yêu cầu đặc biệt")]
        public string SpecialRequests { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [Display(Name = "Tên")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ")]
        [Display(Name = "Họ")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ email")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        // Calculated properties
        public int NightCount => (CheckOutDate - CheckInDate).Days;

        public int MaxGuests { get; set; }

        public decimal GroundPrice { get; set; }

        public decimal Discount { get; set; }

        public decimal TotalPrice => (GroundPrice * NightCount) + (GroundPrice * NightCount * 0.05m) + (GroundPrice * NightCount * 0.1m) - Discount;
    }
}
