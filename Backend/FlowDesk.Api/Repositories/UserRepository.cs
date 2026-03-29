using FlowDesk.Api.Data;
using FlowDesk.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlowDesk.Api.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id) =>
        db.Users.FindAsync(id).AsTask();

    public Task<User?> GetByEmailAsync(string email) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());

    public Task<List<User>> GetAllAsync() =>
        db.Users.OrderBy(u => u.Name).ToListAsync();

    public Task<bool> ExistsAsync(Guid id) =>
        db.Users.AnyAsync(u => u.Id == id);

    public Task<bool> EmailExistsAsync(string email) =>
        db.Users.AnyAsync(u => u.Email == email.ToLower());

    public async Task AddAsync(User user)
    {
        await db.Users.AddAsync(user);
    }

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
