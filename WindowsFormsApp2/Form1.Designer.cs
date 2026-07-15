namespace WindowsFormsApp2
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.panelTLOA = new System.Windows.Forms.Panel();
            this.panelmenuexit = new System.Windows.Forms.Panel();
            this.buttonFalseexit = new System.Windows.Forms.Button();
            this.buttonTrueexit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonexit = new System.Windows.Forms.Button();
            this.buttongamesaper = new System.Windows.Forms.Button();
            this.buttonsortarr = new System.Windows.Forms.Button();
            this.buttoninfoauthor = new System.Windows.Forms.Button();
            this.buttonfunction = new System.Windows.Forms.Button();
            this.buttonWater = new System.Windows.Forms.Button();
            this.panelTLOA.SuspendLayout();
            this.panelmenuexit.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTLOA
            // 
            this.panelTLOA.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelTLOA.BackgroundImage")));
            this.panelTLOA.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelTLOA.Controls.Add(this.buttonWater);
            this.panelTLOA.Controls.Add(this.panelmenuexit);
            this.panelTLOA.Controls.Add(this.buttonexit);
            this.panelTLOA.Controls.Add(this.buttongamesaper);
            this.panelTLOA.Controls.Add(this.buttonsortarr);
            this.panelTLOA.Controls.Add(this.buttoninfoauthor);
            this.panelTLOA.Controls.Add(this.buttonfunction);
            this.panelTLOA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTLOA.Location = new System.Drawing.Point(0, 0);
            this.panelTLOA.Name = "panelTLOA";
            this.panelTLOA.Size = new System.Drawing.Size(1249, 724);
            this.panelTLOA.TabIndex = 0;
            // 
            // panelmenuexit
            // 
            this.panelmenuexit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.panelmenuexit.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panelmenuexit.Controls.Add(this.buttonFalseexit);
            this.panelmenuexit.Controls.Add(this.buttonTrueexit);
            this.panelmenuexit.Controls.Add(this.label1);
            this.panelmenuexit.Location = new System.Drawing.Point(871, 412);
            this.panelmenuexit.Name = "panelmenuexit";
            this.panelmenuexit.Size = new System.Drawing.Size(327, 137);
            this.panelmenuexit.TabIndex = 5;
            this.panelmenuexit.Visible = false;
            // 
            // buttonFalseexit
            // 
            this.buttonFalseexit.BackColor = System.Drawing.Color.Green;
            this.buttonFalseexit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonFalseexit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonFalseexit.Font = new System.Drawing.Font("Comic Sans MS", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonFalseexit.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonFalseexit.Location = new System.Drawing.Point(168, 57);
            this.buttonFalseexit.Name = "buttonFalseexit";
            this.buttonFalseexit.Size = new System.Drawing.Size(148, 69);
            this.buttonFalseexit.TabIndex = 2;
            this.buttonFalseexit.Text = "НЕТ";
            this.buttonFalseexit.UseVisualStyleBackColor = false;
            this.buttonFalseexit.Click += new System.EventHandler(this.FalseExitButton_Click);
            // 
            // buttonTrueexit
            // 
            this.buttonTrueexit.BackColor = System.Drawing.Color.Red;
            this.buttonTrueexit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTrueexit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonTrueexit.Font = new System.Drawing.Font("Comic Sans MS", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonTrueexit.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonTrueexit.Location = new System.Drawing.Point(14, 57);
            this.buttonTrueexit.Name = "buttonTrueexit";
            this.buttonTrueexit.Size = new System.Drawing.Size(148, 69);
            this.buttonTrueexit.TabIndex = 1;
            this.buttonTrueexit.Text = "ДА";
            this.buttonTrueexit.UseVisualStyleBackColor = false;
            this.buttonTrueexit.Click += new System.EventHandler(this.TrueExitButton_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.SystemColors.Info;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Location = new System.Drawing.Point(18, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(261, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "Вы действительно хотите\r\n  выйти из программы?\r\n";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // buttonexit
            // 
            this.buttonexit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonexit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonexit.BackgroundImage")));
            this.buttonexit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonexit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonexit.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonexit.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonexit.Location = new System.Drawing.Point(871, 572);
            this.buttonexit.Name = "buttonexit";
            this.buttonexit.Size = new System.Drawing.Size(327, 105);
            this.buttonexit.TabIndex = 4;
            this.buttonexit.Text = "ВЫХОД ИЗ ПРОГРАММЫ";
            this.buttonexit.UseVisualStyleBackColor = false;
            this.buttonexit.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // buttongamesaper
            // 
            this.buttongamesaper.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttongamesaper.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttongamesaper.BackgroundImage")));
            this.buttongamesaper.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttongamesaper.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttongamesaper.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttongamesaper.ForeColor = System.Drawing.SystemColors.Info;
            this.buttongamesaper.Location = new System.Drawing.Point(49, 572);
            this.buttongamesaper.Name = "buttongamesaper";
            this.buttongamesaper.Size = new System.Drawing.Size(327, 105);
            this.buttongamesaper.TabIndex = 3;
            this.buttongamesaper.Text = "ИГРА \"САПЁР\"";
            this.buttongamesaper.UseVisualStyleBackColor = true;
            this.buttongamesaper.Click += new System.EventHandler(this.GameSaperButton_Click);
            // 
            // buttonsortarr
            // 
            this.buttonsortarr.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonsortarr.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonsortarr.BackgroundImage")));
            this.buttonsortarr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonsortarr.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonsortarr.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonsortarr.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonsortarr.Location = new System.Drawing.Point(49, 318);
            this.buttonsortarr.Name = "buttonsortarr";
            this.buttonsortarr.Size = new System.Drawing.Size(327, 105);
            this.buttonsortarr.TabIndex = 2;
            this.buttonsortarr.Text = "СОРТИРОВКА МАССИВОВ";
            this.buttonsortarr.UseVisualStyleBackColor = true;
            this.buttonsortarr.Click += new System.EventHandler(this.SortArrButton_Click);
            // 
            // buttoninfoauthor
            // 
            this.buttoninfoauthor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttoninfoauthor.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttoninfoauthor.BackgroundImage")));
            this.buttoninfoauthor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttoninfoauthor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttoninfoauthor.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttoninfoauthor.ForeColor = System.Drawing.SystemColors.Info;
            this.buttoninfoauthor.Location = new System.Drawing.Point(49, 193);
            this.buttoninfoauthor.Name = "buttoninfoauthor";
            this.buttoninfoauthor.Size = new System.Drawing.Size(327, 105);
            this.buttoninfoauthor.TabIndex = 1;
            this.buttoninfoauthor.Text = "ОБ АВТОРЕ";
            this.buttoninfoauthor.UseVisualStyleBackColor = true;
            this.buttoninfoauthor.Click += new System.EventHandler(this.InfoAuthorButton_Click);
            // 
            // buttonfunction
            // 
            this.buttonfunction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonfunction.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonfunction.BackgroundImage")));
            this.buttonfunction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonfunction.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonfunction.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonfunction.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonfunction.Location = new System.Drawing.Point(49, 69);
            this.buttonfunction.Name = "buttonfunction";
            this.buttonfunction.Size = new System.Drawing.Size(327, 105);
            this.buttonfunction.TabIndex = 0;
            this.buttonfunction.Text = "ОТГАДАЙ ОТВЕТ";
            this.buttonfunction.UseVisualStyleBackColor = true;
            this.buttonfunction.Click += new System.EventHandler(this.FunctionButton_Click);
            // 
            // buttonWater
            // 
            this.buttonWater.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonWater.BackgroundImage")));
            this.buttonWater.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonWater.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonWater.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonWater.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonWater.Location = new System.Drawing.Point(49, 444);
            this.buttonWater.Name = "buttonWater";
            this.buttonWater.Size = new System.Drawing.Size(327, 105);
            this.buttonWater.TabIndex = 6;
            this.buttonWater.Text = "ИГРА \"МОРСКОЙ БОЙ\"";
            this.buttonWater.UseVisualStyleBackColor = true;
            this.buttonWater.Click += new System.EventHandler(this.buttonWater_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1249, 724);
            this.Controls.Add(this.panelTLOA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Menu";
            this.Text = "Menu";
            this.panelTLOA.ResumeLayout(false);
            this.panelmenuexit.ResumeLayout(false);
            this.panelmenuexit.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTLOA;
        private System.Windows.Forms.Button buttonexit;
        private System.Windows.Forms.Button buttongamesaper;
        private System.Windows.Forms.Button buttonsortarr;
        private System.Windows.Forms.Button buttoninfoauthor;
        private System.Windows.Forms.Button buttonfunction;
        private System.Windows.Forms.Panel panelmenuexit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonFalseexit;
        private System.Windows.Forms.Button buttonTrueexit;
        private System.Windows.Forms.Button buttonWater;
    }
}

