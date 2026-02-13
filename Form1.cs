using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prakt11_3_Gaitov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        public void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "") 
                {
                    if (Convert.ToInt32(textBox1.Text) > 0 && Convert.ToInt32(textBox2.Text) > 0 && Convert.ToInt32(textBox3.Text) > 0)
                    {
                        Robot robot1 = new Robot();
                        Robot robot2 = new Robot();
                        Robot robot3 = new Robot();
                        robot1.Kollife_1 = Convert.ToInt32(textBox1.Text);
                        robot2.Kollife_2 = Convert.ToInt32(textBox2.Text);
                        robot3.Kollife_3 = Convert.ToInt32(textBox3.Text);
                        listBox1.Items.Add(robot1.Kollife_1);
                        listBox1.Items.Add(robot2.Kollife_2);
                        listBox1.Items.Add(robot3.Kollife_3);
                        textBox1.ReadOnly = true;
                        textBox2.ReadOnly = true;
                        textBox3.ReadOnly = true;
                        textBox1.Text = "Количество жизней робота_1 в начале игры - " + Convert.ToString(listBox1.Items[0]);
                        textBox2.Text = "Клоичество жизней робота_2 в начале игры - " + Convert.ToString(listBox1.Items[1]);
                        textBox3.Text = "Клоичество жизней робота_3 в начале игры - " + Convert.ToString(listBox1.Items[2]);
                        button1.Enabled = false;
                        button2.Visible = true;
                        button3.Visible = true;
                    }
                    else MessageBox.Show("Числа не могут отрицательными", "Ошибка");
                }
                else MessageBox.Show("Заполните все поля", "Ошибка");
            }
            catch
            {
                MessageBox.Show("Вы ввели не число", "Ошибка");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            Robot robot1 = new Robot();
            Robot robot2 = new Robot();
            Robot robot3 = new Robot();
            robot1.Kollife_1 = Convert.ToInt32(listBox1.Items[0]);
            robot2.Kollife_2 = Convert.ToInt32(listBox1.Items[1]);
            robot3.Kollife_3 = Convert.ToInt32(listBox1.Items[2]);
            if (radioButton1.Checked)
            {
                robot1.Kollife_1 = robot1.Kollife_1 / 2;
                robot2.Kollife_2 += 30;
                robot3.Kollife_3 += 30;
            }
            else if (radioButton2.Checked)
            {
                robot2.Kollife_2 = robot2.Kollife_2 / 2;
                robot1.Kollife_1 += 30;
                robot3.Kollife_3 += 30;
            }
            else if (radioButton3.Checked)
            {
                robot3.Kollife_3 = robot3.Kollife_3 / 2;
                robot1.Kollife_1 += 30;
                robot2.Kollife_2 += 30;
            }
            else MessageBox.Show("Ошибка, не выбран робот");
            label2.Text = $"Здоровье 1 робота - {robot1.Kollife_1}";
            label3.Text = $"Здоровье 2 робота - {robot2.Kollife_2}";
            label4.Text = $"Здоровье 3 робота - {robot3.Kollife_3}";
            listBox1.Items[0] = robot1.Kollife_1;
            listBox1.Items[1] = robot2.Kollife_2;
            listBox1.Items[2] = robot3.Kollife_3;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            Robot robot1 = new Robot();
            Robot robot2 = new Robot();
            Robot robot3 = new Robot();
            robot1.Kollife_1 = Convert.ToInt32(listBox1.Items[0]);
            robot2.Kollife_2 = Convert.ToInt32(listBox1.Items[1]);
            robot3.Kollife_3 = Convert.ToInt32(listBox1.Items[2]);
            if (radioButton1.Checked)
            {
                robot1.Kollife_1 = robot1.Kollife_1 / 100 * 70;
                robot2.Kollife_2 += 20;
                robot3.Kollife_3 += 20;
            }
            else if (radioButton2.Checked)
            {
                robot2.Kollife_2 = robot2.Kollife_2 / 100 * 70;
                robot1.Kollife_1 += 20;
                robot3.Kollife_3 += 20;
            }
            else if (radioButton3.Checked)
            {
                robot3.Kollife_3 = robot3.Kollife_3 / 100 * 70;
                robot1.Kollife_1 += 20;
                robot2.Kollife_2 += 20;
            }
            else MessageBox.Show("Ошибка, не выбран робот");
            label2.Text = $"Здоровье 1 робота - {robot1.Kollife_1}";
            label3.Text = $"Здоровье 2 робота - {robot2.Kollife_2}";
            label4.Text = $"Здоровье 3 робота - {robot3.Kollife_3}";
            listBox1.Items[0] = robot1.Kollife_1;
            listBox1.Items[1] = robot2.Kollife_2;
            listBox1.Items[2] = robot3.Kollife_3;
        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
