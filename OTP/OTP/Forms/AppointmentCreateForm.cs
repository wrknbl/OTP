using System;
using System.Linq;
using System.Windows.Forms;
using OTP.Entities;
using OTP.Entities.Enums;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class AppointmentCreateForm : Form
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IDiagnosisRepository _diagnosisRepository;

        public AppointmentCreateForm(
            IAppointmentRepository appointmentRepository,
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository,
            IDiagnosisRepository diagnosisRepository)
            : this()
        {
            _appointmentRepository = appointmentRepository ?? throw new ArgumentNullException(nameof(appointmentRepository));
            _patientRepository = patientRepository ?? throw new ArgumentNullException(nameof(patientRepository));
            _doctorRepository = doctorRepository ?? throw new ArgumentNullException(nameof(doctorRepository));
            _diagnosisRepository = diagnosisRepository ?? throw new ArgumentNullException(nameof(diagnosisRepository));
        }

        // Только для дизайнера Visual Studio.
        public AppointmentCreateForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadData();
        }

        private void LoadData()
        {
            cmbPatient.DataSource = _patientRepository.ReadPatients().ToList();
            cmbPatient.DisplayMember = nameof(Patient.FullName);
            cmbPatient.ValueMember = nameof(Patient.Id);

            cmbDoctor.DataSource = _doctorRepository.ReadDoctors().ToList();
            cmbDoctor.DisplayMember = nameof(Doctor.FullName);
            cmbDoctor.ValueMember = nameof(Doctor.Id);

            cmbDiagnosis.DataSource = _diagnosisRepository.ReadDiagnoses().ToList();
            cmbDiagnosis.DisplayMember = nameof(Diagnosis.Name);
            cmbDiagnosis.ValueMember = nameof(Diagnosis.Id);

            cmbResult.DataSource = Enum.GetValues(typeof(AppointmentResult));

            checkedServices.Items.Clear();
            foreach (AppointmentServices s in Enum.GetValues(typeof(AppointmentServices)))
            {
                if (s != AppointmentServices.None)
                    checkedServices.Items.Add(s);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPatient.SelectedItem == null)
                    throw new ArgumentException("Выберите пациента.");
                if (cmbDoctor.SelectedItem == null)
                    throw new ArgumentException("Выберите врача.");
                if (cmbDiagnosis.SelectedItem == null)
                    throw new ArgumentException("Выберите диагноз.");
                if (cmbResult.SelectedItem == null)
                    throw new ArgumentException("Выберите результат.");

                var patient = (Patient)cmbPatient.SelectedItem;
                var doctor = (Doctor)cmbDoctor.SelectedItem;
                var diagnosis = (Diagnosis)cmbDiagnosis.SelectedItem;
                var result = (AppointmentResult)cmbResult.SelectedItem;

                var services = AppointmentServices.None;
                foreach (AppointmentServices s in checkedServices.CheckedItems)
                    services |= s;

                var appointment = Appointment.CreateOperation(
                    0, patient.Id, doctor.Id, diagnosis.Id, result, services);

                _appointmentRepository.CreateAppointment(appointment);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}