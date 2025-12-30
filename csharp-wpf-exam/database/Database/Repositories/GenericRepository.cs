using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Database.Entities;
using log4net;
using Microsoft.EntityFrameworkCore;

namespace Database.Repositories
{
    public class GenericRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly ILog _logger;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _logger = LogManager.GetLogger(typeof(T));
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            try
            {
                _logger.Info($"Fetching all {typeof(T).Name} records.");
                return await _context.Set<T>().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error fetching {typeof(T).Name}: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<T> GetByIdAsync(int id)
        {
            try
            {
                _logger.Info($"Fetching {typeof(T).Name} with ID {id}.");
                return await _context.Set<T>().FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error fetching {typeof(T).Name} with ID {id}: {ex.Message}", ex);
                throw;
            }
        }

        public async Task AddAsync(T entity)
        {
            try
            {
                _logger.Info($"Adding new {typeof(T).Name}.");
                await _context.Set<T>().AddAsync(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error adding {typeof(T).Name}: {ex.Message}", ex);
                throw;
            }
        }

        public async Task UpdateAsync(T entity)
        {
            try
            {
                _logger.Info($"Updating {typeof(T).Name}.");
                _context.Set<T>().Update(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error updating {typeof(T).Name}: {ex.Message}", ex);
                throw;
            }
        }

        public async Task DeleteAsync(T entity)
        {
            try
            {
                _logger.Info($"Deleting {typeof(T).Name}.");
                _context.Set<T>().Remove(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error deleting {typeof(T).Name}: {ex.Message}", ex);
                throw;
            }
        }
    }
}
