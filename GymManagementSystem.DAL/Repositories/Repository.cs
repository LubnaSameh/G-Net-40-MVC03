using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Repositories;

public interface IRepository<T>
    where T : class
{
    IQueryable<T> Query();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}

public class Repository<T> : IRepository<T>
    where T : class
{
    private readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _dbSet = context.Set<T>();
    }

    public IQueryable<T> Query() => _dbSet;

    public Task<T?> GetByIdAsync(int id) => _dbSet.FindAsync(id).AsTask();

    public Task AddAsync(T entity) => _dbSet.AddAsync(entity).AsTask();

    public void Update(T entity) => _dbSet.Update(entity);

    public void Remove(T entity) => _dbSet.Remove(entity);
}

public interface IUnitOfWork
{
    IRepository<Member> Members { get; }
    IRepository<Trainer> Trainers { get; }
    IRepository<Plan> Plans { get; }
    IRepository<Category> Categories { get; }
    IRepository<Session> Sessions { get; }
    IRepository<Membership> Memberships { get; }
    IRepository<Booking> Bookings { get; }
    Task<int> CompleteAsync();
}

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Members = new Repository<Member>(context);
        Trainers = new Repository<Trainer>(context);
        Plans = new Repository<Plan>(context);
        Categories = new Repository<Category>(context);
        Sessions = new Repository<Session>(context);
        Memberships = new Repository<Membership>(context);
        Bookings = new Repository<Booking>(context);
    }

    public IRepository<Member> Members { get; }
    public IRepository<Trainer> Trainers { get; }
    public IRepository<Plan> Plans { get; }
    public IRepository<Category> Categories { get; }
    public IRepository<Session> Sessions { get; }
    public IRepository<Membership> Memberships { get; }
    public IRepository<Booking> Bookings { get; }

    public Task<int> CompleteAsync() => _context.SaveChangesAsync();
}
