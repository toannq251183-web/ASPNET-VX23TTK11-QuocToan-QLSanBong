using GroundFootball.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GroundFootball.Data
{
    public class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var context = services.GetRequiredService<ApplicationDbContext>();
            var logger = services.GetRequiredService<ILogger<SeedData>>();

            try
            {
                // Đảm bảo database được tạo
                await context.Database.MigrateAsync();

                // Seed Roles
                await SeedRolesAsync(roleManager, logger);

                // Seed Admin User
                await SeedAdminUserAsync(userManager, logger);

                // Seed Status Data
                await SeedBookingStatusesAsync(context, logger);
                await SeedPaymentStatusesAsync(context, logger);

                // Cập nhật dữ liệu Grounds thành tiếng Việt
                await UpdateGroundsToVietnameseAsync(context, logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database: {ErrorMessage}", ex.Message);
                throw;
            }
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger)
        {
            logger.LogInformation("Checking if Admin role exists...");

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                logger.LogInformation("Creating Admin role...");
                var result = await roleManager.CreateAsync(new IdentityRole("Admin"));

                if (result.Succeeded)
                {
                    logger.LogInformation("Admin role created successfully.");
                }
                else
                {
                    logger.LogError("Failed to create Admin role: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            else
            {
                logger.LogInformation("Admin role already exists.");
            }

            // Tạo role Guest nếu cần
            if (!await roleManager.RoleExistsAsync("Guest"))
            {
                logger.LogInformation("Creating Guest role...");
                var result = await roleManager.CreateAsync(new IdentityRole("Guest"));

                if (result.Succeeded)
                {
                    logger.LogInformation("Guest role created successfully.");
                }
                else
                {
                    logger.LogError("Failed to create Guest role: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager, ILogger logger)
        {
            logger.LogInformation("Checking if admin user exists...");

            var adminUser = await userManager.FindByEmailAsync("admin@hotel.com");

            if (adminUser == null)
            {
                logger.LogInformation("Creating admin user...");

                adminUser = new ApplicationUser
                {
                    UserName = "admin@hotel.com",
                    Email = "admin@hotel.com",
                    EmailConfirmed = true,
                    FullName = "Administrator"
                };

                var createResult = await userManager.CreateAsync(adminUser, "Admin123!");

                if (createResult.Succeeded)
                {
                    logger.LogInformation("Admin user created successfully.");

                    var roleResult = await userManager.AddToRoleAsync(adminUser, "Admin");

                    if (roleResult.Succeeded)
                    {
                        logger.LogInformation("Admin role assigned to user successfully.");
                    }
                    else
                    {
                        logger.LogError("Failed to assign Admin role: {Errors}",
                            string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    logger.LogError("Failed to create admin user: {Errors}",
                        string.Join(", ", createResult.Errors.Select(e => e.Description)));
                }
            }
            else
            {
                logger.LogInformation("Admin user already exists.");
            }
        }

        //private static async Task SeedGroundsAsync(ApplicationDbContext context, ILogger logger)
        //{
        //    if (!context.Grounds.Any())
        //    {
        //        logger.LogInformation("Seeding sample Grounds...");

        //        var Grounds = new List<Ground>
        //{
        //    new Ground
        //    {
        //        Name = "sân Deluxe Hướng Biển",
        //        Description = "sân sang trọng với tầm nhìn tuyệt đẹp ra biển và các tiện nghi hiện đại.",
        //        Price = 2000000m, // 2,000,000 VND
        //        ImageUrl = "/images/Grounds/deluxe-ocean.jpg",
        //        GroundType = "Deluxe",
        //        IsAvailable = true,
        //        AverageRating = 4.5
        //    },
        //    new Ground
        //    {
        //        Name = "sân Standard Giường Đôi",
        //        Description = "sân thoải mái với giường đôi, phù hợp cho khách công tác.",
        //        Price = 1200000m, // 1,200,000 VND
        //        ImageUrl = "/images/Grounds/standard-twin.jpg",
        //        GroundType = "Standard",
        //        IsAvailable = true,
        //        AverageRating = 4.0
        //    },
        //    new Ground
        //    {
        //        Name = "sân Suite Gia Đình",
        //        Description = "sân rộng rãi lý tưởng cho gia đình có trẻ em.",
        //        Price = 3500000m, // 3,500,000 VND
        //        ImageUrl = "/images/Grounds/family-suite.jpg",
        //        GroundType = "Suite",
        //        IsAvailable = true,
        //        AverageRating = 4.8
        //    },
        //    new Ground
        //    {
        //        Name = "sân Executive Business",
        //        Description = "sân chuyên nghiệp với bàn làm việc và internet tốc độ cao.",
        //        Price = 1800000m, // 1,800,000 VND
        //        ImageUrl = "/images/Grounds/executive-business.jpg",
        //        GroundType = "Executive",
        //        IsAvailable = true,
        //        AverageRating = 4.3
        //    },
        //    new Ground
        //    {
        //        Name = "sân Tổng Thống",
        //        Description = "sân cao cấp nhất với ban công riêng và dịch vụ premium.",
        //        Price = 8000000m, // 8,000,000 VND
        //        ImageUrl = "/images/Grounds/presidential-suite.jpg",
        //        GroundType = "Presidential",
        //        IsAvailable = true,
        //        AverageRating = 5.0
        //    }
        //};

        //        context.Grounds.AddRange(Grounds);
        //        await context.SaveChangesAsync();

        //        logger.LogInformation("Sample Grounds seeded successfully.");
        //    }
        //    else
        //    {
        //        logger.LogInformation("Grounds already exist in database.");
        //    }
        //}

        private static async Task SeedBookingStatusesAsync(ApplicationDbContext context, ILogger logger)
        {
            if (!context.BookingStatuses.Any())
            {
                logger.LogInformation("Seeding booking statuses...");

                var statuses = new List<BookingStatus>
        {
            new BookingStatus { Name = "Chờ xác nhận", Description = "Đơn đặt sân đang chờ xác nhận", IsActive = true },
            new BookingStatus { Name = "Đã xác nhận", Description = "Đơn đặt sân đã được xác nhận và thanh toán", IsActive = true },
            new BookingStatus { Name = "Hoàn thành", Description = "Khách đã check-out", IsActive = true },
            new BookingStatus { Name = "Đã hủy", Description = "Đơn đặt sân đã bị hủy", IsActive = true }
        };

                context.BookingStatuses.AddRange(statuses);
                await context.SaveChangesAsync();

                logger.LogInformation("Booking statuses seeded successfully.");
            }
        }

        private static async Task SeedPaymentStatusesAsync(ApplicationDbContext context, ILogger logger)
        {
            if (!context.PaymentStatuses.Any())
            {
                logger.LogInformation("Seeding payment statuses...");

                var statuses = new List<PaymentStatus>
        {
            new PaymentStatus { Name = "Đang xử lý", Description = "Thanh toán đang được xử lý", IsActive = true },
            new PaymentStatus { Name = "Thành công", Description = "Thanh toán thành công", IsActive = true },
            new PaymentStatus { Name = "Thất bại", Description = "Thanh toán thất bại", IsActive = true },
            new PaymentStatus { Name = "Đã hoàn tiền", Description = "Đã hoàn tiền", IsActive = true }
        };

                context.PaymentStatuses.AddRange(statuses);
                await context.SaveChangesAsync();

                logger.LogInformation("Payment statuses seeded successfully.");
            }
        }
        private static async Task UpdateGroundsToVietnameseAsync(ApplicationDbContext context, ILogger logger)
        {
            logger.LogInformation("Updating Grounds to Vietnamese data...");

            // Xóa tất cả Grounds hiện tại
            var existingGrounds = context.Grounds.ToList();
            if (existingGrounds.Any())
            {
                context.Grounds.RemoveRange(existingGrounds);
                await context.SaveChangesAsync();
                logger.LogInformation("Removed {Count} existing Grounds.", existingGrounds.Count);
            }

            // Thêm dữ liệu sân bóng
            var vietnameseGrounds = new List<Ground>
    {
        new Ground
        {
            Name = "Sân Cỏ Nhân Tạo 5 Người - A1",
            Description = "Sân cỏ nhân tạo chất lượng cao, phù hợp cho 5 người/đội. Có hệ thống chiếu sáng ban giờ.",
            Price = 300000m, // giá thuê 1 giờ
            ImageUrl = "https://cdnphoto.dantri.com.vn/q82m4qzqQdYlAfN8-b5M7qB3WqY=/2022/09/15/san-bong-5-nguoi-1663215665164.jpg",
            GroundType = "5 Người",
            IsAvailable = true,
            AverageRating = 4.5
        },
        new Ground
        {
            Name = "Sân Mini 7 Người - B1",
            Description = "Sân mini 7 người rộng rãi, có lưới chắn bóng, phù hợp thi đấu giao hữu.",
            Price = 500000m,
            ImageUrl = "https://xaydungsanbong.com/wp-content/uploads/2020/10/san-bong-7-nguoi-1.jpg",
            GroundType = "7 Người",
            IsAvailable = true,
            AverageRating = 4.2
        },
        new Ground
        {
            Name = "Sân 11 Người - C1",
            Description = "Sân bóng đá 11 người đạt chuẩn, cỏ nhân tạo cao cấp, thích hợp tổ chức giải đấu.",
            Price = 1200000m,
            ImageUrl = "https://thethaothientruong.vn/pic/news/images/san-bong-11-nguoi-co-nhan-tao.jpg",
            GroundType = "11 Người",
            IsAvailable = true,
            AverageRating = 4.8
        },
        new Ground
        {
            Name = "Sân 7 Người Có Khán Đài - B2",
            Description = "Sân 7 người có khán đài nhỏ cho cổ động viên, hệ thống đèn LED hiện đại.",
            Price = 600000m,
            ImageUrl = "https://media-cdn-v2.laodong.vn/Storage/NewsPortal/2023/6/2/1205151/San-Co-Nhan-Tao-2.jpg",
            GroundType = "7 Người",
            IsAvailable = true,
            AverageRating = 4.6
        },
        new Ground
        {
            Name = "Sân 5 Người Trong Nhà - D1",
            Description = "Sân bóng đá futsal trong nhà, mặt sân gỗ, phù hợp chơi bóng kỹ thuật.",
            Price = 400000m,
            ImageUrl = "https://toplist.vn/images/800px/ha-noi-arena-futsal-461291.jpg",
            GroundType = "Futsal",
            IsAvailable = true,
            AverageRating = 4.7
        }
    };

            context.Grounds.AddRange(vietnameseGrounds);
            await context.SaveChangesAsync();

            logger.LogInformation("Added {Count} Vietnamese Grounds successfully.", vietnameseGrounds.Count);
        }
    }
}
