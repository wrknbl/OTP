using System;
using System.Windows.Forms;
using Autofac;
using OTP.Repositories;
using OTP.Repositories.Implementations;
using OTP.Forms;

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
                using (var container = CreateContainer())
                {
                    var mainForm = container.Resolve<MainForm>();
                    Application.Run(mainForm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Критическая ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static IContainer CreateContainer()
        {
            var builder = new ContainerBuilder();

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

            return builder.Build();
        }
    }
}