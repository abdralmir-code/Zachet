namespace For_Zachet
{
    partial class Main
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewforMain = new System.Windows.Forms.DataGridView();
            this.Columnforname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Columnforprice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnforCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnforDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Columnforcheckbox = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonadd = new System.Windows.Forms.Button();
            this.buttonforredactor = new System.Windows.Forms.Button();
            this.buttonfordelete = new System.Windows.Forms.Button();
            this.buttonforclear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewforMain)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewforMain
            // 
            this.dataGridViewforMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewforMain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Columnforname,
            this.Columnforprice,
            this.ColumnforCategory,
            this.ColumnforDate,
            this.Columnforcheckbox});
            this.dataGridViewforMain.Location = new System.Drawing.Point(2, 12);
            this.dataGridViewforMain.Name = "dataGridViewforMain";
            this.dataGridViewforMain.RowHeadersWidth = 51;
            this.dataGridViewforMain.RowTemplate.Height = 24;
            this.dataGridViewforMain.Size = new System.Drawing.Size(688, 241);
            this.dataGridViewforMain.TabIndex = 0;
            // 
            // Columnforname
            // 
            this.Columnforname.HeaderText = "Название";
            this.Columnforname.MinimumWidth = 6;
            this.Columnforname.Name = "Columnforname";
            this.Columnforname.Width = 125;
            // 
            // Columnforprice
            // 
            this.Columnforprice.HeaderText = "Сумма";
            this.Columnforprice.MinimumWidth = 6;
            this.Columnforprice.Name = "Columnforprice";
            this.Columnforprice.Width = 125;
            // 
            // ColumnforCategory
            // 
            this.ColumnforCategory.HeaderText = "Категория";
            this.ColumnforCategory.MinimumWidth = 6;
            this.ColumnforCategory.Name = "ColumnforCategory";
            this.ColumnforCategory.Width = 125;
            // 
            // ColumnforDate
            // 
            this.ColumnforDate.HeaderText = "Дата траты";
            this.ColumnforDate.MinimumWidth = 6;
            this.ColumnforDate.Name = "ColumnforDate";
            this.ColumnforDate.Width = 125;
            // 
            // Columnforcheckbox
            // 
            this.Columnforcheckbox.HeaderText = "Чекбокс";
            this.Columnforcheckbox.MinimumWidth = 6;
            this.Columnforcheckbox.Name = "Columnforcheckbox";
            this.Columnforcheckbox.Width = 125;
            // 
            // buttonadd
            // 
            this.buttonadd.Location = new System.Drawing.Point(375, 268);
            this.buttonadd.Name = "buttonadd";
            this.buttonadd.Size = new System.Drawing.Size(150, 62);
            this.buttonadd.TabIndex = 1;
            this.buttonadd.Text = "Добавить расход";
            this.buttonadd.UseVisualStyleBackColor = true;
            this.buttonadd.Click += new System.EventHandler(this.buttonadd_Click);
            // 
            // buttonforredactor
            // 
            this.buttonforredactor.Location = new System.Drawing.Point(175, 268);
            this.buttonforredactor.Name = "buttonforredactor";
            this.buttonforredactor.Size = new System.Drawing.Size(194, 62);
            this.buttonforredactor.TabIndex = 2;
            this.buttonforredactor.Text = "Редактировать выбранный";
            this.buttonforredactor.UseVisualStyleBackColor = true;
            // 
            // buttonfordelete
            // 
            this.buttonfordelete.Location = new System.Drawing.Point(531, 268);
            this.buttonfordelete.Name = "buttonfordelete";
            this.buttonfordelete.Size = new System.Drawing.Size(159, 62);
            this.buttonfordelete.TabIndex = 3;
            this.buttonfordelete.Text = "Удалить выбранный";
            this.buttonfordelete.UseVisualStyleBackColor = true;
            // 
            // buttonforclear
            // 
            this.buttonforclear.Location = new System.Drawing.Point(2, 268);
            this.buttonforclear.Name = "buttonforclear";
            this.buttonforclear.Size = new System.Drawing.Size(167, 62);
            this.buttonforclear.TabIndex = 4;
            this.buttonforclear.Text = "Очистить все траты за выбранный месяц";
            this.buttonforclear.UseVisualStyleBackColor = true;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(779, 437);
            this.Controls.Add(this.buttonforclear);
            this.Controls.Add(this.buttonfordelete);
            this.Controls.Add(this.buttonforredactor);
            this.Controls.Add(this.buttonadd);
            this.Controls.Add(this.dataGridViewforMain);
            this.Name = "Main";
            this.Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewforMain)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewforMain;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columnforname;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columnforprice;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnforCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnforDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columnforcheckbox;
        private System.Windows.Forms.Button buttonadd;
        private System.Windows.Forms.Button buttonforredactor;
        private System.Windows.Forms.Button buttonfordelete;
        private System.Windows.Forms.Button buttonforclear;
    }
}

