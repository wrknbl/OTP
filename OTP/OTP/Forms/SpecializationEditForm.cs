using System;
using System.Windows.Forms;
using OTP.Entities;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class SpecializationEditForm : Form
    {
        private readonly ISpecializationRepository _repository;
        private Specialization? _toEdit;

        public SpecializationEditForm(ISpecializationRepository repository)
            : this()
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Только для дизайнера Visual Studio.
        public SpecializationEditForm()
        {
            InitializeComponent();
        }

        public void InitializeForEdit(Specialization item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            _toEdit = item;
            txtName.Text = item.Name;
            Text = "Редактирование специализации";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                    throw new ArgumentException("Введите название специализации.");

                if (_toEdit == null)
                {
                    // Режим добавления
                    _repository.CreateSpecialization(Specialization.CreateEntity(0, txtName.Text.Trim()));
                }
                else
                {
                    // Режим редактирования
                    _repository.UpdateSpecialization(Specialization.CreateEntity(_toEdit.Id, txtName.Text.Trim()));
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