using System;
using System.Transactions;
using static System.Console;

namespace BWÜB_BWRR_lösunger
{
    public partial class Form1 : Form
    {

        static int aint = 0;
        static int bint = 0;
        static int cint = 0;

        public Form1()
        {
            InitializeComponent();
            textBoxa.Text = aint.ToString();
            textBoxb.Text = bint.ToString();
        }

        // MenuStipt 
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void resetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aint = 0;
            bint = 0;
            cint = 0;
            textBoxa.Text = aint.ToString();
            textBoxb.Text = aint.ToString();
            ResultText.Text = "";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxchoice.SelectedIndex == 0)
            {
                a.Visible = false;
                b.Visible = false;
                textBoxa.Visible = false;
                textBoxb.Visible = false;
                buttonC.Visible = false;
                Results.Visible = false;
                ResultText.Visible = false;
            }
            if (comboBoxchoice.SelectedIndex == 1)
            {
                a.Visible = true;
                b.Visible = true;
                textBoxa.Visible = true;
                textBoxb.Visible = true;
                buttonC.Visible = true;
                Results.Visible = true;
                ResultText.Visible = true;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void a_Click(object sender, EventArgs e)
        {

        }

        private void textBoxa_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBoxb_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            aint = Int32.Parse(textBoxa.Text);
            bint = Int32.Parse(textBoxb.Text);
            cint = aint + bint;
            ResultText.Text = cint.ToString();
        }

        private void Results_Click(object sender, EventArgs e)
        {

        }
        private void ResultText_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
