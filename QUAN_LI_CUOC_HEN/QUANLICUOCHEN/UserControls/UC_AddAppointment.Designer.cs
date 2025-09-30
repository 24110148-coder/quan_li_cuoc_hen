namespace QUANLICUOCHEN.UserControls
{
    partial class UC_AddAppointment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblStartTime = new System.Windows.Forms.Label();
            this.lblEndTime = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            
            this.cmbDoctor = new System.Windows.Forms.ComboBox();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.txtNotes = new System.Windows.Forms.TextBox();
            
            this.btnAddAppointment = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.gbAppointments = new System.Windows.Forms.GroupBox();
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.gbAppointments.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(298, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THÊM CUỘC HẸN";
            
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblDoctor.Location = new System.Drawing.Point(50, 80);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(82, 20);
            this.lblDoctor.TabIndex = 1;
            this.lblDoctor.Text = "Bác sĩ:";
            
            // 
            // cmbDoctor
            // 
            this.cmbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoctor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cmbDoctor.FormattingEnabled = true;
            this.cmbDoctor.Location = new System.Drawing.Point(150, 77);
            this.cmbDoctor.Name = "cmbDoctor";
            this.cmbDoctor.Size = new System.Drawing.Size(300, 28);
            this.cmbDoctor.TabIndex = 2;
            
            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblPatient.Location = new System.Drawing.Point(50, 120);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(95, 20);
            this.lblPatient.TabIndex = 3;
            this.lblPatient.Text = "Bệnh nhân:";
            
            // 
            // cmbPatient
            // 
            this.cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cmbPatient.FormattingEnabled = true;
            this.cmbPatient.Location = new System.Drawing.Point(150, 117);
            this.cmbPatient.Name = "cmbPatient";
            this.cmbPatient.Size = new System.Drawing.Size(300, 28);
            this.cmbPatient.TabIndex = 4;
            
            // 
            // lblStartTime
            // 
            this.lblStartTime.AutoSize = true;
            this.lblStartTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblStartTime.Location = new System.Drawing.Point(50, 160);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Size = new System.Drawing.Size(149, 20);
            this.lblStartTime.TabIndex = 5;
            this.lblStartTime.Text = "Thời gian bắt đầu:";
            
            // 
            // dtStart
            // 
            this.dtStart.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtStart.Location = new System.Drawing.Point(220, 157);
            this.dtStart.Name = "dtStart";
            this.dtStart.Size = new System.Drawing.Size(230, 26);
            this.dtStart.TabIndex = 6;
            this.dtStart.Value = new System.DateTime(2024, 12, 30, 9, 0, 0);
            
            // 
            // lblEndTime
            // 
            this.lblEndTime.AutoSize = true;
            this.lblEndTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblEndTime.Location = new System.Drawing.Point(50, 200);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.Size = new System.Drawing.Size(146, 20);
            this.lblEndTime.TabIndex = 7;
            this.lblEndTime.Text = "Thời gian kết thúc:";
            
            // 
            // dtEnd
            // 
            this.dtEnd.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtEnd.Location = new System.Drawing.Point(220, 197);
            this.dtEnd.Name = "dtEnd";
            this.dtEnd.Size = new System.Drawing.Size(230, 26);
            this.dtEnd.TabIndex = 8;
            this.dtEnd.Value = new System.DateTime(2024, 12, 30, 10, 0, 0);
            
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblNotes.Location = new System.Drawing.Point(50, 240);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(73, 20);
            this.lblNotes.TabIndex = 9;
            this.lblNotes.Text = "Ghi chú:";
            
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtNotes.Location = new System.Drawing.Point(150, 237);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(300, 60);
            this.txtNotes.TabIndex = 10;
            
            // 
            // btnAddAppointment
            // 
            this.btnAddAppointment.BackColor = System.Drawing.Color.Green;
            this.btnAddAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAppointment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddAppointment.ForeColor = System.Drawing.Color.White;
            this.btnAddAppointment.Location = new System.Drawing.Point(150, 320);
            this.btnAddAppointment.Name = "btnAddAppointment";
            this.btnAddAppointment.Size = new System.Drawing.Size(140, 40);
            this.btnAddAppointment.TabIndex = 11;
            this.btnAddAppointment.Text = "Thêm cuộc hẹn";
            this.btnAddAppointment.UseVisualStyleBackColor = false;
            this.btnAddAppointment.Click += new System.EventHandler(this.btnAddAppointment_Click);
            
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(310, 320);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(140, 40);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Làm mới";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.ClearForm);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            
            // 
            // gbAppointments
            // 
            this.gbAppointments.Controls.Add(this.dgvAppointments);
            this.gbAppointments.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.gbAppointments.Location = new System.Drawing.Point(500, 60);
            this.gbAppointments.Name = "gbAppointments";
            this.gbAppointments.Size = new System.Drawing.Size(640, 500);
            this.gbAppointments.TabIndex = 13;
            this.gbAppointments.TabStop = false;
            this.gbAppointments.Text = "Danh sách cuộc hẹn";
            
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.Location = new System.Drawing.Point(3, 22);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.Size = new System.Drawing.Size(634, 475);
            this.dgvAppointments.TabIndex = 0;
            
            // 
            // UC_AddAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.gbAppointments);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAddAppointment);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.dtEnd);
            this.Controls.Add(this.lblEndTime);
            this.Controls.Add(this.dtStart);
            this.Controls.Add(this.lblStartTime);
            this.Controls.Add(this.cmbPatient);
            this.Controls.Add(this.lblPatient);
            this.Controls.Add(this.cmbDoctor);
            this.Controls.Add(this.lblDoctor);
            this.Controls.Add(this.lblTitle);
            this.Name = "UC_AddAppointment";
            this.Size = new System.Drawing.Size(1160, 600);
            this.Load += new System.EventHandler(this.UC_AddAppointment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.gbAppointments.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.ComboBox cmbDoctor;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnAddAppointment;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.GroupBox gbAppointments;
    }
}
