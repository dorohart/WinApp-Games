namespace WindowsFormsApp2
{
    partial class SortArr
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SortArr));
            this.buttonMeLength = new System.Windows.Forms.Button();
            this.buttonLength = new System.Windows.Forms.Button();
            this.labelVvodLength = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.buttonSort = new System.Windows.Forms.Button();
            this.buttonMaxMin = new System.Windows.Forms.Button();
            this.buttonSrAriphm = new System.Windows.Forms.Button();
            this.buttonMenu = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonMeLength
            // 
            this.buttonMeLength.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonMeLength.BackgroundImage")));
            this.buttonMeLength.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMeLength.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonMeLength.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonMeLength.Location = new System.Drawing.Point(214, 23);
            this.buttonMeLength.Name = "buttonMeLength";
            this.buttonMeLength.Size = new System.Drawing.Size(344, 78);
            this.buttonMeLength.TabIndex = 0;
            this.buttonMeLength.Text = "Создать массив с собственной длиной";
            this.buttonMeLength.UseVisualStyleBackColor = true;
            this.buttonMeLength.Click += new System.EventHandler(this.buttonMeLength_Click);
            // 
            // buttonLength
            // 
            this.buttonLength.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonLength.BackgroundImage")));
            this.buttonLength.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonLength.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonLength.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonLength.Location = new System.Drawing.Point(703, 23);
            this.buttonLength.Name = "buttonLength";
            this.buttonLength.Size = new System.Drawing.Size(344, 78);
            this.buttonLength.TabIndex = 1;
            this.buttonLength.Text = "Создать массив с длиной по умолчанию (10)";
            this.buttonLength.UseVisualStyleBackColor = true;
            this.buttonLength.Click += new System.EventHandler(this.buttonLength_Click);
            // 
            // labelVvodLength
            // 
            this.labelVvodLength.AutoSize = true;
            this.labelVvodLength.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelVvodLength.ForeColor = System.Drawing.SystemColors.Info;
            this.labelVvodLength.Location = new System.Drawing.Point(428, 104);
            this.labelVvodLength.Name = "labelVvodLength";
            this.labelVvodLength.Size = new System.Drawing.Size(266, 29);
            this.labelVvodLength.TabIndex = 2;
            this.labelVvodLength.Text = "Введите длину массива:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(716, 111);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(124, 22);
            this.textBox1.TabIndex = 3;
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonGenerate.BackgroundImage")));
            this.buttonGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonGenerate.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonGenerate.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonGenerate.Location = new System.Drawing.Point(433, 149);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(407, 51);
            this.buttonGenerate.TabIndex = 4;
            this.buttonGenerate.Text = "Сгенерировать случайный массив";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            // 
            // buttonSort
            // 
            this.buttonSort.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonSort.BackgroundImage")));
            this.buttonSort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSort.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSort.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonSort.Location = new System.Drawing.Point(520, 404);
            this.buttonSort.Name = "buttonSort";
            this.buttonSort.Size = new System.Drawing.Size(218, 72);
            this.buttonSort.TabIndex = 5;
            this.buttonSort.Text = "Сортировка";
            this.buttonSort.UseVisualStyleBackColor = true;
            this.buttonSort.Click += new System.EventHandler(this.buttonSort_Click);
            // 
            // buttonMaxMin
            // 
            this.buttonMaxMin.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonMaxMin.BackgroundImage")));
            this.buttonMaxMin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMaxMin.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonMaxMin.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonMaxMin.Location = new System.Drawing.Point(214, 404);
            this.buttonMaxMin.Name = "buttonMaxMin";
            this.buttonMaxMin.Size = new System.Drawing.Size(218, 72);
            this.buttonMaxMin.TabIndex = 6;
            this.buttonMaxMin.Text = "Max и min числа";
            this.buttonMaxMin.UseVisualStyleBackColor = true;
            this.buttonMaxMin.Click += new System.EventHandler(this.buttonMaxMin_Click);
            // 
            // buttonSrAriphm
            // 
            this.buttonSrAriphm.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonSrAriphm.BackgroundImage")));
            this.buttonSrAriphm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSrAriphm.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSrAriphm.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonSrAriphm.Location = new System.Drawing.Point(829, 404);
            this.buttonSrAriphm.Name = "buttonSrAriphm";
            this.buttonSrAriphm.Size = new System.Drawing.Size(218, 72);
            this.buttonSrAriphm.TabIndex = 7;
            this.buttonSrAriphm.Text = "Среднее арифметическое";
            this.buttonSrAriphm.UseVisualStyleBackColor = true;
            this.buttonSrAriphm.Click += new System.EventHandler(this.buttonSrAriphm_Click);
            // 
            // buttonMenu
            // 
            this.buttonMenu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonMenu.BackgroundImage")));
            this.buttonMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMenu.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonMenu.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonMenu.Location = new System.Drawing.Point(350, 646);
            this.buttonMenu.Name = "buttonMenu";
            this.buttonMenu.Size = new System.Drawing.Size(556, 66);
            this.buttonMenu.TabIndex = 8;
            this.buttonMenu.Text = "Для выхода в главное меню нажмите эту кнопку";
            this.buttonMenu.UseVisualStyleBackColor = true;
            this.buttonMenu.Click += new System.EventHandler(this.buttonMenu_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.SystemColors.Info;
            this.label2.Location = new System.Drawing.Point(370, 332);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(525, 29);
            this.label2.TabIndex = 9;
            this.label2.Text = "Среднее арифметическое элементов массива = {a";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.SystemColors.Info;
            this.label3.Location = new System.Drawing.Point(325, 361);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(619, 29);
            this.label3.TabIndex = 10;
            this.label3.Text = "Максимальный элемент:    . Минимальный элеменет:   .";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.ForeColor = System.Drawing.SystemColors.Info;
            this.label4.Location = new System.Drawing.Point(486, 498);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(278, 29);
            this.label4.TabIndex = 11;
            this.label4.Text = "Отсортированный массив";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(515, 48);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(216, 29);
            this.label5.TabIndex = 12;
            this.label5.Text = "Некорректный ввод!";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(214, 231);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(833, 79);
            this.dataGridView1.TabIndex = 13;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(214, 542);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(833, 79);
            this.dataGridView2.TabIndex = 14;
            // 
            // SortArr
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1249, 724);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonMenu);
            this.Controls.Add(this.buttonSrAriphm);
            this.Controls.Add(this.buttonMaxMin);
            this.Controls.Add(this.buttonSort);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.labelVvodLength);
            this.Controls.Add(this.buttonLength);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.buttonMeLength);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "SortArr";
            this.Text = "SortArr";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonMeLength;
        private System.Windows.Forms.Button buttonLength;
        private System.Windows.Forms.Label labelVvodLength;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buttonGenerate;
        private System.Windows.Forms.Button buttonSort;
        private System.Windows.Forms.Button buttonMaxMin;
        private System.Windows.Forms.Button buttonSrAriphm;
        private System.Windows.Forms.Button buttonMenu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
    }
}