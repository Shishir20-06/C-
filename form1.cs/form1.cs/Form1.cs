namespace form1.cs
{
    public partial class Form1 : Form
    {
        private object radioButton1;

        public Form1()
        {
            InitializeComponent();
        }
        private void btnImage_Click(object sender,EventArgs e)
        {
            string message = "You selected: ";
            if (ListBox1.SelectedItem != null)
                message += ListBox1.SelectedItem.ToString();
            if (checkBox1.Checked)
                message += checkBox1.Text=",";
            if (checkBox2.Checked)
                message += checkBox2.Text=",";
            if (radioButton1.Checked)
                message += cs.radioButton1.Text;
            if (radioButton2.Checked)
                message+=radioButton2.Text;

            MessageBox.Show(message,"Selection Summary");
        }
        
    }
}
