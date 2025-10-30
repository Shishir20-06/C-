using System;
using System.Windows.Forms;

namespace form2.cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            trackBar1.Minimum = 0;
            trackBar1.Maximum = 100;
            trackBar1.TickFrequency = 10;
            trackBar1.Value = 0;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
            trackBar1.Scroll += TrackBar1_Scroll;
            button1.Click += Button1_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            progressBar1.Value=TrackBar1.Value;
            Label1.Text = "Progress Value: "+trackBar1.Value.ToString();
        }
        private void Button1_Click(object sender,EventArgs e)
        {
            MessageBox.Show("Current Progress Value is: " + progressBar1.Value);
        }
    }
}
