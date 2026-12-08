using Autofac;
using Serilog;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using OTP.Data;
using OTP.Forms;
using OTP.Repositories;
using OTP.Repositories.Implementations;
using System;
using System.Windows.Forms;

namespace OTP
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                Log.Logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(configuration)
                    .CreateLogger();

                using (var container = CreateContainer())
                {
                    var mainForm = container.Resolve<MainForm>();
                    Application.Run(mainForm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Критическая ошибка при запуске:\n" + ex.ToString(),
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (Log.Logger != null)
                {
                    Log.Fatal(ex, "Программа упала при запуске");
                }
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static IContainer CreateContainer()
        {
            var builder = new ContainerBuilder();

            // Внедряем сам логгер Serilog в Autofac
            builder.RegisterInstance(Log.Logger).As<Serilog.ILogger>();

            // Репозитории
            builder.RegisterType<DoctorRepository>().As<IDoctorRepository>().InstancePerDependency();
            builder.RegisterType<PatientRepository>().As<IPatientRepository>().InstancePerDependency();
            builder.RegisterType<DiagnosisRepository>().As<IDiagnosisRepository>().InstancePerDependency();
            builder.RegisterType<SpecializationRepository>().As<ISpecializationRepository>().InstancePerDependency();
            builder.RegisterType<AppointmentRepository>().As<IAppointmentRepository>().InstancePerDependency();
            builder.RegisterType<DoctorSpecializationRepository>().As<IDoctorSpecializationRepository>().InstancePerDependency();

            // Формы
            builder.RegisterType<MainForm>().AsSelf();
            builder.RegisterType<DoctorsListForm>().AsSelf();
            builder.RegisterType<DoctorEditForm>().AsSelf();
            builder.RegisterType<PatientsListForm>().AsSelf();
            builder.RegisterType<PatientEditForm>().AsSelf();
            builder.RegisterType<DiagnosesListForm>().AsSelf();
            builder.RegisterType<DiagnosisEditForm>().AsSelf();
            builder.RegisterType<SpecializationsListForm>().AsSelf();
            builder.RegisterType<SpecializationEditForm>().AsSelf();
            builder.RegisterType<AppointmentsListForm>().AsSelf();
            builder.RegisterType<AppointmentCreateForm>().AsSelf();

            // DataContext
            builder.Register(c =>
            {
                var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=PolyclinicDb;Username=postgres;Password=Maxim2007");

                return new DataContext(optionsBuilder.Options);
            }).AsSelf().InstancePerDependency();

            return builder.Build();
        }
    }
}