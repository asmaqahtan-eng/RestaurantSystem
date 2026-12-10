using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        // نحمّل الأدوار مع المستخدم لنستخدمها عند توليد التوكن
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Users
            .AnyAsync(u => u.Username == username);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email);
    }

    public async Task AddAsync(User user)
    {
        // هنا نضيف المستخدم إلى الذاكرة فقط، والحفظ الفعلي في SaveChangesAsync
        await _context.Users.AddAsync(user);
    }

    public async Task<Role?> GetRoleByNameAsync(string roleName)
    {
        // نبحث عن الدور باسمه، مثلاً "Employee"
        return await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == roleName);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}