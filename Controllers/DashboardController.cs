using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Mobix.DTOs;
using Mobix.Guard;
using Tier_X_App.BLL.Services;

namespace Mobix.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [SessionAuthorizer]
    public class DashboardController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IPaymentService _paymentService;
        private readonly IProductService _productService;
        private readonly IStockService _stockService;
        private readonly IEmployeeService _employeeService;
        private readonly IMapper _mapper;

        public DashboardController(
            IOrderService orderService,
            ICartService cartService,
            IPaymentService paymentService,
            IProductService productService,
            IStockService stockService,
            IEmployeeService employeeService,
            IMapper mapper)
        {
            _orderService = orderService;
            _cartService = cartService;
            _paymentService = paymentService;
            _productService = productService;
            _stockService = stockService;
            _employeeService = employeeService;
            _mapper = mapper;
        }

        [HttpGet("customer")]
        [RoleAuthorizer("Customer")]
        public async Task<IActionResult> GetCustomerDashboard()
        {
            var customerId = HttpContext.Session.GetString("UserId")!;
            var orders = (await _orderService.GetOrdersByCustomerId(customerId)).ToList();
            var cart = await _cartService.GetOrCreateActiveCart(customerId);
            var payments = (await _paymentService.GetPaymentsByCustomerId(customerId)).ToList();

            return Ok(new
            {
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(o => o.Status == "Pending"),
                CompletedOrders = orders.Count(o => o.Status == "Delivered"),
                CartItemCount = cart.CartItems.Sum(i => i.Quantity),
                RecentOrders = _mapper.Map<List<OrderDto>>(orders.Take(5).ToList()),
                RecentPayments = _mapper.Map<List<PaymentDto>>(payments.Take(5).ToList())
            });
        }

        [HttpGet("employee")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> GetEmployeeDashboard()
        {
            var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
            var products = (await _productService.GetProducts()).ToList();
            var stocks = (await _stockService.GetStocksByBranchId(branchId)).ToList();
            var lowStocks = (await _stockService.GetLowStocksByBranchId(branchId, 5)).ToList();
            var orders = (await _orderService.GetOrdersByBranchId(branchId)).ToList();

            var validSalesOrders = orders.Where(o => o.Status != "Cancelled" && o.Status != "Rejected").ToList();

            return Ok(new
            {
                BranchId = branchId,
                TotalProducts = products.Count,
                TotalBranchStockQuantity = stocks.Sum(s => s.Quantity),
                LowStockProductCount = lowStocks.Count,
                PendingOrderCount = orders.Count(o => o.Status == "Pending"),
                ProcessingOrderCount = orders.Count(o => o.Status == "Processing"),
                DeliveredOrderCount = orders.Count(o => o.Status == "Delivered"),
                TotalBranchSales = validSalesOrders.Sum(o => o.TotalAmount),
                RecentOrders = _mapper.Map<List<OrderDto>>(orders.Take(5).ToList())
            });
        }

        [HttpGet("branch-manager")]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> GetBranchManagerDashboard()
        {
            var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
            var employees = (await _employeeService.GetEmployeesByBranchId(branchId)).ToList();
            var stocks = (await _stockService.GetStocksByBranchId(branchId)).ToList();
            var lowStocks = (await _stockService.GetLowStocksByBranchId(branchId, 5)).ToList();
            var orders = (await _orderService.GetOrdersByBranchId(branchId)).ToList();

            var validSalesOrders = orders.Where(o => o.Status != "Cancelled" && o.Status != "Rejected").ToList();
            var statusBreakdown = orders
                .GroupBy(o => o.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            return Ok(new
            {
                BranchId = branchId,
                TotalBranchEmployees = employees.Count,
                TotalBranchStockQuantity = stocks.Sum(s => s.Quantity),
                LowStockProducts = _mapper.Map<List<StockDto>>(lowStocks),
                TotalBranchOrders = orders.Count,
                OrderStatusBreakdown = statusBreakdown,
                TotalBranchSales = validSalesOrders.Sum(o => o.TotalAmount),
                DeliveredSales = orders.Where(o => o.Status == "Delivered").Sum(o => o.TotalAmount)
            });
        }
    }
}
