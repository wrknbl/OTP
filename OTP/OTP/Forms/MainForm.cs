using System;
using System.Windows.Forms;

namespace OTP.Forms
{
    public partial class MainForm : Form
    {
        private readonly Func<DoctorsListForm> _doctorsList;
        private readonly Func<PatientsListForm> _patientsList;
        private readonly Func<DiagnosesListForm> _diagnosesList;
        private readonly Func<SpecializationsListForm> _specializationsList;
        private readonly Func<AppointmentsListForm> _appointmentsList;

        public MainForm(
            Func<DoctorsListForm> doctorsList,
            Func<PatientsListForm> patientsList,
            Func<DiagnosesListForm> diagnosesList,
            Func<SpecializationsListForm> specializationsList,
            Func<AppointmentsListForm> appointmentsList)
            : this()
        {
            _doctorsList = doctorsList ?? throw new ArgumentNullException(nameof(doctorsList));
            _patientsList = patientsList ?? throw new ArgumentNullException(nameof(patientsList));
            _diagnosesList = diagnosesList ?? throw new ArgumentNullException(nameof(diagnosesList));
            _specializationsList = specializationsList ?? throw new ArgumentNullException(nameof(specializationsList));
            _appointmentsList = appointmentsList ?? throw new ArgumentNullException(nameof(appointmentsList));
        }

        // Только для дизайнера Visual Studio.
        public MainForm()
        {
            InitializeComponent();
        }

        private void menuDoctors_Click(object sender, EventArgs e) => Open(_doctorsList);
        private void menuPatients_Click(object sender, EventArgs e) => Open(_patientsList);
        private void menuDiagnoses_Click(object sender, EventArgs e) => Open(_diagnosesList);
        private void menuSpecializations_Click(object sender, EventArgs e) => Open(_specializationsList);
        private void menuAppointments_Click(object sender, EventArgs e) => Open(_appointmentsList);

        private void Open<T>(Func<T> factory) where T : Form
        {
            if (factory == null) return;   // защита от клика в режиме дизайнера

            try
            {
                using var form = factory();
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}