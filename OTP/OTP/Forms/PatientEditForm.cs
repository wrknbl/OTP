using System;
using System.Linq;
using System.Windows.Forms;
using OTP.Entities;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class PatientEditForm : Form
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IDoctorRepository _doctorRepository;
        private Patient? _patientToEdit;

        public PatientEditForm(
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository)
            : this()
        {
            _patientRepository = patientRepository ?? throw new ArgumentNullException(nameof(patientRepository));
            _doctorRepository = doctorRepository ?? throw new ArgumentNullException(nameof(doctorRepository));
        }

        // Только для дизайнера Visual Studio.
        public PatientEditForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadDoctors();
        }

        private void LoadDoctors()
        {
            cmbDoctor.DataSource = _doctorRepository.ReadDoctors().ToList();
            cmbDoctor.DisplayMember = nameof(Doctor.FullName);
            cmbDoctor.ValueMember = nameof(Doctor.Id);

            // ВАЖНО: применяем выбранного врача ТОЛЬКО после загрузки DataSource,
            // иначе SelectedValue сбросится в null.
            if (_patientToEdit != null)
                cmbDoctor.SelectedValue = _patientToEdit.DoctorId;
        }

        public void InitializeForEdit(Patient patient)
        {
            if (patient == null) throw new ArgumentNullException(nameof(patient));

            _patientToEdit = patient;
            txtFullName.Text = patient.FullName;
            txtPhone.Text = patient.Phone;
            // SelectedValue ставим в LoadDoctors(), здесь combo ещё пустой.
            Text = "Редактирование пациента";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                    throw new ArgumentException("Введите ФИО.");
                if (cmbDoctor.SelectedValue == null)
                    throw new ArgumentException("Выберите врача.");

                int doctorId = (int)cmbDoctor.SelectedValue;
                string fullName = txtFullName.Text.Trim();
                string phone = txtPhone.Text.Trim();

                if (_patientToEdit == null)
                    _patientRepository.CreatePatient(Patient.CreateEntity(0, fullName, phone, doctorId));
                else
                    _patientRepository.UpdatePatient(Patient.CreateEntity(_patientToEdit.Id, fullName, phone, doctorId));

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