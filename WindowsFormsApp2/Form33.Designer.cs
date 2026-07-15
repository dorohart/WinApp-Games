namespace WindowsFormsApp2
{
    partial class Form33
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form33));
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelInfo = new System.Windows.Forms.Label();
            this.labelPopitki = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.labelChislo = new System.Windows.Forms.Label();
            this.labelCorrect = new System.Windows.Forms.Label();
            this.labelOtvet = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.labelVremya = new System.Windows.Forms.Label();
            this.buttonMenu = new System.Windows.Forms.Button();
            this.labelVivod = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.Location = new System.Drawing.Point(432, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(446, 145);
            this.panel1.TabIndex = 0;
            // 
            // labelInfo
            // 
            this.labelInfo.AutoSize = true;
            this.labelInfo.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelInfo.ForeColor = System.Drawing.SystemColors.Info;
            this.labelInfo.Location = new System.Drawing.Point(280, 151);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(754, 435);
            this.labelInfo.TabIndex = 1;
            this.labelInfo.Text = resources.GetString("labelInfo.Text");
            // 
            // labelPopitki
            // 
            this.labelPopitki.AutoSize = true;
            this.labelPopitki.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPopitki.ForeColor = System.Drawing.SystemColors.Info;
            this.labelPopitki.Location = new System.Drawing.Point(384, 284);
            this.labelPopitki.Name = "labelPopitki";
            this.labelPopitki.Size = new System.Drawing.Size(332, 29);
            this.labelPopitki.TabIndex = 2;
            this.labelPopitki.Text = "Введите количество попыток:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(752, 291);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(153, 22);
            this.textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(693, 320);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(153, 22);
            this.textBox2.TabIndex = 4;
            // 
            // labelChislo
            // 
            this.labelChislo.AutoSize = true;
            this.labelChislo.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelChislo.ForeColor = System.Drawing.SystemColors.Info;
            this.labelChislo.Location = new System.Drawing.Point(384, 313);
            this.labelChislo.Name = "labelChislo";
            this.labelChislo.Size = new System.Drawing.Size(279, 29);
            this.labelChislo.TabIndex = 5;
            this.labelChislo.Text = "Введите число а (альфа):";
            // 
            // labelCorrect
            // 
            this.labelCorrect.AutoSize = true;
            this.labelCorrect.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCorrect.ForeColor = System.Drawing.Color.Red;
            this.labelCorrect.Location = new System.Drawing.Point(530, 245);
            this.labelCorrect.Name = "labelCorrect";
            this.labelCorrect.Size = new System.Drawing.Size(216, 29);
            this.labelCorrect.TabIndex = 6;
            this.labelCorrect.Text = "Некорректный ввод!";
            // 
            // labelOtvet
            // 
            this.labelOtvet.AutoSize = true;
            this.labelOtvet.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOtvet.ForeColor = System.Drawing.SystemColors.Info;
            this.labelOtvet.Location = new System.Drawing.Point(310, 342);
            this.labelOtvet.Name = "labelOtvet";
            this.labelOtvet.Size = new System.Drawing.Size(461, 29);
            this.labelOtvet.TabIndex = 7;
            this.labelOtvet.Text = "Попытка № 1. Введите ваш ответ (0.00):";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(807, 349);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(153, 22);
            this.textBox3.TabIndex = 8;
            // 
            // buttonOK
            // 
            this.buttonOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonOK.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonOK.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonOK.Image = ((System.Drawing.Image)(resources.GetObject("buttonOK.Image")));
            this.buttonOK.Location = new System.Drawing.Point(535, 401);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(211, 75);
            this.buttonOK.TabIndex = 9;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // labelVremya
            // 
            this.labelVremya.AutoSize = true;
            this.labelVremya.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelVremya.ForeColor = System.Drawing.SystemColors.Info;
            this.labelVremya.Location = new System.Drawing.Point(520, 497);
            this.labelVremya.Name = "labelVremya";
            this.labelVremya.Size = new System.Drawing.Size(226, 29);
            this.labelVremya.TabIndex = 10;
            this.labelVremya.Text = "Осталось 30 секунд.";
            // 
            // buttonMenu
            // 
            this.buttonMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMenu.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonMenu.ForeColor = System.Drawing.SystemColors.Info;
            this.buttonMenu.Image = ((System.Drawing.Image)(resources.GetObject("buttonMenu.Image")));
            this.buttonMenu.Location = new System.Drawing.Point(389, 609);
            this.buttonMenu.Name = "buttonMenu";
            this.buttonMenu.Size = new System.Drawing.Size(516, 79);
            this.buttonMenu.TabIndex = 11;
            this.buttonMenu.Text = "Нажмите этю кнопку для выхода в меню";
            this.buttonMenu.UseVisualStyleBackColor = true;
            this.buttonMenu.Click += new System.EventHandler(this.buttonMenu_Click);
            // 
            // labelVivod
            // 
            this.labelVivod.AutoSize = true;
            this.labelVivod.Font = new System.Drawing.Font("Comic Sans MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelVivod.ForeColor = System.Drawing.Color.Red;
            this.labelVivod.Location = new System.Drawing.Point(515, 547);
            this.labelVivod.Name = "labelVivod";
            this.labelVivod.Size = new System.Drawing.Size(69, 29);
            this.labelVivod.TabIndex = 12;
            this.labelVivod.Text = "label1";
            // 
            // Form33
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1249, 724);
            this.Controls.Add(this.labelVivod);
            this.Controls.Add(this.buttonMenu);
            this.Controls.Add(this.labelVremya);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.labelOtvet);
            this.Controls.Add(this.labelCorrect);
            this.Controls.Add(this.labelChislo);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.labelPopitki);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.panel1);
            this.Name = "Form33";
            this.Text = "Form33";
            this.Load += new System.EventHandler(this.Form33_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Label labelPopitki;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label labelChislo;
        private System.Windows.Forms.Label labelCorrect;
        private System.Windows.Forms.Label labelOtvet;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Label labelVremya;
        private System.Windows.Forms.Button buttonMenu;
        private System.Windows.Forms.Label labelVivod;
    }
}