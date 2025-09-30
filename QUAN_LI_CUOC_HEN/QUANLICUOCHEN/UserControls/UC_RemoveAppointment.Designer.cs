namespace QUANLICUOCHEN.UserControls
{
    partial class UC_RemoveAppointment
    {
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblStartTime = new System.Windows.Forms.Label();
            this.lblEndTime = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            
            this.lblDoctorValue = new System.Windows.Forms.Label();
            this.lblPatientValue = new System.Windows.Forms.Label();
            this.lblStartTimeValue = new System.Windows.Forms.Label();
            this.lblEndTimeValue = new System.Windows.Forms.Label();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.lblNotesValue = new System.Windows.Forms.Label();
            
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            
            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "XÓA CUỘC HẸN";
            
            // DataGridView
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Location = new System.Drawing.Point(20, 70);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.Size = new System.Drawing.Size(1120, 250);
            this.dgvAppointments.TabIndex = 1;
            this.dgvAppointments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellClick);
            
            // GroupBox
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnRemove);
            this.groupBox1.Controls.Add(this.lblNotesValue);
            this.groupBox1.Controls.Add(this.lblStatusValue);
            this.groupBox1.Controls.Add(this.lblEndTimeValue);
            this.groupBox1.Controls.Add(this.lblStartTimeValue);
            this.groupBox1.Controls.Add(this.lblPatientValue);
            this.groupBox1.Controls.Add(this.lblDoctorValue);
            this.groupBox1.Controls.Add(this.txtID);
            this.groupBox1.Controls.Add(this.lblNotes);
            this.groupBox1.Controls.Add(this.lblStatus);
            this.groupBox1.Controls.Add(this.lblEndTime);
            this.groupBox1.Controls.Add(this.lblStartTime);
            this.groupBox1.Controls.Add(this.lblPatient);
            this.groupBox1.Controls.Add(this.lblDoctor);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.groupBox1.Location = new System.Drawing.Point(20, 340);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1120, 240);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin cuộc hẹn";
            
            // Labels
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Location = new System.Drawing.Point(20, 40);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(82, 20);
            this.lblDoctor.TabIndex = 0;
            this.lblDoctor.Text = "Bác sĩ:";
            
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(20, 70);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(95, 20);
            this.lblPatient.TabIndex = 1;
            this.lblPatient.Text = "Bệnh nhân:";
            
            this.lblStartTime.AutoSize = true;
            this.lblStartTime.Location = new System.Drawing.Point(20, 100);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Size = new System.Drawing.Size(149, 20);
            this.lblStartTime.Text = "Thời gian bắt đầu:";
            
            this.lblEndTime.AutoSize = true;
            this.lblEndTime.Location = new System.Drawing.Point(300, 100);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.Size = new System.Drawing.Size(146, 20);
            this.lblEndTime.TabIndex = 3;
            this.lblEndTime.Text = "Thời gian kết thúc:";
            
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(300, 40);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(83, 20);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Trạng thái:";
            
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(20, 130);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(73, 20);
            this.lblNotes.TabIndex = 5;
            this.lblNotes.Text = "Ghi chú:";
            
            // Value Labels
            this.lblDoctorValue.AutoSize = true;
            this.lblDoctorValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoctorValue.ForeColor = System.Drawing.Color.Blue;
            this.lblDoctorValue.Location = new System.Drawing.Point(120, 40);
            this.lblDoctorValue.Name = "lblDoctorValue";
            this.lblDoctorValue.Size = new System.Drawing.Size(0, 20);
            this.lblDoctorValue.TabIndex = 6;
            
            this.lblPatientValue.AutoSize = true;
            this.lblPatientValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblPatientValue.ForeColor = System.Drawing.Color.Blue;
            this.lblPatientValue.Location = new System.Drawing.Point(120, 70);
            this.lblPatientValue.Name = "lblPatientValue";
            this.lblPatientValue.Size = new System.Drawing.Size(0, 20);
            this.lblPatientValue.TabIndex = 7;
            
            this.lblStartTimeValue.AutoSize = true;
            this.lblStartTimeValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblStartTimeValue.ForeColor = System.Drawing.Color.Blue;
            this.lblStartTimeValue.Location = new System.Drawing.Point(180, 100);
            this.lblStartTimeValue.Name = "lblStartTimeValue";
            this.lblStartTimeValue.Size = new System.Drawing.Size(0, 20);
            this.lblStartTimeValue.TabIndex = 8;
            
            this.lblEndTimeValue.AutoSize = true;
            this.lblEndTimeValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblEndTimeValue.ForeColor = System.Drawing.Color.Blue;
            this.lblEndTimeValue.Location = new System.Drawing.Point(460, 100);
            this.lblEndTimeValue.Name = "lblEndTimeValue";
            this.lblEndTimeValue.Size = new System.Drawing.Size(0, 20);
            this.lblEndTimeValue.TabIndex = 9;
            
            this.lblStatusValue.AutoSize = true;
            this.lblStatusValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusValue.ForeColor = System.Drawing.Color.Red;
            this.lblStatusValue.Location = new System.Drawing.Point(390, 40);
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.Size = new System.Drawing.Size(0, 20);
            this.lblStatusValue.TabIndex = 10;
            
            this.lblNotesValue.AutoSize = true;
            this.lblNotesValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblNotesValue.ForeColor = System.Drawing.Color.Blue;
            this.lblNotesValue.Location = new System.Drawing.Point(120, 130);
            this.lblNotesValue.Name = "lblNotesValue";
            this.lblNotesValue.Size = new System.Drawing.Size(0, 20);
            this.lblNotesValue.TabIndex = 11;
            
            // Controls
            this.txtID.Location = new System.Drawing.Point(120, 37);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(150, 26);
            this.txtID.TabIndex = 12;
            
            this.btnRemove.BackColor = System.Drawing.Color.Red;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(750, 37);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(120, 40);
            this.btnRemove.TabIndex = 13;
            this.btnRemove.Text = "Xóa cuộc hẹn";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(750, 90);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 40);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Làm mới";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.ClearForm);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            
            // Main UserControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvAppointments);
            this.Controls.Add(this.lblTitle);
            this.Name = "UC_RemoveAppointment";
            this.Size = new System.Drawing.Size(1160, 600);
            this.Load += new System.EventHandler(this.UC_RemoveAppointment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblDoctorValue;
        private System.Windows.Forms.Label lblPatientValue;
        private System.Windows.Forms.Label lblStartTimeValue;
        private System.Windows.Forms.Label lblEndTimeValue;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Label lblNotesValue;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnClear;
    }
}
