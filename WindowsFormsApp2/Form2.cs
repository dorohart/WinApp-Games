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
    public partial class Author : Form
    {
        public Author()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(150, 150);
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            Hide();
            Menu form1 = new Menu();
            form1.ShowDialog();
            Close();
        }
    }
}
