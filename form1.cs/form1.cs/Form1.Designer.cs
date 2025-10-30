namespace form1.cs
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
            button1 = new Button();
            Male = new RadioButton();
            Female = new RadioButton();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            Apple = new ListBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(281, 332);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Click Me";
            button1.UseVisualStyleBackColor = true;
            // 
            // Male
            // 
            Male.AutoSize = true;
            Male.Location = new Point(52, 289);
            Male.Name = "Male";
            Male.Size = new Size(63, 24);
            Male.TabIndex = 2;
            Male.TabStop = true;
            Male.Text = "male";
            Male.UseVisualStyleBackColor = true;
            // 
            // Female
            // 
            Female.AutoSize = true;
            Female.Location = new Point(52, 319);
            Female.Name = "Female";
            Female.Size = new Size(76, 24);
            Female.TabIndex = 3;
            Female.TabStop = true;
            Female.Text = "female";
            Female.UseVisualStyleBackColor = true;
            Female.CheckedChanged += Female_CheckedChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(52, 260);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(67, 24);
            checkBox1.TabIndex = 4;
            checkBox1.Text = "Sport";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(52, 230);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(69, 24);
            checkBox2.TabIndex = 6;
            checkBox2.Text = "Music";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // Apple
            // 
            Apple.FormattingEnabled = true;
            Apple.Items.AddRange(new object[] { "Apple", "Banana ", "Orange" });
            Apple.Location = new Point(50, 23);
            Apple.Name = "Apple";
            Apple.Size = new Size(150, 104);
            Apple.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(443, 69);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(252, 153);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(Apple);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(Female);
            Controls.Add(Male);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private RadioButton Male;
        private RadioButton Female;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private ListBox Apple;
        private PictureBox pictureBox1;
    }
}
