using System;
using System.Collections.Generic;
using System.Threading;

using System.Drawing;

public struct Point { public int X; public int Y; public Point(int x, int y) { X = x; Y = y; } }


public class ConsoleCatchingGame
{

    private static int screenWidth = 80;
    private static int screenHeight = 25;

    private static int playerPosition;
    private static string playerAvatar = "P";
    private static int playerSpeed = 2;


    private static List<Point> fallingObjects; 
    private static int score = 0;
    private static int missed = 0;
    private static int objectSpeed = 1; 
    private static int objectSpeedCounter = 0;
    private static int objectCreationFrequency = 25;
    private static int objectCreationCounter = 0;
    private static Random random = new Random();
    private static bool isGameOver = false;

  
    static void Main()
    {

        while (true)
        {
            SetupGame();
            GameLoop();
            DisplayGameOver();

            while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
        }
    }


    private static void SetupGame()
    {
        Console.Title = "Console Catching Game";
        Console.WindowWidth = screenWidth;
        Console.WindowHeight = screenHeight;
        Console.BufferWidth = screenWidth; 
        Console.BufferHeight = screenHeight;
        Console.CursorVisible = false;

        isGameOver = false;
        score = 0;
        missed = 0;


        playerPosition = (screenWidth - playerAvatar.Length) / 2;
        fallingObjects = new List<Point>();

        Console.Clear();
    }


    private static void GameLoop()
    {
        while (!isGameOver)
        {
            HandleInput();


            UpdateGameState();

            DrawScreen();


            Thread.Sleep(50);
        }

    }
    private static void HandleInput()
    {
       
        if (Console.KeyAvailable)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            if (keyInfo.Key == ConsoleKey.LeftArrow && playerPosition > 0)
            {
                playerPosition -= playerSpeed;
            }
            if (keyInfo.Key == ConsoleKey.RightArrow && playerPosition < screenWidth - playerAvatar.Length)
            {
                playerPosition += playerSpeed;
            }
        }
    }


    private static void UpdateGameState()
    {

        objectCreationCounter++;
        if (objectCreationCounter >= objectCreationFrequency)
        {
            objectCreationCounter = 0;
            fallingObjects.Add(new Point(random.Next(0, screenWidth - 1), 0));
        }


        objectSpeedCounter++;
        if (objectSpeedCounter >= objectSpeed)
        {
            objectSpeedCounter = 0;
  
            for (int i = fallingObjects.Count - 1; i >= 0; i--)
            {
                Point obj = fallingObjects[i];
                obj.Y++; 


                if (obj.Y >= screenHeight - 1)
                {
                    missed++;
                    fallingObjects.RemoveAt(i);
                }

                else if (obj.X >= playerPosition && obj.X < playerPosition + playerAvatar.Length && obj.Y == screenHeight - 2)
                {
                    score++;
                    fallingObjects.RemoveAt(i);
                }
                else
                {
                    fallingObjects[i] = obj;
                }
            }
        }

        if (missed >= 5)
        {
            isGameOver = true;
        }
    }


    private static void DrawScreen()
    {
        Console.Clear(); 

        foreach (Point obj in fallingObjects)
        {
            Console.SetCursorPosition(obj.X, obj.Y);
            Console.Write("*");
        }

        Console.SetCursorPosition(playerPosition, screenHeight - 2);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(playerAvatar);
        Console.ResetColor();

        Console.SetCursorPosition(0, 0);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"Score: {score} | Missed: {missed}");
        Console.ResetColor();
    }


    private static void DisplayGameOver()
    {
        Console.Clear();
        string message = "GAME OVER";
        string restartMessage = "Press Enter to Restart";
        Console.SetCursorPosition((screenWidth - message.Length) / 2, screenHeight / 2);
        Console.Write(message);
        Console.SetCursorPosition((screenWidth - restartMessage.Length) / 2, screenHeight / 2 + 1);
        Console.Write(restartMessage);
    }
}

