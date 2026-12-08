using Microsoft.EntityFrameworkCore;
using OTP.Data;
using OTP.Entities;
using OTP.Repositories;
using Serilog;
using System.Collections.Generic;
using System.Linq;

namespace OTP.Repositories.Implementations
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public AppointmentRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Appointment> ReadAppointments() => _context.Appointments.ToList();

        public void CreateAppointment(Appointment appointment)
        {
            _logger.Information("Создание приёма: {@Appointment}", appointment);

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            _logger.Information("Приём успешно создан с ID: {AppointmentId}", appointment.Id);
        }
    }
}