using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Registration
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string email = textBox2.Text;
            string phone = textBox3.Text;
            string gender;
            if (radioButton1.Checked)
                gender = "Male";
            else
                gender = "Female";
            string ed = listBox1.Text;
            String s = "Hi  " + name + "\nYour Email is " + email + "\nYour Phone number is " + phone + "\nYour are " + gender + "\nYour Education Level is " + ed;
            MessageBox.Show(s,"Your Data"  , MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            listBox1.ClearSelected();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
