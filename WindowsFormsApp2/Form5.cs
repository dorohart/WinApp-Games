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
    public partial class GameSaper : Form
    {
        private int cnt_mines = 5;
        private const int size_pole_1 = 5;
        private const int size_pole_2 = 5;
        private int xod = 0;
        public string[,] pole = new string[size_pole_1, size_pole_2];
        private bool[,] pole_bool = new bool[size_pole_1, size_pole_2];
        private bool gameOver;

        public GameSaper()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(150, 150);
            labelLose.Visible = false;
            labelWin.Visible = false;
            labelWithButtons.Visible = false;
            buttonNo.Visible = false;
            buttonYes.Visible = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 42;
            dataGridView1.RowCount = size_pole_1;
            dataGridView1.ColumnCount = size_pole_2;
            InitializePole();
            VivodPole();
        }
        public string[,] InitializePole()
        {
            Random rnd = new Random();
            while (cnt_mines > 0)
            {
                int n = rnd.Next(size_pole_1);
                int m = rnd.Next(size_pole_2);
                if (pole[n, m] != "M")
                {
                    pole[n, m] = "M";
                    cnt_mines--;
                }
            }
            for (int i = 0; i < size_pole_1; i++)
            {
                for (int j = 0; j < size_pole_2; j++)
                {
                    if (pole[i, j] != "M")
                    {
                        pole[i, j] = "X";
                    }
                }
            }
            for (int i = 0; i < size_pole_1; i++)
            {
                for (int j = 0; j < size_pole_2; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Style.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                    dataGridView1.Rows[i].Cells[j].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            return pole;
        }
        public string[,] VivodPole()
        {
            for (int i = 0; i < size_pole_1; i++)
            {
                for (int j = 0; j < size_pole_2; j++)
                {
                    if (!gameOver)
                    {
                        int cnt_Round = 0;
                        if (pole_bool[i, j])
                        {
                            if (i != 0 && pole[i - 1, j] == "M")
                            {
                                cnt_Round++;
                            }
                            if (j != 0 && pole[i, j - 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != size_pole_1 - 1 && pole[i + 1, j] == "M")
                            {
                                cnt_Round++;
                            }
                            if (j != size_pole_2 - 1 && pole[i, j + 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != 0 && j != 0 && pole[i - 1, j - 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != 0 && j != size_pole_2 - 1 && pole[i - 1, j + 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != size_pole_1 - 1 && j != 0 && pole[i + 1, j - 1] == "M")
                            {
                                cnt_Round++;
                            }
                            if (i != size_pole_1 - 1 && j != size_pole_2 - 1 && pole[i + 1, j + 1] == "M")
                            {
                                cnt_Round++;
                            }
                            dataGridView1.Rows[i].Cells[j].Value = cnt_Round;
                        }
                        else
                        {
                            if (xod == 19)
                            {
                                dataGridView1.Rows[i].Cells[j].Value = "M";
                                gameOver = true;
                                labelWithButtons.Visible = true;
                                buttonNo.Visible = true;
                                buttonYes.Visible = true;
                            }
                            else if (xod == 20)
                            {
                                labelWin.Visible = true;
                            }
                            else
                            {
                                dataGridView1.Rows[i].Cells[j].Value = "X";
                            }
                        }
                    }
                    else
                    {
                        if (!pole_bool[i, j])
                        {
                            if (pole[i, j] == "M")
                            {
                                dataGridView1.Rows[i].Cells[j].Value = "M";
                            }
                            else
                            {
                                dataGridView1.Rows[i].Cells[j].Value = "X";
                            }
                        }
                        else
                        {
                            if (pole[i, j] == "M")
                            {
                                dataGridView1.Rows[i].Cells[j].Value = "M";
                            }
                            else
                            {
                                int cnt_Round = 0;
                                if (pole_bool[i, j])
                                {
                                    if (i != 0 && pole[i - 1, j] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (j != 0 && pole[i, j - 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != size_pole_1 - 1 && pole[i + 1, j] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (j != size_pole_2 - 1 && pole[i, j + 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != 0 && j != 0 && pole[i - 1, j - 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != 0 && j != size_pole_2 - 1 && pole[i - 1, j + 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != size_pole_1 - 1 && j != 0 && pole[i + 1, j - 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    if (i != size_pole_1 - 1 && j != size_pole_2 - 1 && pole[i + 1, j + 1] == "M")
                                    {
                                        cnt_Round++;
                                    }
                                    dataGridView1.Rows[i].Cells[j].Value = cnt_Round;
                                }
                            }
                        }
                    }
                }
            }
            CheckWin();
            return pole;
        }
        private void CheckWin()
        {
            bool allSafeCellsOpened = true;

            for (int i = 0; i < size_pole_1; i++)
            {
                for (int j = 0; j < size_pole_2; j++)
                {
                    if (pole[i, j] != "M" && !pole_bool[i, j])
                    {
                        allSafeCellsOpened = false;
                        break;
                    }
                }
                if (!allSafeCellsOpened)
                {
                    break;
                }
            }

            if (allSafeCellsOpened)
            {
                gameOver = true;
                labelWin.Visible = true;
                labelWithButtons.Visible = true;
                buttonNo.Visible = true;
                buttonYes.Visible = true;
                labelLose.Visible = false;
            }
        }
        public void Lose(int n, int m)
        {
            if (pole[m, n] == "M")
            {
                gameOver = true;
                pole_bool[m, n] = true;
                VivodPole();
                labelLose.Visible = true;
                labelWithButtons.Visible = true;
                buttonNo.Visible = true;
                buttonYes.Visible = true;
            }
        }
        private void buttonNo_Click(object sender, EventArgs e)
        {
            Hide();
            Menu form1 = new Menu();
            form1.ShowDialog();
            Close();
        }
        private void buttonYes_Click(object sender, EventArgs e)
        {
            gameOver = false;
            cnt_mines = 5;
            xod = 0;
            pole = new string[size_pole_1, size_pole_2];
            pole_bool = new bool[size_pole_1, size_pole_2];
            labelLose.Visible = false;
            labelWin.Visible = false;
            labelWithButtons.Visible = false;
            buttonNo.Visible = false;
            buttonYes.Visible = false;
            InitializePole();
            VivodPole();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !gameOver)
            {
                if (!pole_bool[e.RowIndex, e.ColumnIndex])
                {
                    pole_bool[e.RowIndex, e.ColumnIndex] = true;
                    VivodPole();
                    xod++;
                    Lose(e.ColumnIndex, e.RowIndex);
                }
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
