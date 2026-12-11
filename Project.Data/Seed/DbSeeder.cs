using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Project.Core.Enums;
using Project.Core.Interfaces.Persistence;
using Project.Core.Models;
using Project.Data.Context;

namespace Project.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            if (EF.IsDesignTime)
                return;

            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            await SeedUsersAsync(roleManager, userManager, unitOfWork);
            await SeedCatalogAsync(context, userManager, unitOfWork);
        }

        private static async Task SeedUsersAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork)
        {
            string[] roles = ["Admin", "User"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể tạo role '{role}': {errors}");
                    }
                }
            }

            // Chỉ tạo tài khoản mẫu khi database chưa có user nào
            if (await userManager.Users.AnyAsync())
                return;

            var seedUsers = new (ApplicationUser User, string Password, string Role)[]
            {
                (
                    new ApplicationUser
                    {
                        FullName = "Quản trị viên RentMate",
                        Email = "admin@rentmate.vn",
                        UserName = "admin@rentmate.vn",
                        PhoneNumber = "0901000001",
                        EmailConfirmed = true,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    "Admin@123",
                    "Admin"
                ),
                (
                    new ApplicationUser
                    {
                        FullName = "Nguyễn Văn An",
                        Email = "user1@rentmate.vn",
                        UserName = "user1@rentmate.vn",
                        PhoneNumber = "0901000002",
                        EmailConfirmed = true,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    "User@123",
                    "User"
                ),
                (
                    new ApplicationUser
                    {
                        FullName = "Trần Thị Bình",
                        Email = "user2@rentmate.vn",
                        UserName = "user2@rentmate.vn",
                        PhoneNumber = "0901000003",
                        EmailConfirmed = true,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    "User@123",
                    "User"
                )
            };

            await unitOfWork.BeginTransactionAsync();
            try
            {
                foreach (var (user, password, role) in seedUsers)
                {
                    var createResult = await userManager.CreateAsync(user, password);
                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể tạo tài khoản mẫu '{user.Email}': {errors}");
                    }

                    var addRoleResult = await userManager.AddToRoleAsync(user, role);
                    if (!addRoleResult.Succeeded)
                    {
                        var errors = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể gán role '{role}' cho '{user.Email}': {errors}");
                    }
                }

                await unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        private static async Task SeedCatalogAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork)
        {
            // 1. Seed danh mục cha & danh mục con nếu bảng Categories đang trống
            if (!await context.Categories.AnyAsync())
            {
                await unitOfWork.BeginTransactionAsync();
                try
                {
                    var cameraParent = new Category
                    {
                        CategoryName = "Máy ảnh & Quay phim",
                        Description = "Máy ảnh mirrorless, ống kính, gimbal và thiết bị quay dựng.",
                        ImageUrl = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=400&q=80",
                        IsActive = true
                    };
                    var campingParent = new Category
                    {
                        CategoryName = "Cắm trại & Dã ngoại",
                        Description = "Lều trại, túi ngủ, bàn ghế gấp và phụ kiện outdoor.",
                        ImageUrl = "https://images.unsplash.com/photo-1504280390367-361c6d9f38f4?auto=format&fit=crop&w=400&q=80",
                        IsActive = true
                    };
                    var techParent = new Category
                    {
                        CategoryName = "Công nghệ & Laptop",
                        Description = "Laptop, máy tính bảng, máy chiếu và loa sự kiện.",
                        ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=400&q=80",
                        IsActive = true
                    };
                    var sportParent = new Category
                    {
                        CategoryName = "Thể thao & Di chuyển",
                        Description = "Xe đạp thể thao, vợt pickleball, ván SUP và phụ kiện.",
                        ImageUrl = "https://images.unsplash.com/photo-1485965120184-e220f721d03e?auto=format&fit=crop&w=400&q=80",
                        IsActive = true
                    };

                    context.Categories.AddRange(cameraParent, campingParent, techParent, sportParent);
                    await unitOfWork.SaveChangesAsync();

                    var childCategories = new List<Category>
                    {
                        new()
                        {
                            CategoryName = "Máy ảnh Mirrorless",
                            Description = "Máy ảnh Sony, Fujifilm, Canon kèm lens đa dụng.",
                            ParentCategoryId = cameraParent.Id,
                            IsActive = true
                        },
                        new()
                        {
                            CategoryName = "Gimbal & Phụ kiện quay",
                            Description = "Chống rung DJI, micro thu âm và đèn LED.",
                            ParentCategoryId = cameraParent.Id,
                            IsActive = true
                        },
                        new()
                        {
                            CategoryName = "Lều trại & Tăng bạt",
                            Description = "Lều 2–6 người chống mưa, dễ dựng.",
                            ParentCategoryId = campingParent.Id,
                            IsActive = true
                        },
                        new()
                        {
                            CategoryName = "Bàn ghế & Bếp dã ngoại",
                            Description = "Bộ bàn ghế gấp gọn, bếp gas mini, đèn pin.",
                            ParentCategoryId = campingParent.Id,
                            IsActive = true
                        },
                        new()
                        {
                            CategoryName = "Laptop & Máy tính bảng",
                            Description = "MacBook, iPad phục vụ học tập, thiết kế, thuyết trình.",
                            ParentCategoryId = techParent.Id,
                            IsActive = true
                        },
                        new()
                        {
                            CategoryName = "Máy chiếu & Âm thanh",
                            Description = "Máy chiếu mini Full HD, loa Bluetooth tiệc ngoài trời.",
                            ParentCategoryId = techParent.Id,
                            IsActive = true
                        },
                        new()
                        {
                            CategoryName = "Xe đạp & Dụng cụ thể thao",
                            Description = "Xe đạp touring, vợt cầu lông, bộ pickleball.",
                            ParentCategoryId = sportParent.Id,
                            IsActive = true
                        }
                    };

                    context.Categories.AddRange(childCategories);
                    await unitOfWork.SaveChangesAsync();
                    await unitOfWork.CommitTransactionAsync();
                }
                catch
                {
                    await unitOfWork.RollbackTransactionAsync();
                    throw;
                }
            }

            // 2. Seed sản phẩm cho thuê mẫu nếu bảng Items đang trống
            if (await context.Items.AnyAsync())
                return;

            var owner1 = await userManager.FindByEmailAsync("user1@rentmate.vn")
                ?? await userManager.Users.FirstOrDefaultAsync();
            var owner2 = await userManager.FindByEmailAsync("user2@rentmate.vn")
                ?? owner1;

            if (owner1 == null || owner2 == null)
                return;

            var categoryMap = await context.Categories
                .AsNoTracking()
                .ToDictionaryAsync(c => c.CategoryName, c => c.Id);

            int GetCatId(string preferredName)
            {
                if (categoryMap.TryGetValue(preferredName, out int id))
                    return id;
                return categoryMap.Values.First();
            }

            var now = DateTime.UtcNow;

            var seedItems = new List<Item>
            {
                new()
                {
                    ItemName = "Sony Alpha A6400 + Lens 18-135mm",
                    Brand = "Sony",
                    Description = "Máy ảnh mirrorless quay 4K sắc nét, kèm 2 pin dự phòng, thẻ nhớ 64GB và túi đeo chống sốc.",
                    PricePerDay = 320000,
                    DepositAmount = 2000000,
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Province = "TP. Hồ Chí Minh",
                    Area = "Quận 1",
                    DiscountPercent = 15,
                    DiscountMinDays = 3,
                    RequireVerifiedRenter = true,
                    CategoryId = GetCatId("Máy ảnh Mirrorless"),
                    OwnerId = owner1.Id,
                    CreatedAt = now.AddHours(-2),
                    Images =
                    {
                        new ItemImage
                        {
                            ImageUrl = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=800&q=80",
                            IsPrimary = true,
                            CreatedAt = now.AddHours(-2)
                        }
                    }
                },
                new()
                {
                    ItemName = "Gimbal DJI RS 3 Mini Chống Rung",
                    Brand = "DJI",
                    Description = "Trọng lượng siêu nhẹ chỉ 795g, hỗ trợ quay dọc TikTok/Reels, pin dùng liên tục tới 10 giờ.",
                    PricePerDay = 180000,
                    DepositAmount = 1000000,
                    Condition = ItemCondition.New,
                    Status = ItemStatus.Available,
                    Province = "TP. Hồ Chí Minh",
                    Area = "Quận Bình Thạnh",
                    DiscountPercent = 10,
                    DiscountMinDays = 2,
                    CategoryId = GetCatId("Gimbal & Phụ kiện quay"),
                    OwnerId = owner2.Id,
                    CreatedAt = now.AddHours(-5),
                    Images =
                    {
                        new ItemImage
                        {
                            ImageUrl = "https://images.unsplash.com/photo-1589872307379-0ffdf9829123?auto=format&fit=crop&w=800&q=80",
                            IsPrimary = true,
                            CreatedAt = now.AddHours(-5)
                        }
                    }
                },
                new()
                {
                    ItemName = "Lều Cắm Trại Naturehike 4 Người",
                    Brand = "Naturehike",
                    Description = "Lều 2 lớp chống thấm nước PU3000mm, dựng nhanh trong 5 phút, tặng kèm tấm lót cách nhiệt.",
                    PricePerDay = 140000,
                    DepositAmount = 500000,
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Province = "TP. Hồ Chí Minh",
                    Area = "TP. Thủ Đức",
                    DiscountPercent = 10,
                    DiscountMinDays = 3,
                    CategoryId = GetCatId("Lều trại & Tăng bạt"),
                    OwnerId = owner1.Id,
                    CreatedAt = now.AddDays(-1),
                    Images =
                    {
                        new ItemImage
                        {
                            ImageUrl = "https://images.unsplash.com/photo-1504280390367-361c6d9f38f4?auto=format&fit=crop&w=800&q=80",
                            IsPrimary = true,
                            CreatedAt = now.AddDays(-1)
                        }
                    }
                },
                new()
                {
                    ItemName = "Combo Bàn Ghế Gấp Dã Ngoại 4 Món",
                    Brand = "Kazmi",
                    Description = "Gồm 1 bàn nhôm cuộn + 4 ghế xếp tựa lưng + túi đựng gọn bỏ cốp xe, tải trọng 100kg/ghế.",
                    PricePerDay = 110000,
                    DepositAmount = 400000,
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Province = "Đà Nẵng",
                    Area = "Quận Hải Châu",
                    DiscountPercent = 0,
                    DiscountMinDays = 0,
                    CategoryId = GetCatId("Bàn ghế & Bếp dã ngoại"),
                    OwnerId = owner2.Id,
                    CreatedAt = now.AddDays(-2),
                    Images =
                    {
                        new ItemImage
                        {
                            ImageUrl = "https://images.unsplash.com/photo-1537905569824-f89f14cceb68?auto=format&fit=crop&w=800&q=80",
                            IsPrimary = true,
                            CreatedAt = now.AddDays(-2)
                        }
                    }
                },
                new()
                {
                    ItemName = "MacBook Air M2 13 inch 16GB/512GB",
                    Brand = "Apple",
                    Description = "Máy chạy mượt cho lập trình, thuyết trình đồ án và chỉnh ảnh, kèm sạc nhanh MagSafe 67W.",
                    PricePerDay = 290000,
                    DepositAmount = 3000000,
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Province = "Hà Nội",
                    Area = "Quận Cầu Giấy",
                    DiscountPercent = 15,
                    DiscountMinDays = 4,
                    RequireVerifiedRenter = true,
                    CategoryId = GetCatId("Laptop & Máy tính bảng"),
                    OwnerId = owner1.Id,
                    CreatedAt = now.AddDays(-3),
                    Images =
                    {
                        new ItemImage
                        {
                            ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=800&q=80",
                            IsPrimary = true,
                            CreatedAt = now.AddDays(-3)
                        }
                    }
                },
                new()
                {
                    ItemName = "Máy Chiếu Mini Wanbo T6 Max Full HD",
                    Brand = "Wanbo",
                    Description = "Độ phân giải Full HD 1080p, tích hợp Android TV và loa kép, phù hợp xem phim cuối tuần hoặc họp nhóm.",
                    PricePerDay = 150000,
                    DepositAmount = 800000,
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Province = "TP. Hồ Chí Minh",
                    Area = "Quận 3",
                    DiscountPercent = 0,
                    DiscountMinDays = 0,
                    CategoryId = GetCatId("Máy chiếu & Âm thanh"),
                    OwnerId = owner2.Id,
                    CreatedAt = now.AddDays(-4),
                    Images =
                    {
                        new ItemImage
                        {
                            ImageUrl = "https://images.unsplash.com/photo-1517604931442-7e0c8ed2963c?auto=format&fit=crop&w=800&q=80",
                            IsPrimary = true,
                            CreatedAt = now.AddDays(-4)
                        }
                    }
                },
                new()
                {
                    ItemName = "Loa Bluetooth JBL PartyBox Encore",
                    Brand = "JBL",
                    Description = "Công suất 100W kèm 2 micro không dây, chống nước IPX4 và đèn LED theo nhạc cực cháy.",
                    PricePerDay = 220000,
                    DepositAmount = 1200000,
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Province = "Hà Nội",
                    Area = "Quận Đống Đa",
                    DiscountPercent = 10,
                    DiscountMinDays = 2,
                    CategoryId = GetCatId("Máy chiếu & Âm thanh"),
                    OwnerId = owner1.Id,
                    CreatedAt = now.AddDays(-5),
                    Images =
                    {
                        new ItemImage
                        {
                            ImageUrl = "https://images.unsplash.com/photo-1545454675-3531b543be5d?auto=format&fit=crop&w=800&q=80",
                            IsPrimary = true,
                            CreatedAt = now.AddDays(-5)
                        }
                    }
                },
                new()
                {
                    ItemName = "Xe Đạp Touring Giant Escape 2",
                    Brand = "Giant",
                    Description = "Khung nhôm nhẹ, phanh đĩa thủy lực an toàn, đi kèm mũ bảo hiểm, khóa dây và đèn hậu.",
                    PricePerDay = 120000,
                    DepositAmount = 1000000,
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Province = "Đà Nẵng",
                    Area = "Quận Sơn Trà",
                    DiscountPercent = 10,
                    DiscountMinDays = 3,
                    CategoryId = GetCatId("Xe đạp & Dụng cụ thể thao"),
                    OwnerId = owner2.Id,
                    CreatedAt = now.AddDays(-6),
                    Images =
                    {
                        new ItemImage
                        {
                            ImageUrl = "https://images.unsplash.com/photo-1485965120184-e220f721d03e?auto=format&fit=crop&w=800&q=80",
                            IsPrimary = true,
                            CreatedAt = now.AddDays(-6)
                        }
                    }
                }
            };

            await unitOfWork.BeginTransactionAsync();
            try
            {
                context.Items.AddRange(seedItems);
                await unitOfWork.SaveChangesAsync();
                await unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
