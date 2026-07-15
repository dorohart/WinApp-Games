using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(150, 150);

        }
        private void FunctionButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form33 function = new Form33();
            function.ShowDialog();
            Close();
        }
        private void InfoAuthorButton_Click(object sender, EventArgs e)
        {
            Hide();
            Author form2 = new Author();
            form2.ShowDialog();
            Close();
        }
        private void SortArrButton_Click(object sender, EventArgs e)
        {
            Hide();
            SortArr sa = new SortArr();
            sa.ShowDialog();
            Close();
        }
        private void GameSaperButton_Click(object sender, EventArgs e)
        {
            Hide();
            GameSaper game = new GameSaper();
            game.ShowDialog();
            Close();
        }
        private void ExitButton_Click(object sender, EventArgs e)
        {
            panelmenuexit.Visible = true;
            buttonfunction.Enabled = false;
            buttoninfoauthor.Enabled = false;
            buttonsortarr.Enabled = false;
            buttongamesaper.Enabled = false;
            buttonexit.Enabled = false;
            buttonWater.Enabled = false;
        }
        private void FalseExitButton_Click(object sender, EventArgs e)
        {
            panelmenuexit.Visible = false;
            buttonfunction.Enabled = true;
            buttoninfoauthor.Enabled = true;
            buttonsortarr.Enabled = true;
            buttongamesaper.Enabled = true;
            buttonexit.Enabled = true;
            buttonWater.Enabled = true;
        }
        private void TrueExitButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonWater_Click(object sender, EventArgs e)
        {
            Hide();
            Form66 form3 = new Form66();
            form3.ShowDialog();
            Close();
        }
    }
}
