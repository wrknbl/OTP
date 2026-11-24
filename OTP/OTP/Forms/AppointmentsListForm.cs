using System;
using System.Linq;
using System.Windows.Forms;
using OTP.Repositories;

namespace OTP.Forms
{
    public partial class AppointmentsListForm : Form
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly Func<AppointmentCreateForm> _createFormFactory;

        public AppointmentsListForm(
            IAppointmentRepository appointmentRepository,
            Func<AppointmentCreateForm> createFormFactory)
            : this()
        {
            _appointmentRepository = appointmentRepository ?? throw new ArgumentNullException(nameof(appointmentRepository));
            _createFormFactory = createFormFactory ?? throw new ArgumentNullException(nameof(createFormFactory));
        }

        // Только для дизайнера Visual Studio.
        public AppointmentsListForm()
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
            dataGridView.DataSource = _appointmentRepository.ReadAppointments().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = _createFormFactory();
            if (form.ShowDialog(this) == DialogResult.OK)
                LoadList();
        }
    }
}