using System.Collections.Generic;
using System.Linq;
using OTP.Data;
using OTP.Entities;
using OTP.Repositories;
using Serilog;

namespace OTP.Repositories.Implementations
{
    public class SpecializationRepository : ISpecializationRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public SpecializationRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Specialization> ReadSpecializations() => _context.Specializations.ToList();

        public Specialization ReadSpecializationById(int id) => _context.Specializations.Find(id)!;

        public void CreateSpecialization(Specialization specialization)
        {
            _logger.Information("Создание специализации: {@Specialization}", specialization);

            _context.Specializations.Add(specialization);
            _context.SaveChanges();

            _logger.Information("Специализация успешно создана с ID: {SpecializationId}", specialization.Id);
        }

        public void UpdateSpecialization(Specialization specialization)
        {
            _logger.Information("Обновление специализации: {@Specialization}", specialization);

            _context.Specializations.Update(specialization);
            _context.SaveChanges();

            _logger.Information("Специализация с ID: {SpecializationId} успешно обновлена", specialization.Id);
        }

        public void DeleteSpecialization(int id)
        {
            _logger.Information("Попытка удаления специализации с ID: {SpecializationId}", id);

            var specialization = _context.Specializations.Find(id);
            if (specialization != null)
            {
                _context.Specializations.Remove(specialization);
                _context.SaveChanges();
                _logger.Information("Специализация с ID: {SpecializationId} успешно удалена", id);
            }
            else
            {
                _logger.Warning("Специализация с ID: {SpecializationId} не найдена для удаления", id);
            }
        }
    }
}