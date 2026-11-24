using System;
using System.Linq;
using System.Windows.Forms;
using OTP.Entities;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class PatientsListForm : Form
    {
        private readonly IPatientRepository _patientRepository;
        private readonly Func<PatientEditForm> _editFormFactory;

        public PatientsListForm(
            IPatientRepository patientRepository,
            Func<PatientEditForm> editFormFactory)
            : this()
        {
            _patientRepository = patientRepository ?? throw new ArgumentNullException(nameof(patientRepository));
            _editFormFactory = editFormFactory ?? throw new ArgumentNullException(nameof(editFormFactory));
        }

        // Только для дизайнера Visual Studio.
        public PatientsListForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadList();
        }

        private void LoadList()
        {
            dataGridView.DataSource = null;
            dataGridView.DataSource = _patientRepository.ReadPatients().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = _editFormFactory();
            if (form.ShowDialog(this) == DialogResult.OK)
                LoadList();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedPatient(out var patient)) return;

            using var form = _editFormFactory();
            form.InitializeForEdit(patient);

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedPatient(out var patient)) return;

            if (MessageBox.Show(
                    $"Удалить пациента {patient.FullName}?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _patientRepository.DeletePatient(patient.Id);
                LoadList();
            }
        }

        private bool TryGetSelectedPatient(out Patient patient)
        {
            patient = null;
            if (dataGridView.SelectedRows.Count == 0) return false;

            patient = dataGridView.SelectedRows[0].DataBoundItem as Patient;
            return patient != null;
        }
    }
}