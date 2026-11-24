using System;
using System.Linq;
using System.Windows.Forms;
using OTP.Entities;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class DoctorsListForm : Form
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly Func<DoctorEditForm> _editFormFactory;

        public DoctorsListForm(
            IDoctorRepository doctorRepository,
            Func<DoctorEditForm> editFormFactory)
            : this()
        {
            _doctorRepository = doctorRepository ?? throw new ArgumentNullException(nameof(doctorRepository));
            _editFormFactory = editFormFactory ?? throw new ArgumentNullException(nameof(editFormFactory));
        }

        // Только для дизайнера Visual Studio.
        public DoctorsListForm()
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
            dataGridView.DataSource = _doctorRepository.ReadDoctors().ToList();
        }

        private void dataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Скрываем Id в таблице (необязательно)
            if (dataGridView.Columns["Id"] != null)
                dataGridView.Columns["Id"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = _editFormFactory();
            if (form.ShowDialog(this) == DialogResult.OK)
                LoadList();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedDoctor(out var doctor)) return;

            using var form = _editFormFactory();
            form.InitializeForEdit(doctor);

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedDoctor(out var doctor)) return;

            if (MessageBox.Show(
                    $"Удалить врача {doctor.FullName}?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _doctorRepository.DeleteDoctor(doctor.Id);
                LoadList();
            }
        }

        private bool TryGetSelectedDoctor(out Doctor doctor)
        {
            doctor = null;
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись в таблице.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            doctor = dataGridView.SelectedRows[0].DataBoundItem as Doctor;
            return doctor != null;
        }
    }
}