using ElectronicStore.Api.Data;
using ElectronicStore.Api.Dto;
using ElectronicStore.Api.Helper;
using ElectronicStore.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ElectronicStoreContext _context;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public CustomerService(ElectronicStoreContext context, IConfiguration config, IWebHostEnvironment env)
        {
            _context = context;
            _config = config;
            _env = env;
        }

        private string GetBaseUrl() => _config["AppSettings:BaseUrl"];

        private string GetFolder()
        {
            var relative = _config["AccountPath:AccountPath"] ?? "Image/AvatarAccount/";
            return Path.Combine(_env.WebRootPath ?? "wwwroot", relative);
        }

        private object MapCustomerToDto(Customer c)
        {
            var baseUrl = GetBaseUrl();
            return new
            {
                c.CustomerId,
                c.FullName,
                c.Address,
                c.Gender,
                c.BirthDate,
                c.Phone,
                c.Point,
                Email = c.Account?.Email,
                IsActive = c.Account?.IsActive,
                ImageUrl = c.Account != null
                    ? $"{baseUrl}{_config["ImageSettings:AccountPath"]}{c.Account.Avatar}"
                    : null
            };
        }

        public async Task<(bool Success, string Message, object? Data)> GetAllCustomersAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var query = _context.Customers
                    .Include(c => c.Account)
                    .OrderByDescending(c => c.CustomerId);

                var totalItems = await query.CountAsync();

                var customers = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (true, "Success", new
                {
                    TotalItems = totalItems,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                    Data = customers.Select(MapCustomerToDto)
                });
            }
            catch (Exception ex)
            {
                return (false, $"Internal server error: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message, object? Data)> GetCustomerByIdAsync(int id, int? requestingAccountId = null, string? role = null)
        {
            try
            {
                var baseUrl = GetBaseUrl();
                var accountPath = _config["ImageSettings:AccountPath"];

                var customer = await _context.Customers
                    .Include(c => c.Account)
                    .Where(c => c.CustomerId == id)
                    .Select(c => new
                    {
                        c.CustomerId,
                        c.FullName,
                        c.Address,
                        c.Gender,
                        BirthDate = c.BirthDate.HasValue
                            ? c.BirthDate.Value.ToString("dd/MM/yyyy")
                            : null,
                        c.Phone,
                        Email = c.Account != null ? c.Account.Email : null,
                        IsActive = c.Account != null ? (bool?)c.Account.IsActive : null,
                        c.Point,
                        ImageUrl = c.Account != null
                            ? $"{baseUrl}{accountPath}{c.Account.Avatar}"
                            : null
                    })
                    .FirstOrDefaultAsync();

                if (customer == null)
                    return (false, "Customer not found.", null);

                // A customer may only view their own profile
                if (role == "Customer")
                {
                    var customerOfUser = await _context.Customers
                        .FirstOrDefaultAsync(c => c.AccountId == requestingAccountId);

                    if (customerOfUser == null || customerOfUser.CustomerId != id)
                        return (false, "You are not authorized to access this customer's information.", null);
                }

                return (true, "Success", customer);
            }
            catch (Exception ex)
            {
                return (false, $"Internal server error: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message, object? Data)> GetCustomerByAccountIdAsync(int accountId)
        {
            try
            {
                var customer = await _context.Customers
                    .Include(c => c.Account)
                    .FirstOrDefaultAsync(c => c.AccountId == accountId);

                if (customer == null)
                    return (false, "Customer not found", null);

                return (true, "Success", MapCustomerToDto(customer));
            }
            catch (Exception ex)
            {
                return (false, $"Internal server error: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message, object? Data)> SearchByPhoneAsync(string phone)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(phone))
                    return (false, "Phone number is required.", null);

                var customers = await _context.Customers
                    .Include(c => c.Account)
                    .Where(c => c.Phone.Contains(phone))
                    .ToListAsync();

                if (!customers.Any())
                    return (false, "No customers found with this phone number.", null);

                return (true, "Success", customers.Select(MapCustomerToDto));
            }
            catch (Exception ex)
            {
                return (false, $"Internal server error: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message)> UpdateCustomerAsync(int id, CustomerDto dto)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(id);
                if (customer == null)
                    return (false, "Customer not found.");

                customer.FullName = dto.FullName;
                customer.Address = dto.Address;
                customer.Phone = dto.PhoneNumber;

                var account = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == customer.AccountId);
                if (account != null)
                {
                    if (await _context.Accounts.AnyAsync(a => a.Email == dto.Email && a.AccountId != account.AccountId))
                        return (false, "Email already exists");
                    if (await _context.Customers.AnyAsync(c => c.Phone == dto.PhoneNumber && c.CustomerId != customer.CustomerId))
                        return (false, "Phone number already exists");

                    account.Email = dto.Email;
                    account.IsActive = dto.IsActive;
                }

                await _context.SaveChangesAsync();
                return (true, "Customer updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Internal server error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateProfileAsync(int accountId, CustomerProfileDto dto)
        {
            try
            {
                var account = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);
                if (account == null)
                    return (false, "Account not found.");

                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.AccountId == account.AccountId);
                if (customer == null)
                    return (false, "Customer not found.");

                if (await _context.Accounts.AnyAsync(a => a.Email == dto.Email && a.AccountId != account.AccountId))
                    return (false, "Email already exists");
                if (await _context.Customers.AnyAsync(c => c.Phone == dto.PhoneNumber && c.CustomerId != customer.CustomerId))
                    return (false, "Phone number already exists");

                customer.FullName = dto.FullName;
                customer.Phone = dto.PhoneNumber;
                customer.Address = dto.Address;
                customer.BirthDate = dto.BirthDate;
                customer.Gender = dto.Gender;
                account.Email = dto.Email;

                if (dto.Avatar != null)
                {
                    if (!ImageHelper.IsImageFile(dto.Avatar))
                        return (false, "Please upload a valid image file.");

                    var folder = GetFolder();
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    if (!string.IsNullOrEmpty(account.Avatar) && account.Avatar != "default-avatar.jpg")
                        ImageHelper.DeleteFileIfExists(folder, account.Avatar);

                    var avatarFile = $"{Guid.NewGuid()}{Path.GetExtension(dto.Avatar.FileName)}";
                    using (var fs = new FileStream(Path.Combine(folder, avatarFile), FileMode.Create))
                    {
                        await dto.Avatar.CopyToAsync(fs);
                    }

                    account.Avatar = avatarFile;
                }

                await _context.SaveChangesAsync();
                return (true, "Customer updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Internal server error: {ex.Message}");
            }
        }
    }
}
