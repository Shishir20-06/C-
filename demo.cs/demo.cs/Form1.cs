using System;
using System.Drawing;
using System.Windows.Forms;

// This is the main window of your application
public class MainForm : Form
{
    public MainForm()
    {
        // Set up the form's properties
        this.Text = "C# Panel Example";
        this.Size = new Size(400, 300); // Set the window size
        this.StartPosition = FormStartPosition.CenterScreen;

        // Call the method to create and add the panel
        CreateMyPanel();
    }

    private void CreateMyPanel()
    {
        // 1. Create a new Panel instance
        Panel myPanel = new Panel();

        // 2. Set the panel's properties
        myPanel.Location = new Point(20, 20);      // Position on the form (x, y)
        myPanel.Size = new Size(340, 200);         // Width and height of the panel
        myPanel.BackColor = Color.LightBlue;       // Give it a background color to see it
        myPanel.BorderStyle = BorderStyle.FixedSingle; // Add a border

        // 3. Create controls to add INSIDE the panel
        Label myLabel = new Label();
        myLabel.Text = "This label is inside the panel!";
        myLabel.Location = new Point(15, 20);      // Position RELATIVE to the panel
        myLabel.AutoSize = true;

        Button myButton = new Button();
        myButton.Text = "Click Me";
        myButton.Location = new Point(15, 50);     // Position RELATIVE to the panel

        // 4. Add the controls to the Panel's Controls collection
        myPanel.Controls.Add(myLabel);
        myPanel.Controls.Add(myButton);

        // 5. Add the Panel itself to the Form's Controls collection
        this.Controls.Add(myPanel);
    }

    // Main entry point for the application
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
}