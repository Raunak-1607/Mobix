using AutoMapper;
using Mobix.DTOs;
using Tier_X_App.DAL.Model;

namespace Mobix.Mapper
{
    public class MobixMapper : Profile
    {
        public MobixMapper()
        {
            // User
            CreateMap<ApplicationUser, UserDto>()
                .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.Employee != null ? (int?)s.Employee.Id : null))
                .ForMember(d => d.BranchId, o => o.MapFrom(s => s.Employee != null ? (int?)s.Employee.BranchId : null))
                .ForMember(d => d.Designation, o => o.MapFrom(s => s.Employee != null ? s.Employee.Designation : null));

            // Company & Branch
            CreateMap<Company, CompanyDto>();
            CreateMap<CreateCompanyDto, Company>();

            CreateMap<Branch, BranchDto>()
                .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.Company != null ? s.Company.Name : null));
            CreateMap<CreateBranchDto, Branch>();

            // Employee
            CreateMap<Employee, EmployeeDto>()
                .ForMember(d => d.Name, o => o.MapFrom(s => s.User != null ? s.User.Name : null))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.User != null ? s.User.Email : null))
                .ForMember(d => d.Phone, o => o.MapFrom(s => s.User != null ? s.User.Phone : null))
                .ForMember(d => d.BranchName, o => o.MapFrom(s => s.Branch != null ? s.Branch.Name : null));

            // Brand, Category, Product
            CreateMap<PhoneBrand, PhoneBrandDto>();
            CreateMap<CreatePhoneBrandDto, PhoneBrand>();

            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();

            CreateMap<Product, ProductDto>()
                .ForMember(d => d.PhoneBrandName, o => o.MapFrom(s => s.PhoneBrand != null ? s.PhoneBrand.Name : null))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
                .ForMember(d => d.TotalAvailableStock, o => o.MapFrom(s => s.Stocks != null ? s.Stocks.Sum(st => st.Quantity) : 0))
                .ForMember(d => d.IsAvailable, o => o.MapFrom(s => s.Stocks != null && s.Stocks.Sum(st => st.Quantity) > 0));
            CreateMap<CreateProductDto, Product>();

            // Stock
            CreateMap<Stock, StockDto>()
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null))
                .ForMember(d => d.ProductModel, o => o.MapFrom(s => s.Product != null ? s.Product.Model : null))
                .ForMember(d => d.BranchName, o => o.MapFrom(s => s.Branch != null ? s.Branch.Name : null));

            // Cart
            CreateMap<CartItem, CartItemDto>()
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null))
                .ForMember(d => d.ProductModel, o => o.MapFrom(s => s.Product != null ? s.Product.Model : null))
                .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.Product != null ? s.Product.Price : 0m))
                .ForMember(d => d.Subtotal, o => o.MapFrom(s => (s.Product != null ? s.Product.Price : 0m) * s.Quantity));

            CreateMap<Cart, CartDto>()
                .ForMember(d => d.Items, o => o.MapFrom(s => s.CartItems))
                .ForMember(d => d.TotalAmount, o => o.MapFrom(s => s.CartItems.Sum(i => (i.Product != null ? i.Product.Price : 0m) * i.Quantity)));

            // Order & Payment
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null))
                .ForMember(d => d.ProductModel, o => o.MapFrom(s => s.Product != null ? s.Product.Model : null))
                .ForMember(d => d.Subtotal, o => o.MapFrom(s => s.UnitPrice * s.Quantity));

            CreateMap<Payment, PaymentDto>();

            CreateMap<Order, OrderDto>()
                .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.Name : null))
                .ForMember(d => d.BranchName, o => o.MapFrom(s => s.Branch != null ? s.Branch.Name : null));
        }
    }
}
