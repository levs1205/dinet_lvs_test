using Microsoft.EntityFrameworkCore;
using Dinet.Orders.Domain.Entities;
using Dinet.Orders.Domain.Interfaces;
using Dinet.Orders.Infrastructure.Data;

namespace Dinet.Orders.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DinetDbContext _context;

        public OrderRepository(DinetDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Details)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.Details)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetByCustomerAsync(string customer)
        {
            return await _context.Orders
                .Include(o => o.Details)
                .Where(o => o.Customer.Contains(customer))
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Orders
                .Include(o => o.Details)
                .Where(o => o.Date.Date >= startDate.Date && o.Date.Date <= endDate.Date)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetByCustomerAndDateAsync(string customer, DateTime date)
        {
            return await _context.Orders
                .Where(o => o.Customer.Equals(customer) && o.Date.Date == date.Date)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Order> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? customer = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var query = _context.Orders.Include(o => o.Details).AsQueryable();

            // Aplicar filtros
            if (!string.IsNullOrWhiteSpace(customer))
            {
                query = query.Where(o => o.Customer.Contains(customer));
            }

            if (startDate.HasValue)
            {
                query = query.Where(o => o.Date.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.Date.Date <= endDate.Value.Date);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<(IEnumerable<Order> Items, int TotalCount)> GetPagedWithoutDetailsAsync(
            int pageNumber,
            int pageSize,
            string? customer = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var query = _context.Orders.AsQueryable(); // Sin Include para evitar cargar detalles

            // Aplicar filtros
            if (!string.IsNullOrWhiteSpace(customer))
            {
                query = query.Where(o => o.Customer.Contains(customer));
            }

            if (startDate.HasValue)
            {
                query = query.Where(o => o.Date.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.Date.Date <= endDate.Value.Date);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Order> AddAsync(Order order)
        {
            _context.Orders.Add(order);
            return order;
        }

        public async Task<Order> UpdateAsync(Order order)
        {
            _context.Orders.Update(order);
            return order;
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Orders.AnyAsync(o => o.Id == id);
        }
    }
}