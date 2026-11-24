using System;
using System.Windows.Forms;
using OTP.Entities;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class DoctorEditForm : Form
    {
        private readonly IDoctorRepository _doctorRepository;
        private Doctor? _doctorToEdit;

        public DoctorEditForm(IDoctorRepository doctorRepository)
            : this()
        {
            _doctorRepository = doctorRepository ?? throw new ArgumentNullException(nameof(doctorRepository));
        }

        // Только для дизайнера Visual Studio.
        public DoctorEditForm()
        {
            InitializeComponent();
        }

        public void InitializeForEdit(Doctor doctor)
        {
            if (doctor == null) throw new ArgumentNullException(nameof(doctor));

            _doctorToEdit = doctor;
            txtFullName.Text = doctor.FullName;
            txtPhone.Text = doctor.Phone;
            Text = "Редактирование врача";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                    throw new ArgumentException("Введите ФИО врача.");

                string fullName = txtFullName.Text.Trim();
                string phone = txtPhone.Text.Trim();

                if (_doctorToEdit == null)
                {
                    _doctorRepository.CreateDoctor(Doctor.CreateEntity(0, fullName, phone));
                }
                else
                {
                    _doctorRepository.UpdateDoctor(Doctor.CreateEntity(_doctorToEdit.Id, fullName, phone));
                }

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