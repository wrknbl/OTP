using System;
using System.Windows.Forms;
using OTP.Entities;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class DiagnosisEditForm : Form
    {
        private readonly IDiagnosisRepository _repository;
        private Diagnosis? _toEdit;

        public DiagnosisEditForm(IDiagnosisRepository repository)
            : this()
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Только для дизайнера Visual Studio.
        public DiagnosisEditForm()
        {
            InitializeComponent();
        }

        public void InitializeForEdit(Diagnosis item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            _toEdit = item;
            txtName.Text = item.Name;
            Text = "Редактирование";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                    throw new ArgumentException("Введите название.");

                string name = txtName.Text.Trim();

                if (_toEdit == null)
                    _repository.CreateDiagnosis(Diagnosis.CreateEntity(0, name));
                else
                    _repository.UpdateDiagnosis(Diagnosis.CreateEntity(_toEdit.Id, name));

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