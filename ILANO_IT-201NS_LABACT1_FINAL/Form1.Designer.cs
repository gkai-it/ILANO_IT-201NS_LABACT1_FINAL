namespace ILANO_IT_201NS_LABACT1_FINAL
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPlateNumber = new System.Windows.Forms.Label();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.lblHoursParked = new System.Windows.Forms.Label();
            this.nudHoursParked = new System.Windows.Forms.NumericUpDown();
            this.lblParkingSlot = new System.Windows.Forms.Label();
            this.nudParkingSlot = new System.Windows.Forms.NumericUpDown();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblVehicleInfo = new System.Windows.Forms.Label();
            this.txtVehicleInfo = new System.Windows.Forms.TextBox();
            this.lblParkingDuration = new System.Windows.Forms.Label();
            this.txtParkingDuration = new System.Windows.Forms.TextBox();
            this.lblParkingFee = new System.Windows.Forms.Label();
            this.txtParkingFee = new System.Windows.Forms.TextBox();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudHoursParked)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParkingSlot)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(200, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Parking Management System";

            // lblPlateNumber
            this.lblPlateNumber.AutoSize = true;
            this.lblPlateNumber.Location = new System.Drawing.Point(20, 50);
            this.lblPlateNumber.Name = "lblPlateNumber";
            this.lblPlateNumber.Size = new System.Drawing.Size(80, 13);
            this.lblPlateNumber.TabIndex = 1;
            this.lblPlateNumber.Text = "Plate Number:";

            // txtPlateNumber
            this.txtPlateNumber.Location = new System.Drawing.Point(150, 47);
            this.txtPlateNumber.Name = "txtPlateNumber";
            this.txtPlateNumber.Size = new System.Drawing.Size(150, 20);
            this.txtPlateNumber.TabIndex = 2;

            // lblVehicleType
            this.lblVehicleType.AutoSize = true;
            this.lblVehicleType.Location = new System.Drawing.Point(20, 80);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(78, 13);
            this.lblVehicleType.TabIndex = 3;
            this.lblVehicleType.Text = "Vehicle Type:";

            // cmbVehicleType
            this.cmbVehicleType.FormattingEnabled = true;
            this.cmbVehicleType.Items.AddRange(new object[] {
            "Car",
            "Motorcycle",
            "Van"});
            this.cmbVehicleType.Location = new System.Drawing.Point(150, 77);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(150, 21);
            this.cmbVehicleType.TabIndex = 4;

            // lblHoursParked
            this.lblHoursParked.AutoSize = true;
            this.lblHoursParked.Location = new System.Drawing.Point(20, 110);
            this.lblHoursParked.Name = "lblHoursParked";
            this.lblHoursParked.Size = new System.Drawing.Size(80, 13);
            this.lblHoursParked.TabIndex = 5;
            this.lblHoursParked.Text = "Hours Parked:";

            // nudHoursParked
            this.nudHoursParked.Location = new System.Drawing.Point(150, 107);
            this.nudHoursParked.Name = "nudHoursParked";
            this.nudHoursParked.Size = new System.Drawing.Size(150, 20);
            this.nudHoursParked.TabIndex = 6;
            this.nudHoursParked.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblParkingSlot
            this.lblParkingSlot.AutoSize = true;
            this.lblParkingSlot.Location = new System.Drawing.Point(20, 140);
            this.lblParkingSlot.Name = "lblParkingSlot";
            this.lblParkingSlot.Size = new System.Drawing.Size(86, 13);
            this.lblParkingSlot.TabIndex = 7;
            this.lblParkingSlot.Text = "Parking Slot #:";

            // nudParkingSlot
            this.nudParkingSlot.Location = new System.Drawing.Point(150, 137);
            this.nudParkingSlot.Name = "nudParkingSlot";
            this.nudParkingSlot.Size = new System.Drawing.Size(150, 20);
            this.nudParkingSlot.TabIndex = 8;
            this.nudParkingSlot.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // btnCalculate
            this.btnCalculate.BackColor = System.Drawing.Color.Green;
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(150, 170);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(70, 30);
            this.btnCalculate.TabIndex = 9;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.Red;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(230, 170);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(70, 30);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblVehicleInfo
            this.lblVehicleInfo.AutoSize = true;
            this.lblVehicleInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblVehicleInfo.Location = new System.Drawing.Point(20, 220);
            this.lblVehicleInfo.Name = "lblVehicleInfo";
            this.lblVehicleInfo.Size = new System.Drawing.Size(120, 17);
            this.lblVehicleInfo.TabIndex = 11;
            this.lblVehicleInfo.Text = "Vehicle Information:";

            // txtVehicleInfo
            this.txtVehicleInfo.Location = new System.Drawing.Point(20, 240);
            this.txtVehicleInfo.Multiline = true;
            this.txtVehicleInfo.Name = "txtVehicleInfo";
            this.txtVehicleInfo.ReadOnly = true;
            this.txtVehicleInfo.Size = new System.Drawing.Size(350, 60);
            this.txtVehicleInfo.TabIndex = 12;

            // lblParkingDuration
            this.lblParkingDuration.AutoSize = true;
            this.lblParkingDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblParkingDuration.Location = new System.Drawing.Point(20, 310);
            this.lblParkingDuration.Name = "lblParkingDuration";
            this.lblParkingDuration.Size = new System.Drawing.Size(130, 17);
            this.lblParkingDuration.TabIndex = 13;
            this.lblParkingDuration.Text = "Parking Duration:";

            // txtParkingDuration
            this.txtParkingDuration.Location = new System.Drawing.Point(20, 330);
            this.txtParkingDuration.Name = "txtParkingDuration";
            this.txtParkingDuration.ReadOnly = true;
            this.txtParkingDuration.Size = new System.Drawing.Size(350, 20);
            this.txtParkingDuration.TabIndex = 14;

            // lblParkingFee
            this.lblParkingFee.AutoSize = true;
            this.lblParkingFee.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblParkingFee.Location = new System.Drawing.Point(20, 360);
            this.lblParkingFee.Name = "lblParkingFee";
            this.lblParkingFee.Size = new System.Drawing.Size(100, 17);
            this.lblParkingFee.TabIndex = 15;
            this.lblParkingFee.Text = "Parking Fee:";

            // txtParkingFee
            this.txtParkingFee.Location = new System.Drawing.Point(20, 380);
            this.txtParkingFee.Name = "txtParkingFee";
            this.txtParkingFee.ReadOnly = true;
            this.txtParkingFee.Size = new System.Drawing.Size(350, 20);
            this.txtParkingFee.TabIndex = 16;

            // lblTotalAmount
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.Location = new System.Drawing.Point(20, 410);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(130, 17);
            this.lblTotalAmount.TabIndex = 17;
            this.lblTotalAmount.Text = "Total Amount to Pay:";

            // txtTotalAmount
            this.txtTotalAmount.Location = new System.Drawing.Point(20, 430);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(350, 20);
            this.txtTotalAmount.TabIndex = 18;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 470);
            this.Controls.Add(this.txtTotalAmount);
            this.Controls.Add(this.lblTotalAmount);
            this.Controls.Add(this.txtParkingFee);
            this.Controls.Add(this.lblParkingFee);
            this.Controls.Add(this.txtParkingDuration);
            this.Controls.Add(this.lblParkingDuration);
            this.Controls.Add(this.txtVehicleInfo);
            this.Controls.Add(this.lblVehicleInfo);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.nudParkingSlot);
            this.Controls.Add(this.lblParkingSlot);
            this.Controls.Add(this.nudHoursParked);
            this.Controls.Add(this.lblHoursParked);
            this.Controls.Add(this.cmbVehicleType);
            this.Controls.Add(this.lblVehicleType);
            this.Controls.Add(this.txtPlateNumber);
            this.Controls.Add(this.lblPlateNumber);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Parking Management System";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.nudHoursParked)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParkingSlot)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPlateNumber;
        private System.Windows.Forms.TextBox txtPlateNumber;
        private System.Windows.Forms.Label lblVehicleType;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.Label lblHoursParked;
        private System.Windows.Forms.NumericUpDown nudHoursParked;
        private System.Windows.Forms.Label lblParkingSlot;
        private System.Windows.Forms.NumericUpDown nudParkingSlot;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblVehicleInfo;
        private System.Windows.Forms.TextBox txtVehicleInfo;
        private System.Windows.Forms.Label lblParkingDuration;
        private System.Windows.Forms.TextBox txtParkingDuration;
        private System.Windows.Forms.Label lblParkingFee;
        private System.Windows.Forms.TextBox txtParkingFee;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtTotalAmount;
    }
}

