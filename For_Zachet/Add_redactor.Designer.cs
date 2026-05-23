namespace For_Zachet
{
    partial class Add_redactor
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
            this.textBoxforname = new System.Windows.Forms.TextBox();
            this.numericUpDownforPrice = new System.Windows.Forms.NumericUpDown();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.buttonforsave = new System.Windows.Forms.Button();
            this.buttonforcancel = new System.Windows.Forms.Button();
            this.dateTimePickerfor = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownforPrice)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxforname
            // 
            this.textBoxforname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxforname.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxforname.Location = new System.Drawing.Point(47, 48);
            this.textBoxforname.Name = "textBoxforname";
            this.textBoxforname.Size = new System.Drawing.Size(295, 38);
            this.textBoxforname.TabIndex = 0;
            // 
            // numericUpDownforPrice
            // 
            this.numericUpDownforPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownforPrice.Location = new System.Drawing.Point(47, 109);
            this.numericUpDownforPrice.Name = "numericUpDownforPrice";
            this.numericUpDownforPrice.Size = new System.Drawing.Size(295, 38);
            this.numericUpDownforPrice.TabIndex = 1;
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Еда",
            "Транспорт",
            "Развлечения",
            "Здоровье"});
            this.comboBox1.Location = new System.Drawing.Point(47, 173);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(295, 39);
            this.comboBox1.TabIndex = 2;
            // 
            // checkBox1
            // 
            this.checkBox1.Location = new System.Drawing.Point(47, 227);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(257, 52);
            this.checkBox1.TabIndex = 3;
            this.checkBox1.Text = "Обязательная трата";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // buttonforsave
            // 
            this.buttonforsave.Location = new System.Drawing.Point(47, 315);
            this.buttonforsave.Name = "buttonforsave";
            this.buttonforsave.Size = new System.Drawing.Size(115, 68);
            this.buttonforsave.TabIndex = 4;
            this.buttonforsave.Text = "Сохранить";
            this.buttonforsave.UseVisualStyleBackColor = true;
            // 
            // buttonforcancel
            // 
            this.buttonforcancel.Location = new System.Drawing.Point(227, 315);
            this.buttonforcancel.Name = "buttonforcancel";
            this.buttonforcancel.Size = new System.Drawing.Size(115, 68);
            this.buttonforcancel.TabIndex = 5;
            this.buttonforcancel.Text = "Отмена";
            this.buttonforcancel.UseVisualStyleBackColor = true;
            this.buttonforcancel.Click += new System.EventHandler(this.buttonforcancel_Click);
            // 
            // dateTimePickerfor
            // 
            this.dateTimePickerfor.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerfor.Location = new System.Drawing.Point(366, 119);
            this.dateTimePickerfor.Name = "dateTimePickerfor";
            this.dateTimePickerfor.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerfor.TabIndex = 6;
            // 
            // Add_redactor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 495);
            this.Controls.Add(this.dateTimePickerfor);
            this.Controls.Add(this.buttonforcancel);
            this.Controls.Add(this.buttonforsave);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.numericUpDownforPrice);
            this.Controls.Add(this.textBoxforname);
            this.Name = "Add_redactor";
            this.Text = "Add_redactor";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownforPrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxforname;
        private System.Windows.Forms.NumericUpDown numericUpDownforPrice;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button buttonforsave;
        private System.Windows.Forms.Button buttonforcancel;
        private System.Windows.Forms.DateTimePicker dateTimePickerfor;
    }
}