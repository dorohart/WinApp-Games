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
    public partial class Form66 : Form
    {
        private const int size1 = 8;
        private const int size2 = 8;
        private string[,] pole1 = new string[size1, size2];
        private bool[,] pole_bool1 = new bool[size1, size2];
        private string[,] pole2 = new string[size2, size2];
        private bool[,] pole_bool2 = new bool[size2, size2];
        private int cnt_lincor = 1;
        private int cnt_creser = 2;
        private int cnt_esmins = 3;
        private int cnt_cater = 4;
        private bool gameOver = false;
        private bool isfirst = true;
        private int cnt_kletki_korab1 = 0;
        private int cnt_kletki_korab2 = 0;
        private bool isTwoAtaka = false;
        private int cntPered = 0;
        private int cntPrin = 0;
        public Form66()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(150, 150);
            buttonNo.Visible = false;
            buttonYes.Visible = false;
            buttonPered.Visible = false;
            buttonPrin.Visible = false;
            labelWin.Visible = false;
            labelEche.Visible = false;
            dataGridView1.RowCount = size1;
            dataGridView1.ColumnCount = size2;
            dataGridView2.RowCount = size1;
            dataGridView2.ColumnCount = size2;
            for (int i = 0; i < size1; i++)
            {
                for (int j = 0; j < size2; j++)
                {
                    dataGridView1.Columns[j].Width = 33;
                    dataGridView1.Rows[i].Height = 34;
                    dataGridView2.Columns[j].Width = 33;
                    dataGridView2.Rows[i].Height = 34;
                    dataGridView1.Rows[i].Cells[j].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dataGridView1.Rows[i].Cells[j].Style.Font = new Font(dataGridView2.Font, FontStyle.Bold);
                    dataGridView2.Rows[i].Cells[j].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dataGridView2.Rows[i].Cells[j].Style.Font = new Font(dataGridView2.Font, FontStyle.Bold);
                }
            }
            Initialize();
            PrintPrivate();
            buttonStart.Visible = true;
        }
        private void buttonStart_Click(object sender, EventArgs e)
        {
            Print();
            buttonStart.Visible = false;
        }
        private void buttonPered_Click(object sender, EventArgs e)
        {
            cntPered++;
            PrintPrivate();
            buttonPered.Visible = false;
            buttonPrin.Visible = true;
        }
        private void buttonPrin_Click(object sender, EventArgs e)
        {
            cntPrin++;
            Print();
            buttonPrin.Visible = false;
        }
        private void buttonYes_Click(object sender, EventArgs e)
        {
            pole1 = new string[size1, size2];
            pole_bool1 = new bool[size1, size2];
            pole2 = new string[size2, size2];
            pole_bool2 = new bool[size2, size2];
            cnt_lincor = 1;
            cnt_creser = 2;
            cnt_esmins = 3;
            cnt_cater = 4;
            gameOver = false;
            isfirst = true;
            cnt_kletki_korab1 = 0;
            cnt_kletki_korab2 = 0;
            isTwoAtaka = false;
            cntPered = 0;
            cntPrin = 0;
            buttonNo.Visible = false;
            buttonYes.Visible = false;
            buttonPered.Visible = false;
            buttonPrin.Visible = false;
            labelWin.Visible = false;
            labelEche.Visible = false;
            Initialize();
            PrintPrivate();
            buttonStart.Visible = true;

        }
        private void buttonNo_Click(object sender, EventArgs e)
        {
            Hide();
            Menu form1 = new Menu();
            form1.ShowDialog();
            Close();
        }
        public void Initialize()
        {
            cnt_lincor = 1;
            cnt_creser = 2;
            cnt_esmins = 3;
            cnt_cater = 4;
            Random random = new Random();
            while (cnt_lincor != 0 || cnt_creser != 0 || cnt_esmins != 0 || cnt_cater != 0)
            {
                int n = random.Next(size1);
                int m = random.Next(size2);
                int xy = random.Next(2);
                int vverxVlevo_vnizVpravo = random.Next(2);
                if (cnt_lincor != 0)
                {
                    if (pole1[n, m] != "4")
                    {
                        pole1[n, m] = "4";
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0)
                                {
                                    pole1[n - 1, m] = "4";
                                    pole1[n - 2, m] = "4";
                                    pole1[n - 3, m] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole1[n + 1, m] = "4";
                                    pole1[n + 2, m] = "4";
                                    pole1[n + 3, m] = "4";
                                    cnt_lincor--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7)
                                {
                                    pole1[n + 1, m] = "4";
                                    pole1[n + 2, m] = "4";
                                    pole1[n + 3, m] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole1[n - 1, m] = "4";
                                    pole1[n - 2, m] = "4";
                                    pole1[n - 3, m] = "4";
                                    cnt_lincor--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0)
                                {
                                    pole1[n, m - 1] = "4";
                                    pole1[n, m - 2] = "4";
                                    pole1[n, m - 3] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole1[n, m + 1] = "4";
                                    pole1[n, m + 2] = "4";
                                    pole1[n, m + 3] = "4";
                                    cnt_lincor--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7)
                                {
                                    pole1[n, m + 1] = "4";
                                    pole1[n, m + 2] = "4";
                                    pole1[n, m + 3] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole1[n, m - 1] = "4";
                                    pole1[n, m - 2] = "4";
                                    pole1[n, m - 3] = "4";
                                    cnt_lincor--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_creser != 0)
                {
                    if (pole1[n, m] != "4" && pole1[n, m] != "3")
                    {
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0 && pole1[n - 1, m] != "4" && pole1[n - 2, m] != "4" && pole1[n - 1, m] != "3" && pole1[n - 2, m] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n - 1, m] = "3";
                                    pole1[n - 2, m] = "3";
                                    cnt_creser--;
                                }
                                else if (n - 3 < 0 && pole1[n + 1, m] != "4" && pole1[n + 2, m] != "4" && pole1[n + 1, m] != "3" && pole1[n + 2, m] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n + 1, m] = "3";
                                    pole1[n + 2, m] = "3";
                                    cnt_creser--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7 && pole1[n + 1, m] != "4" && pole1[n + 2, m] != "4" && pole1[n + 1, m] != "3" && pole1[n + 2, m] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n + 1, m] = "3";
                                    pole1[n + 2, m] = "3";
                                    cnt_creser--;
                                }
                                else if (n + 3 > 7 && pole1[n - 1, m] != "4" && pole1[n - 2, m] != "4" && pole1[n - 1, m] != "3" && pole1[n - 2, m] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n - 1, m] = "3";
                                    pole1[n - 2, m] = "3";
                                    cnt_creser--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0 && pole1[n, m - 1] != "4" && pole1[n, m - 2] != "4" && pole1[n, m - 1] != "3" && pole1[n, m - 2] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n, m - 1] = "3";
                                    pole1[n, m - 2] = "3";
                                    cnt_creser--;
                                }
                                else if (m - 3 < 0 && pole1[n, m + 1] != "4" && pole1[n, m + 2] != "4" && pole1[n, m + 1] != "3" && pole1[n, m + 2] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n, m + 1] = "3";
                                    pole1[n, m + 2] = "3";
                                    cnt_creser--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7 && pole1[n, m + 1] != "4" && pole1[n, m + 2] != "4" && pole1[n, m + 1] != "3" && pole1[n, m + 2] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n, m + 1] = "3";
                                    pole1[n, m + 2] = "3";
                                    cnt_creser--;
                                }
                                else if (m + 3 > 7 && pole1[n, m - 1] != "4" && pole1[n, m - 2] != "4" && pole1[n, m - 1] != "3" && pole1[n, m - 2] != "3")
                                {
                                    pole1[n, m] = "3";
                                    pole1[n, m - 1] = "3";
                                    pole1[n, m - 2] = "3";
                                    cnt_creser--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_esmins != 0)
                {
                    if (pole1[n, m] != "4" && pole1[n, m] != "3" && pole1[n, m] != "2")
                    {
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0 && pole1[n - 1, m] != "4" && pole1[n - 1, m] != "3" && pole1[n - 1, m] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n - 1, m] = "2";
                                    cnt_esmins--;
                                }
                                else if (n - 3 < 0 && pole1[n + 1, m] != "4" && pole1[n + 1, m] != "3" && pole1[n + 1, m] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n + 1, m] = "2";
                                    cnt_esmins--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7 && pole1[n + 1, m] != "4" && pole1[n + 1, m] != "3" && pole1[n + 1, m] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n + 1, m] = "2";
                                    cnt_esmins--;
                                }
                                else if (n + 3 > 7 && pole1[n - 1, m] != "4" && pole1[n - 1, m] != "3" && pole1[n - 1, m] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n - 1, m] = "2";
                                    cnt_esmins--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0 && pole1[n, m - 1] != "4" && pole1[n, m - 1] != "3" && pole1[n, m - 1] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n, m - 1] = "2";
                                    cnt_esmins--;
                                }
                                else if (m - 3 < 0 && pole1[n, m + 1] != "4" && pole1[n, m + 1] != "3" && pole1[n, m + 1] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n, m + 1] = "2";
                                    cnt_esmins--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7 && pole1[n, m + 1] != "4" && pole1[n, m + 1] != "3" && pole1[n, m + 1] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n, m + 1] = "2";
                                    cnt_esmins--;
                                }
                                else if (m + 3 > 7 && pole1[n, m - 1] != "4" && pole1[n, m - 1] != "3" && pole1[n, m - 1] != "2")
                                {
                                    pole1[n, m] = "2";
                                    pole1[n, m - 1] = "2";
                                    cnt_esmins--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_cater != 0)
                {
                    if (pole1[n, m] != "4" && pole1[n, m] != "3" && pole1[n, m] != "2" && pole1[n, m] != "1")
                    {
                        pole1[n, m] = "1";
                        cnt_cater--;
                    }
                }
            }
            for (int i = 0; i < size1; i++)
            {
                for (int j = 0; j < size2; j++)
                {
                    if (pole1[i, j] != "4" && pole1[i, j] != "3" && pole1[i, j] != "2" && pole1[i, j] != "1") pole1[i, j] = "~";
                }
            }
            cnt_lincor = 1;
            cnt_creser = 2;
            cnt_esmins = 3;
            cnt_cater = 4;
            while (cnt_lincor != 0 || cnt_creser != 0 || cnt_esmins != 0 || cnt_cater != 0)
            {
                int n = random.Next(size1);
                int m = random.Next(size2);
                int xy = random.Next(2);
                int vverxVlevo_vnizVpravo = random.Next(2);
                if (cnt_lincor != 0)
                {
                    if (pole2[n, m] != "4")
                    {
                        pole2[n, m] = "4";
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0)
                                {
                                    pole2[n - 1, m] = "4";
                                    pole2[n - 2, m] = "4";
                                    pole2[n - 3, m] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole2[n + 1, m] = "4";
                                    pole2[n + 2, m] = "4";
                                    pole2[n + 3, m] = "4";
                                    cnt_lincor--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7)
                                {
                                    pole2[n + 1, m] = "4";
                                    pole2[n + 2, m] = "4";
                                    pole2[n + 3, m] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole2[n - 1, m] = "4";
                                    pole2[n - 2, m] = "4";
                                    pole2[n - 3, m] = "4";
                                    cnt_lincor--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0)
                                {
                                    pole2[n, m - 1] = "4";
                                    pole2[n, m - 2] = "4";
                                    pole2[n, m - 3] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole2[n, m + 1] = "4";
                                    pole2[n, m + 2] = "4";
                                    pole2[n, m + 3] = "4";
                                    cnt_lincor--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7)
                                {
                                    pole2[n, m + 1] = "4";
                                    pole2[n, m + 2] = "4";
                                    pole2[n, m + 3] = "4";
                                    cnt_lincor--;
                                }
                                else
                                {
                                    pole2[n, m - 1] = "4";
                                    pole2[n, m - 2] = "4";
                                    pole2[n, m - 3] = "4";
                                    cnt_lincor--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_creser != 0)
                {
                    if (pole2[n, m] != "4" && pole2[n, m] != "3")
                    {
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0 && pole2[n - 1, m] != "4" && pole2[n - 2, m] != "4" && pole2[n - 1, m] != "3" && pole2[n - 2, m] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n - 1, m] = "3";
                                    pole2[n - 2, m] = "3";
                                    cnt_creser--;
                                }
                                else if (n - 3 < 0 && pole2[n + 1, m] != "4" && pole2[n + 2, m] != "4" && pole2[n + 1, m] != "3" && pole2[n + 2, m] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n + 1, m] = "3";
                                    pole2[n + 2, m] = "3";
                                    cnt_creser--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7 && pole2[n + 1, m] != "4" && pole2[n + 2, m] != "4" && pole2[n + 1, m] != "3" && pole2[n + 2, m] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n + 1, m] = "3";
                                    pole2[n + 2, m] = "3";
                                    cnt_creser--;
                                }
                                else if (n + 3 > 7 && pole2[n - 1, m] != "4" && pole2[n - 2, m] != "4" && pole2[n - 1, m] != "3" && pole2[n - 2, m] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n - 1, m] = "3";
                                    pole2[n - 2, m] = "3";
                                    cnt_creser--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0 && pole2[n, m - 1] != "4" && pole2[n, m - 2] != "4" && pole2[n, m - 1] != "3" && pole2[n, m - 2] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n, m - 1] = "3";
                                    pole2[n, m - 2] = "3";
                                    cnt_creser--;
                                }
                                else if (m - 3 < 0 && pole2[n, m + 1] != "4" && pole2[n, m + 2] != "4" && pole2[n, m + 1] != "3" && pole2[n, m + 2] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n, m + 1] = "3";
                                    pole2[n, m + 2] = "3";
                                    cnt_creser--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7 && pole2[n, m + 1] != "4" && pole2[n, m + 2] != "4" && pole2[n, m + 1] != "3" && pole2[n, m + 2] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n, m + 1] = "3";
                                    pole2[n, m + 2] = "3";
                                    cnt_creser--;
                                }
                                else if (m + 3 > 7 && pole2[n, m - 1] != "4" && pole2[n, m - 2] != "4" && pole2[n, m - 1] != "3" && pole2[n, m - 2] != "3")
                                {
                                    pole2[n, m] = "3";
                                    pole2[n, m - 1] = "3";
                                    pole2[n, m - 2] = "3";
                                    cnt_creser--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_esmins != 0)
                {
                    if (pole2[n, m] != "4" && pole2[n, m] != "3" && pole2[n, m] != "2")
                    {
                        if (xy == 0)
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (n - 3 >= 0 && pole2[n - 1, m] != "4" && pole2[n - 1, m] != "3" && pole2[n - 1, m] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n - 1, m] = "2";
                                    cnt_esmins--;
                                }
                                else if (n - 3 < 0 && pole2[n + 1, m] != "4" && pole2[n + 1, m] != "3" && pole2[n + 1, m] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n + 1, m] = "2";
                                    cnt_esmins--;
                                }
                            }
                            else
                            {
                                if (n + 3 <= 7 && pole2[n + 1, m] != "4" && pole2[n + 1, m] != "3" && pole2[n + 1, m] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n + 1, m] = "2";
                                    cnt_esmins--;
                                }
                                else if (n + 3 > 7 && pole2[n - 1, m] != "4" && pole2[n - 1, m] != "3" && pole2[n - 1, m] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n - 1, m] = "2";
                                    cnt_esmins--;
                                }
                            }
                        }
                        else
                        {
                            if (vverxVlevo_vnizVpravo == 0)
                            {
                                if (m - 3 >= 0 && pole2[n, m - 1] != "4" && pole2[n, m - 1] != "3" && pole2[n, m - 1] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n, m - 1] = "2";
                                    cnt_esmins--;
                                }
                                else if (m - 3 < 0 && pole2[n, m + 1] != "4" && pole2[n, m + 1] != "3" && pole2[n, m + 1] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n, m + 1] = "2";
                                    cnt_esmins--;
                                }
                            }
                            else
                            {
                                if (m + 3 <= 7 && pole2[n, m + 1] != "4" && pole2[n, m + 1] != "3" && pole2[n, m + 1] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n, m + 1] = "2";
                                    cnt_esmins--;
                                }
                                else if (m + 3 > 7 && pole2[n, m - 1] != "4" && pole2[n, m - 1] != "3" && pole2[n, m - 1] != "2")
                                {
                                    pole2[n, m] = "2";
                                    pole2[n, m - 1] = "2";
                                    cnt_esmins--;
                                }
                            }
                        }
                    }
                }
                else if (cnt_cater != 0)
                {
                    if (pole2[n, m] != "4" && pole2[n, m] != "3" && pole2[n, m] != "2" && pole2[n, m] != "1")
                    {
                        pole2[n, m] = "1";
                        cnt_cater--;
                    }
                }
            }
            for (int i = 0; i < size1; i++)
            {
                for (int j = 0; j < size2; j++)
                {
                    if (pole2[i, j] != "4" && pole2[i, j] != "3" && pole2[i, j] != "2" && pole2[i, j] != "1") pole2[i, j] = "~";
                }
            }
        }
        public void Print()
        {
            for (int i = 0; i < size1; i++)
            {
                if (isfirst == true)
                {
                    dataGridView1.Enabled = false;
                    dataGridView2.Enabled = true;
                    for (int j = 0; j < size2; j++)
                    {
                        if (pole1[i, j] == "#") dataGridView1.Rows[i].Cells[j].Value = "#";
                        else if (pole_bool1[i, j] && (pole1[i, j] == "4" || pole1[i, j] == "3" || pole1[i, j] == "2" || pole1[i, j] == "1"))
                        {
                            dataGridView1.Rows[i].Cells[j].Style.BackColor = Color.Red;
                            dataGridView1.Rows[i].Cells[j].Value = pole1[i, j];
                        }
                        else dataGridView1.Rows[i].Cells[j].Value = pole1[i, j];
                    }
                    for (int j = 0; j < size2; j++)
                    {
                        if (pole_bool2[i, j])
                        {
                            if (pole2[i, j] == "~")
                            {
                                pole2[i, j] = "#";
                                dataGridView2.Rows[i].Cells[j].Value = pole2[i, j];
                            }
                            else if (pole2[i, j] != "~" && pole2[i, j] != "#")
                            {
                                dataGridView2.Rows[i].Cells[j].Style.BackColor = Color.Red;
                                dataGridView2.Rows[i].Cells[j].Value = pole2[i, j];
                            }
                            else if (pole2[i, j] == "#") dataGridView2.Rows[i].Cells[j].Value = "#";
                        }
                        else dataGridView2.Rows[i].Cells[j].Value = "~";
                    }
                }
                else
                {
                    dataGridView1.Enabled = true;
                    dataGridView2.Enabled = false;
                    for (int j = 0; j < size2; j++)
                    {
                        if (pole_bool1[i, j])
                        {
                            if (pole1[i, j] == "~")
                            {
                                pole1[i, j] = "#";
                                dataGridView1.Rows[i].Cells[j].Value = pole1[i, j];
                            }
                            else if (pole1[i, j] != "~" && pole1[i, j] != "#")
                            {
                                dataGridView1.Rows[i].Cells[j].Style.BackColor = Color.Red;
                                dataGridView1.Rows[i].Cells[j].Value = pole1[i, j];
                            }
                            else if (pole1[i, j] == "#") dataGridView1.Rows[i].Cells[j].Value = "#";
                        }
                        else dataGridView1.Rows[i].Cells[j].Value = "~";
                    }
                    for (int j = 0; j < size2; j++)
                    {
                        if (pole2[i, j] == "#") dataGridView2.Rows[i].Cells[j].Value = "#";
                        else if (pole_bool2[i, j] && (pole2[i, j] == "4" || pole2[i, j] == "3" || pole2[i, j] == "2" || pole2[i, j] == "1"))
                        {
                            dataGridView2.Rows[i].Cells[j].Style.BackColor = Color.Red;
                            dataGridView2.Rows[i].Cells[j].Value = pole2[i, j];
                        }
                        else dataGridView2.Rows[i].Cells[j].Value = pole2[i, j];
                    }
                }
            }
        }
        public void PrintPrivate()
        {
            dataGridView1.Enabled = false;
            dataGridView2.Enabled = false;
            for (int i = 0; i < size1; i++)
            {
                Console.Write($"  {i}  |");
                for (int j = 0; j < size2; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = "~";
                    dataGridView2.Rows[i].Cells[j].Value = "~";
                    dataGridView1.Rows[i].Cells[j].Style.BackColor = Color.Empty;
                    dataGridView2.Rows[i].Cells[j].Style.BackColor = Color.Empty;
                }
            }
        }
        public void PrintPublic()
        {
            dataGridView1.Enabled = false;
            dataGridView2.Enabled = false;
            for (int i = 0; i < size1; i++)
            {
                for (int j = 0; j < size2; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = pole1[i, j];
                    dataGridView2.Rows[i].Cells[j].Value = pole2[i, j];
                }
            }
        }
        public void WinOrLose()
        {
            if (cnt_kletki_korab2 == 20)
            {
                gameOver = true;
                PrintPublic();
                labelWin.Text = "Игрок №1 выиграл";
                labelWin.Visible = true;
                labelEche.Visible = true;
                buttonNo.Visible = true;
                buttonYes.Visible = true;
            }
            else if (cnt_kletki_korab1 == 20)
            {
                gameOver = true;
                PrintPublic();
                labelWin.Text = "Игрок №2 выиграл";
                labelWin.Visible = true;
                labelEche.Visible = true;
                buttonNo.Visible = true;
                buttonYes.Visible = true;
            }
            else if (cnt_kletki_korab1 != 20 && cnt_kletki_korab2 != 20)
            {
                if (isTwoAtaka == true)
                {
                    Print();
                }
                else
                {
                    Print();
                    if (isfirst == true) isfirst = false;
                    else isfirst = true;
                    if (cntPrin == cntPered - 1) buttonPrin.Visible = true;
                    else buttonPered.Visible = true;
                }
            }
        }
        private void dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !gameOver)
            {
                if (!pole_bool1[e.RowIndex, e.ColumnIndex])
                {
                    pole_bool1[e.RowIndex, e.ColumnIndex] = true;
                    if (pole1[e.RowIndex, e.ColumnIndex] == "4" || pole1[e.RowIndex, e.ColumnIndex] == "3" || pole1[e.RowIndex, e.ColumnIndex] == "2" || pole1[e.RowIndex, e.ColumnIndex] == "1")
                    {
                        cnt_kletki_korab1++;
                        isTwoAtaka = true;
                    }
                    else
                    {
                        isTwoAtaka = false;
                        dataGridView1.Enabled = false;
                    }
                    WinOrLose();
                }
            }
        }
        private void dgv2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !gameOver)
            {
                if (!pole_bool2[e.RowIndex, e.ColumnIndex])
                {
                    pole_bool2[e.RowIndex, e.ColumnIndex] = true;
                    if (pole2[e.RowIndex, e.ColumnIndex] == "4" || pole2[e.RowIndex, e.ColumnIndex] == "3" || pole2[e.RowIndex, e.ColumnIndex] == "2" || pole2[e.RowIndex, e.ColumnIndex] == "1")
                    {
                        cnt_kletki_korab2++;
                        isTwoAtaka = true;
                    }
                    else
                    {
                        isTwoAtaka = false;
                        dataGridView2.Enabled = false;
                    }
                    WinOrLose();
                }
            }
        }
    }
}
