using System;
using System.Diagnostics;
using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;

public class ReactionTimeForm :
{
    // Enum to manage the different states of the game
    private enum GameState
    {
        Idle,           // Waiting to start a new game
        WaitingForGreen,// User has clicked, waiting for the random delay
        TestInProgress, // Screen is green, stopwatch is running
        Result          // Clicked on green, showing the result
    }

    // UI Controls
    private Label instructionLabel;

    // Game Logic Components
    private GameState currentState;
    private Timer waitTimer;
    private Stopwatch reactionStopwatch;
    private Random random;

    // Constructor
    public ReactionTimeForm()
    {
        // --- Form Setup ---
        this.Text = "Reaction Time Test";
        this.Size = new Size(600, 400);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(220, 53, 69); // A shade of red

        // --- Label Setup ---
        instructionLabel = new Label
        {
            Text = "Click anywhere to start",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill // Make the label fill the entire form
        };
        this.Controls.Add(instructionLabel);

        // --- Game Logic Initialization ---
        random = new Random();
        reactionStopwatch = new Stopwatch();
        waitTimer = new Timer();
        waitTimer.Tick += OnWaitTimerTick; // Event handler for when the timer finishes

        // Set the initial game state
        currentState = GameState.Idle;

        // --- Event Handlers ---
        // We can handle clicks on both the form and the label to make it user-friendly
        this.Click += OnUserClick;
        instructionLabel.Click += OnUserClick;
    }

    /// <summary>
    /// Handles all user clicks on the form/label. The behavior depends on the current game state.
    /// </summary>
    private void OnUserClick(object sender, EventArgs e)
    {
        switch (currentState)
        {
            // If the game is idle or showing a result, a click starts a new test
            case GameState.Idle:
            case GameState.Result:
                StartWaitPhase();
                break;

            // If the user clicks while waiting for green, it's a false start
            case GameState.WaitingForGreen:
                FalseStart();
                break;

            // If the screen is green, the user has reacted successfully
            case GameState.TestInProgress:
                StopTestAndShowResult();
                break;
        }
    }

    /// <summary>
    /// Starts the "waiting for green" phase of the game.
    /// </summary>
    private void StartWaitPhase()
    {
        currentState = GameState.WaitingForGreen;
        this.BackColor = Color.FromArgb(220, 53, 69); // Red color
        instructionLabel.Text = "Wait for green...";

        // Set a random delay between 2 to 6 seconds
        waitTimer.Interval = random.Next(2000, 6000);
        waitTimer.Start();
    }

    /// <summary>
    /// Handles the "Too Soon" click scenario.
    /// </summary>
    private void FalseStart()
    {
        waitTimer.Stop(); // Stop the timer since the user clicked too early
        currentState = GameState.Result;
        this.BackColor = Color.FromArgb(0, 123, 255); // Blue color for results
        instructionLabel.Text = "Too soon!\nClick to try again.";
    }

    /// <summary>
    // This event fires when the waitTimer's interval has elapsed.
    /// </summary>
    private void OnWaitTimerTick(object sender, EventArgs e)
    {
        waitTimer.Stop();
        StartReactionTest();
    }

    /// <summary>
    /// Starts the actual reaction test by turning the screen green.
    /// </summary>
    private void StartReactionTest()
    {
        currentState = GameState.TestInProgress;
        this.BackColor = Color.FromArgb(40, 167, 69); // Green color
        instructionLabel.Text = "CLICK!";

        // Start the stopwatch to measure reaction time
        reactionStopwatch.Restart();
    }

    /// <summary>
    /// Stops the test, measures the time, and displays it.
    /// </summary>
    private void StopTestAndShowResult()
    {
        reactionStopwatch.Stop();
        long reactionTime = reactionStopwatch.ElapsedMilliseconds;

        currentState = GameState.Result;
        this.BackColor = Color.FromArgb(0, 123, 255); 
        instructionLabel.Text = $"Your reaction time: {reactionTime} ms\nClick to play again.";
    }

   
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new ReactionTimeForm());
    }
}
