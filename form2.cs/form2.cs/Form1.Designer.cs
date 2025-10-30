namespace form2.cs
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            trackBar1 = new TrackBar();
            progressBar1 = new ProgressBar();
            button1 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(progressBar1);
            groupBox1.Controls.Add(trackBar1);
            groupBox1.Location = new Point(32, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(319, 197);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Control Bar";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(34, 223);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(317, 194);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "information";
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(45, 26);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(176, 56);
            trackBar1.TabIndex = 0;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(45, 79);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(157, 25);
            progressBar1.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(45, 131);
            button1.Name = "button1";
            button1.Size = new Size(101, 32);
            button1.TabIndex = 2;
            button1.Text = "Set value";
            button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button button1;
        private ProgressBar progressBar1;
        private TrackBar trackBar1;
        private GroupBox groupBox2;
    }
}
