using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nikola_s23621688_2b
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            label2.Text = "";
            
            string input = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Моля, въведи числа (0–100), разделени с интервали/запетаи.");
                return;
            }
            
            string[] parts = input.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            
            var numbers = parts
                .Select(p => int.TryParse(p, out int n) ? n : -1)
                .Where(n => n >= 0 && n <= 100);
            
            var unique = numbers.Distinct().OrderBy(x => x);
           
            foreach (var x in unique)
                listBox1.Items.Add(x);
            
            label2.Text = $"Брой уникални: {listBox1.Items.Count}";
        }
    }
    
}
