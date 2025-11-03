using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace mar_bazii_2
{
    class Program
    {

        static int[] snakeX = new int[200];
        static int[] snakeY = new int[200];
        static int snakLen = 0;
        static int hookX, hookY;
        const int SCREEN_WIDTH = 50;
        const int SCREEN_HEIGHT = 22;
        static int dir = RIGHT;
        static bool IsGameOver = false;
        const int RIGHT = 1;
        const int LEFT = 2;
        const int UP = 3;
        const int DOWN = 4;
        static void Main(string[] args)
        {
            Init();
            CreateHook();
            while (IsGameOver == false)
            {
                DrawSnake();
                Thread.Sleep(100);
                ClearTail();
                MoveSnake();
                ChangeDirection();
                CheckHook();
                CheckGameOver();
            }
            Console.ReadKey();
        }
        private static void CheckGameOver()
        {
            for (int i = 1; i < snakLen; i++)
            {
                if (snakeX[0] == snakeX[i] && snakeY[0] == snakeY[i])
                {
                    IsGameOver = true;
                }
            }
            if (IsGameOver == true)
            {
                //game over
                Console.WriteLine("game over");
                Console.WriteLine("do you want to continue?y/n");
                ConsoleKeyInfo keyInfo = Console.ReadKey();
                if (keyInfo.KeyChar == 'y')
                {
                    Console.Clear();
                    IsGameOver = false;
                    Init();
                    CreateHook();
                }
            }
        }
        private static void CheckHook()
        {
            if (snakeX[0] == hookX && snakeY[0] == hookY)
            {

                snakLen++;

                CreateHook();
            }
        }
        private static void CreateHook()
        {
            Random rand = new Random();
            hookX = rand.Next(1, SCREEN_WIDTH);
            hookY = rand.Next(1, SCREEN_HEIGHT);
            Console.SetCursorPosition(hookX, hookY);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("$");
        }
        private static void ChangeDirection()
        {
            if (Console.KeyAvailable == false) return;
            ConsoleKeyInfo keyInfo = Console.ReadKey();
            if (keyInfo.Key == ConsoleKey.LeftArrow && dir != RIGHT)
            {
                dir = LEFT;
            }
            if (keyInfo.Key == ConsoleKey.RightArrow && dir != LEFT)
            {
                dir = RIGHT;
            }
            if (keyInfo.Key == ConsoleKey.UpArrow && dir != DOWN)
            {
                dir = UP;
            }
            if (keyInfo.Key == ConsoleKey.DownArrow && dir != UP)
            {
                dir = DOWN;
            }
        }
        static void Init()
        {
            Console.SetWindowSize(SCREEN_WIDTH, SCREEN_HEIGHT);
            Console.CursorVisible = false;
            snakLen = 10;
            int x = 20;
            int y = 3;
            for (int i = 0; i < snakLen; i++)
            {
                snakeX[i] = x;
                snakeY[i] = y;
                x = x - 1;
            }
        }
        static void DrawSnake()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            for (int i = 0; i < snakLen; i++)
            {
                Console.SetCursorPosition(snakeX[i], snakeY[i]);
                if (i == 0)
                    Console.Write("+");
                else
                    Console.Write("*");
            }
        }
        static void ClearTail()
        {
            int i = snakLen - 1;
            Console.SetCursorPosition(snakeX[i], snakeY[i]);
            Console.Write(" ");
        }
        static void MoveSnake()
        {

            //حرکت به سمت راست
            if (dir == RIGHT)
            {
                if (snakeX[0] < SCREEN_WIDTH - 1)
                    snakeX[0] = snakeX[0] + 1;
                else
                    snakeX[0] = 0;
            }
            //حرکت به سمت چپ
            if (dir == LEFT)
            {
                if (snakeX[0] > 0)
                    snakeX[0] = snakeX[0] - 1;
                else
                    snakeX[0] = SCREEN_WIDTH - 1;
            }

            if (dir == UP)
            {
                if (snakeY[0] > 0)
                    snakeY[0] = snakeY[0] - 1;
                else
                    snakeY[0] = SCREEN_HEIGHT - 1;
            }

            if (dir == DOWN)
            {
                if (snakeY[0] < SCREEN_HEIGHT - 1)
                    snakeY[0] = snakeY[0] + 1;
                else
                    snakeY[0] = 0;
            }
        }
    }
}

