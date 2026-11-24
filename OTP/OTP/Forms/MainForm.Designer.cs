namespace OTP.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuDirectories;
        private System.Windows.Forms.ToolStripMenuItem menuDoctors;
        private System.Windows.Forms.ToolStripMenuItem menuPatients;
        private System.Windows.Forms.ToolStripMenuItem menuDiagnoses;
        private System.Windows.Forms.ToolStripMenuItem menuSpecializations;
        private System.Windows.Forms.ToolStripMenuItem menuOperations;
        private System.Windows.Forms.ToolStripMenuItem menuAppointments;
        private System.Windows.Forms.ToolStripMenuItem menuReports;
        private System.Windows.Forms.Label lblWelcome;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuDirectories = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDoctors = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDiagnoses = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSpecializations = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOperations = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAppointments = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();

            // menuStrip
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuDirectories,
                this.menuOperations,
                this.menuReports});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(450, 24);
            this.menuStrip.TabIndex = 0;

            // menuDirectories
            this.menuDirectories.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuDoctors,
                this.menuPatients,
                this.menuDiagnoses,
                this.menuSpecializations});
            this.menuDirectories.Name = "menuDirectories";
            this.menuDirectories.Size = new System.Drawing.Size(94, 20);
            this.menuDirectories.Text = "Справочники";

            // menuDoctors
            this.menuDoctors.Name = "menuDoctors";
            this.menuDoctors.Size = new System.Drawing.Size(160, 22);
            this.menuDoctors.Text = "Врачи";
            this.menuDoctors.Click += new System.EventHandler(this.menuDoctors_Click);

            // menuPatients
            this.menuPatients.Name = "menuPatients";
            this.menuPatients.Size = new System.Drawing.Size(160, 22);
            this.menuPatients.Text = "Пациенты";
            this.menuPatients.Click += new System.EventHandler(this.menuPatients_Click);

            // menuDiagnoses
            this.menuDiagnoses.Name = "menuDiagnoses";
            this.menuDiagnoses.Size = new System.Drawing.Size(160, 22);
            this.menuDiagnoses.Text = "Диагнозы";
            this.menuDiagnoses.Click += new System.EventHandler(this.menuDiagnoses_Click);

            // menuSpecializations
            this.menuSpecializations.Name = "menuSpecializations";
            this.menuSpecializations.Size = new System.Drawing.Size(160, 22);
            this.menuSpecializations.Text = "Специализации";
            this.menuSpecializations.Click += new System.EventHandler(this.menuSpecializations_Click);

            // menuOperations
            this.menuOperations.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuAppointments});
            this.menuOperations.Name = "menuOperations";
            this.menuOperations.Size = new System.Drawing.Size(77, 20);
            this.menuOperations.Text = "Операции";

            // menuAppointments
            this.menuAppointments.Name = "menuAppointments";
            this.menuAppointments.Size = new System.Drawing.Size(120, 22);
            this.menuAppointments.Text = "Приёмы";
            this.menuAppointments.Click += new System.EventHandler(this.menuAppointments_Click);

            // menuReports
            this.menuReports.Name = "menuReports";
            this.menuReports.Size = new System.Drawing.Size(61, 20);
            this.menuReports.Text = "Отчеты";

            // lblWelcome
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblWelcome.Location = new System.Drawing.Point(0, 24);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(450, 276);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Добро пожаловать в систему учёта пациентов поликлиники.\r\nВыберите раздел в меню сверху.";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 300);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Поликлиника — Главное меню";

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}