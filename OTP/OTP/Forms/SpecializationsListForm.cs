using System;
using System.Linq;
using System.Windows.Forms;
using OTP.Entities;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class SpecializationsListForm : Form
    {
        private readonly ISpecializationRepository _repository;
        private readonly Func<SpecializationEditForm> _editFormFactory;

        public SpecializationsListForm(
            ISpecializationRepository repository,
            Func<SpecializationEditForm> editFormFactory)
            : this()
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _editFormFactory = editFormFactory ?? throw new ArgumentNullException(nameof(editFormFactory));
        }

        // Только для дизайнера Visual Studio.
        public SpecializationsListForm()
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
            dataGridView.DataSource = _repository.ReadSpecializations().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = _editFormFactory();
            if (form.ShowDialog(this) == DialogResult.OK)
                LoadList();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0) return;
            if (!(dataGridView.SelectedRows[0].DataBoundItem is Specialization item)) return;

            using var form = _editFormFactory();
            form.InitializeForEdit(item);

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0) return;
            if (!(dataGridView.SelectedRows[0].DataBoundItem is Specialization item)) return;

            var result = MessageBox.Show(
                $"Удалить специализацию \"{item.Name}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _repository.DeleteSpecialization(item.Id);
                LoadList();
            }
        }
    }
}