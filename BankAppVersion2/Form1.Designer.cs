namespace BankAppVersion2
{
    partial class Form1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.labelMonths = new System.Windows.Forms.Label();
            this.numericMonths = new System.Windows.Forms.NumericUpDown();
            this.labelSum = new System.Windows.Forms.Label();
            this.textBoxSum = new System.Windows.Forms.TextBox();
            this.labelRate = new System.Windows.Forms.Label();
            this.textBoxRate = new System.Windows.Forms.TextBox();
            this.buttonCalculate = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.dataGridViewSchedule = new System.Windows.Forms.DataGridView();
            this.labelOverpayment = new System.Windows.Forms.Label();
            this.groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMonths)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSchedule)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxInput
            // 
            this.groupBoxInput.Controls.Add(this.labelMonths);
            this.groupBoxInput.Controls.Add(this.numericMonths);
            this.groupBoxInput.Controls.Add(this.labelSum);
            this.groupBoxInput.Controls.Add(this.textBoxSum);
            this.groupBoxInput.Controls.Add(this.labelRate);
            this.groupBoxInput.Controls.Add(this.textBoxRate);
            this.groupBoxInput.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxInput.Location = new System.Drawing.Point(12, 12);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(260, 160);
            this.groupBoxInput.TabIndex = 0;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = " Параметры кредита ";
            // 
            // labelMonths
            // 
            this.labelMonths.AutoSize = true;
            this.labelMonths.Location = new System.Drawing.Point(15, 115);
            this.labelMonths.Name = "labelMonths";
            this.labelMonths.Size = new System.Drawing.Size(95, 15);
            this.labelMonths.TabIndex = 4;
            this.labelMonths.Text = "Срок (месяцев):";
            // 
            // numericMonths
            // 
            this.numericMonths.Location = new System.Drawing.Point(120, 113);
            this.numericMonths.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericMonths.Name = "numericMonths";
            this.numericMonths.Size = new System.Drawing.Size(120, 23);
            this.numericMonths.TabIndex = 5;
            this.numericMonths.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // labelSum
            // 
            this.labelSum.AutoSize = true;
            this.labelSum.Location = new System.Drawing.Point(15, 30);
            this.labelSum.Name = "labelSum";
            this.labelSum.Size = new System.Drawing.Size(98, 15);
            this.labelSum.TabIndex = 0;
            this.labelSum.Text = "Сумма (SumVal):";
            // 
            // textBoxSum
            // 
            this.textBoxSum.Location = new System.Drawing.Point(120, 27);
            this.textBoxSum.Name = "textBoxSum";
            this.textBoxSum.Size = new System.Drawing.Size(120, 23);
            this.textBoxSum.TabIndex = 1;
            // 
            // labelRate
            // 
            this.labelRate.AutoSize = true;
            this.labelRate.Location = new System.Drawing.Point(15, 72);
            this.labelRate.Name = "labelRate";
            this.labelRate.Size = new System.Drawing.Size(96, 15);
            this.labelRate.TabIndex = 2;
            this.labelRate.Text = "Ставка (RateVal):";
            // 
            // textBoxRate
            // 
            this.textBoxRate.Location = new System.Drawing.Point(120, 69);
            this.textBoxRate.Name = "textBoxRate";
            this.textBoxRate.Size = new System.Drawing.Size(120, 23);
            this.textBoxRate.TabIndex = 3;
            // 
            // buttonCalculate
            // 
            this.buttonCalculate.Font = new System.Drawing.Font("Segoe UI", 9.750001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCalculate.Location = new System.Drawing.Point(12, 185);
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Size = new System.Drawing.Size(260, 40);
            this.buttonCalculate.TabIndex = 1;
            this.buttonCalculate.Text = "Рассчитать график";
            this.buttonCalculate.UseVisualStyleBackColor = true;
            this.buttonCalculate.Click += new System.EventHandler(this.buttonCalculate_Click);
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelResult.ForeColor = System.Drawing.Color.MidnightBlue;
            this.labelResult.Location = new System.Drawing.Point(12, 240);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(191, 21);
            this.labelResult.TabIndex = 2;
            this.labelResult.Text = "Ежемесячный платеж:";
            // 
            // dataGridViewSchedule
            // 
            this.dataGridViewSchedule.AllowUserToAddRows = false;
            this.dataGridViewSchedule.AllowUserToDeleteRows = false;
            this.dataGridViewSchedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSchedule.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridViewSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSchedule.Location = new System.Drawing.Point(290, 20);
            this.dataGridViewSchedule.Name = "dataGridViewSchedule";
            this.dataGridViewSchedule.ReadOnly = true;
            this.dataGridViewSchedule.Size = new System.Drawing.Size(580, 290);
            this.dataGridViewSchedule.TabIndex = 3;
            // 
            // labelOverpayment
            // 
            this.labelOverpayment.AutoSize = true;
            this.labelOverpayment.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOverpayment.ForeColor = System.Drawing.Color.Crimson;
            this.labelOverpayment.Location = new System.Drawing.Point(12, 275);
            this.labelOverpayment.Name = "labelOverpayment";
            this.labelOverpayment.Size = new System.Drawing.Size(99, 21);
            this.labelOverpayment.TabIndex = 4;
            this.labelOverpayment.Text = "Переплата:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 332);
            this.Controls.Add(this.labelOverpayment);
            this.Controls.Add(this.dataGridViewSchedule);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonCalculate);
            this.Controls.Add(this.groupBoxInput);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BankApp - Версия 2";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxInput.ResumeLayout(false);
            this.groupBoxInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMonths)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSchedule)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.Label labelSum;
        private System.Windows.Forms.TextBox textBoxSum;
        private System.Windows.Forms.Label labelRate;
        private System.Windows.Forms.TextBox textBoxRate;
        private System.Windows.Forms.Label labelMonths;
        private System.Windows.Forms.NumericUpDown numericMonths;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.DataGridView dataGridViewSchedule;
        private System.Windows.Forms.Label labelOverpayment;
    }
}
