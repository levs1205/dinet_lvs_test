using Microsoft.EntityFrameworkCore.Storage;
using Dinet.Orders.Domain.Interfaces;
using Dinet.Orders.Infrastructure.Data;

namespace Dinet.Orders.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DinetDbContext _context;
        private IDbContextTransaction? _transaction;
        private IOrderRepository? _orderRepository;
        private IUserRepository? _userRepository;

        public UnitOfWork(DinetDbContext context)
        {
            _context = context;
        }

        public IOrderRepository Orders => _orderRepository ??= new OrderRepository(_context);
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}