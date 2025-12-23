using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                label1.Text = "からっぽ";
                label1.ForeColor = Color.Yellow;
            }
            else
            {
                CheckText(textBox1.Text);
            }
        }
    
    private void CheckText(string text)
        {
            bool hasYama = text.Contains("山");
            bool hasUmi = text.Contains("海");

            if (hasYama && hasUmi)
            {
                label1.Text = "どちらも含まれている";
                label1.ForeColor = Color.Red;
            }
            else if (hasYama)
            {
                label1.Text = "山が含まれている";
                label1.ForeColor = Color.Green;
            }
            else if (hasUmi)
            {
                label1.Text = "海が含まれている";
                label1.ForeColor = Color.Blue;
            }
            else
            {
                label1.Text = "どちらも含まれてない";
                label1.ForeColor = Color.Black;
            }
        }
    }
}