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
    public partial class Form33 : Form
    {
        private int i = 1; 
        private int popitki;
        private int a; 
        private Timer timer;
        private int timeLeft;
        public Form33()
        {
            InitializeComponent();
            labelCorrect.Visible = false; 
            labelChislo.Visible = false;
            labelOtvet.Visible = false; 
            textBox2.Visible = false;
            textBox3.Visible = false;
            labelVivod.Visible = false;
            labelVremya.Visible = false; 
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(150, 150); 
            timer = new Timer();
            timer.Interval = 1000; timer.Tick += Timer_Tick;
        }
        private void buttonOK_Click(object sender, EventArgs e)
        {
            labelCorrect.Visible = false; if (labelChislo.Visible == false)
            {
                if (int.TryParse(textBox1.Text, out popitki) && popitki > 0)
                {
                    labelCorrect.Visible = false;
                    textBox1.Enabled = false; labelChislo.Visible = true;
                    textBox2.Visible = true;
                }
                else
                {
                    labelCorrect.Visible = true; textBox1.Clear();
                }
                return;
            }
            if (labelOtvet.Visible == false && labelChislo.Visible == true)
            {
                if (int.TryParse(textBox2.Text, out a))
                {
                    labelCorrect.Visible = false;
                    textBox2.Enabled = false; labelOtvet.Visible = true;
                    textBox3.Visible = true; labelOtvet.Text = $"Попытка № {i}. Введите ваш ответ (0.00):";
                    timeLeft = 30; labelVremya.Text = $"Осталось {timeLeft} секунд.";
                    labelVremya.Visible = true; // Показываем лейбл
                    timer.Start();
                }
                else
                {
                    labelCorrect.Visible = true;
                    textBox2.Clear();
                }
                return;
            }
            if (labelOtvet.Visible == true)
            {
                if (double.TryParse(textBox3.Text, out double function))
                {
                    timer.Stop(); double result = Class.CalculateFunctionValue(a);
                    if (function == result)
                    {
                        labelVivod.Visible = true; labelVivod.ForeColor = Color.DarkGreen;
                        labelVivod.Text = "Правильно! Вы выиграли!"; buttonOK.Visible = false;
                        textBox3.Enabled = false; labelVremya.Visible = false;
                    }
                    else
                    {
                        if (i == popitki)
                        {
                            labelVivod.Visible = true;
                            labelVivod.Text = $"Неправильно! Вы проиграли! Правильный ответ: {result}"; buttonOK.Visible = false;
                            textBox3.Enabled = false; labelVremya.Visible = false;
                        }
                        else
                        {
                            labelVivod.Visible = true;
                            labelVivod.Text = $"Неправильно! Осталось {popitki - i} попыток."; timeLeft = 30;
                            timer.Start(); if (i <= popitki - 1)
                            {
                                labelOtvet.Text = $"Попытка № {i + 1}. Введите ваш ответ (0.00):";
                            }
                            textBox3.Clear();
                        }
                    }
                    i++;
                }
                else
                {
                    labelCorrect.Visible = true; textBox3.Clear();
                }
            }
        }
        private void buttonMenu_Click(object sender, EventArgs e)
        {
            Hide();
            Menu form1 = new Menu(); form1.ShowDialog();
            Close();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                labelVremya.Text = $"Осталось {timeLeft} секунд.";
            }
            else
            {
                timer.Stop(); labelVivod.Visible = true;
                labelVivod.Text = "Вы проиграли из-за истечения времени!"; buttonOK.Visible = false;
                textBox3.Enabled = false; labelVremya.Visible = false;
            }
        }
        private void Function_Load(object sender, EventArgs e)
        {
        }
        private void Form33_Load(object sender, EventArgs e)
        {
        }
    }
}
public class Class
{
    public static double CalculateFunctionValue(double a)
    {
        return Math.Round((Math.Sin(a) + Math.Tan(2 * a)) / Math.Sqrt(Math.Log(Math.Pow(Math.E, 2), 3)), 2);
    }
}