using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp2
{
    public partial class SortArr : Form
    {
        Arr array;
        public SortArr()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(150, 150);
            labelVvodLength.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            textBox1.Visible = false;
            buttonGenerate.Visible = false;
            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            buttonMaxMin.Visible = false;
            buttonSort.Visible = false;
            buttonSrAriphm.Visible = false;
            dataGridView2.ReadOnly = true;
            dataGridView1.ReadOnly = true;
        }
        private void buttonMenu_Click(object sender, EventArgs e)
        {
            Hide();
            Menu form1 = new Menu();
            form1.ShowDialog();
            Close();
        }
        private void buttonMeLength_Click(object sender, EventArgs e)
        {
            buttonLength.Visible = false;
            buttonMeLength.Visible = false;
            labelVvodLength.Visible = true;
            textBox1.Visible = true;
            buttonGenerate.Visible = true;
        }
        private void buttonLength_Click(object sender, EventArgs e)
        {
            buttonLength.Visible = false;
            buttonMeLength.Visible = false;
            buttonGenerate.Visible = true;
        }
        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            if (textBox1.Visible == true)
            {
                if (uint.TryParse(textBox1.Text, out uint value))
                {
                    array = new Arr(Convert.ToInt32(textBox1.Text));
                    array.InitializeArray();
                    dataGridView1.RowCount = 1;
                    dataGridView1.ColumnCount = array.massiv_.Length;
                    for (int i = 0; i < array.massiv_.Length; i++)
                    {
                        dataGridView1.Rows[0].Cells[i].Style.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        dataGridView1.Rows[0].Cells[i].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dataGridView1.Rows[0].Cells[i].Value = array.massiv_[i];
                    }
                    dataGridView1.ReadOnly = false;
                    textBox1.Enabled = false;
                    label5.Visible = false;
                    dataGridView1.Visible = true;
                    buttonMaxMin.Visible = true;
                    buttonSrAriphm.Visible = true;
                    buttonSort.Visible = true;
                    buttonGenerate.Visible = false;
                    labelVvodLength.Visible = false;
                    textBox1.Visible = false;
                }
                else
                {
                    label5.Visible = true;
                    textBox1.Clear();
                }
            }
            else
            {
                array = new Arr();
                array.InitializeArray();
                dataGridView1.RowCount = 1;
                dataGridView1.ColumnCount = array.massiv_.Length;
                for (int i = 0; i < array.massiv_.Length; i++)
                {
                    dataGridView1.Rows[0].Cells[i].Style.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                    dataGridView1.Rows[0].Cells[i].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dataGridView1.Rows[0].Cells[i].Value = array.massiv_[i];
                }
                dataGridView1.ReadOnly = false;
                dataGridView1.Visible = true;
                buttonMaxMin.Visible = true;
                buttonSrAriphm.Visible = true;
                buttonSort.Visible = true;
                buttonGenerate.Visible = false;
            }
        }
        private void buttonSort_Click(object sender, EventArgs e)
        {
            /*for (int i = 0; i < array.massiv_.Length; i++)
            {
               array.massiv_[i] = int.Parse(dataGridView1.Rows[0].Cells[i].Value.ToString());
            }*/
            array.BubbleSort(array.massiv_);
            dataGridView2.Visible = true;
            dataGridView2.RowCount = 1;
            dataGridView2.ColumnCount = array.massiv_.Length;
            for (int i = 0; i < array.massiv_.Length; i++)
            {
                dataGridView2.Rows[0].Cells[i].Style.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                dataGridView2.Rows[0].Cells[i].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView2.Rows[0].Cells[i].Value = array.massiv_[i];
            }
            buttonSort.Visible = false;
            label4.Visible = true;
            //dataGridView1.ReadOnly = true;
        }
        private void buttonSrAriphm_Click(object sender, EventArgs e)
        {
            double a = array.SrAr(array.massiv_);
            label2.Visible = true;
            label2.Text = $"Среднее арифметическое элементов массива = {a}.";
            buttonSrAriphm.Visible = false;
        }
        private void buttonMaxMin_Click(object sender, EventArgs e)
        {
            int MAX = array.Max(array.massiv_);
            int MIN = array.Min(array.massiv_);
            label3.Visible = true;
            label3.Text = $"Максимальный элемент: {MAX}. Минимальный элемент: {MIN}.";
            HighlightMinMax(dataGridView1);
            buttonMaxMin.Visible = false;
            dataGridView1.ReadOnly = true;
        }
        private void HighlightMinMax(DataGridView dataGridView)
        {
            int maxValue = array.Max(array.massiv_);
            int minValue = array.Min(array.massiv_);
            for (int i = 0; i < dataGridView.ColumnCount; i++)
            {
                if ((int)dataGridView.Rows[0].Cells[i].Value == maxValue)
                {
                    dataGridView.Rows[0].Cells[i].Style.BackColor = Color.Red;
                }
                else if ((int)dataGridView.Rows[0].Cells[i].Value == minValue)
                {
                    dataGridView.Rows[0].Cells[i].Style.BackColor = Color.Red;
                }
            }
            dataGridView1.ReadOnly = true;
        }
    }
    public class Arr
    {
        private int length_;
        public int[] massiv_;
        public Arr()
        {
            length_ = 10;
            massiv_ = new int[length_];
        }
        public Arr(int l)
        {
            length_ = l;
            massiv_ = new int[length_];
        }
        public void InitializeArray()
        {
            Random rnd = new Random();
            for (int i = 0; i < massiv_.Length; i++)
            {
                massiv_[i] = rnd.Next(-100, 100);
            }
        }
        public void BubbleSort(int[] arr)
        {
            for (int i = 1; i < massiv_.Length; i++)
            {
                for (int j = 0; j < massiv_.Length - i; j++)
                {
                    if (massiv_[j] > massiv_[j + 1])
                    {
                        int temp = massiv_[j];
                        massiv_[j] = massiv_[j + 1];
                        massiv_[j + 1] = temp;
                    }
                }
            }
        }
        public int Max(int[] arr)
        {
            int max = -101;
            for (int i = 0; i < massiv_.Length; i++)
            {
                if (massiv_[i] > max)
                {
                    max = massiv_[i];
                }
            }
            return max;
        }
        public int Min(int[] arr)
        {
            int min = 101;
            for (int i = 0; i < massiv_.Length; i++)
            {
                if (massiv_[i] < min)
                {
                    min = massiv_[i];
                }
            }
            return min;
        }
        public double SrAr(int[] arr)
        {
            int ariphm = 0;
            for (int i = 0; i < massiv_.Length; i++)
            {
                ariphm += massiv_[i];
            }
            double res = ariphm / massiv_.Length;
            return res;
        }
    }
}
