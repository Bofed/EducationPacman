using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace EducationPacman
{
    public partial class MainWindow : Window
    {
        private enum Cell { Dot, None, Wall };
        private int score;
        private int scoreToWin;
        private int row, col;
        private Cell[,] map;
        private Pos player;
        private Pos[] enemies;
        private Random rnd = new Random();
        DispatcherTimer dispatcherTimer;
            
        private struct Pos
        {
            public int X, Y;

            public Pos(int x, int y) { X = x; Y = y; }
        }

        public MainWindow()
        {
            InitializeComponent();
            GameInitialization();
        }

        private void GameInitialization()
        {
            FillMapWithObjects();
            score = 0;
            scoreToWin = gameField.RowDefinitions.Count * gameField.ColumnDefinitions.Count - 5;
            mainWindow.WindowState = WindowState.Maximized;
            DrawObjects();

            this.KeyDown -= MovePlayer;
            this.KeyDown += MovePlayer;

            dispatcherTimer = new DispatcherTimer();
            dispatcherTimer.Interval = TimeSpan.FromMilliseconds(700);
            dispatcherTimer.Tick += MoveEnemies;
            dispatcherTimer.Start();
        }

        private void FillMapWithObjects()
        {
            row = gameField.RowDefinitions.Count;
            col = gameField.ColumnDefinitions.Count;

            map = new Cell[row, col];

            FillMapWithDots(row, col);
            PlaceCharacters();

        }
        private void FillMapWithDots(int countOfRows, int countOfCols)
        {
            for (int i = 0; i < countOfRows; i++)
            {
                for (int j = 0; j < countOfCols; j++)
                {
                    map[i, j] = Cell.Dot;
                }
            }
        }

        private void PlaceCharacters()
        {
            map[12, 12] = Cell.None;
            map[4, 12] = Cell.None;
            map[5, 11] = Cell.None;
            map[5, 12] = Cell.None;
            map[5, 13] = Cell.None;

            player = new Pos(12, 12);

            enemies = new Pos[]
            {
                new Pos(4,12),
                new Pos(5,11),
                new Pos(5,12),
                new Pos(5,13)
            };
        }

        private void DrawObjects()
        {
            gameField.Children.Clear();

            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    var lbl = new Label
                    {
                        Content = map[i, j] == Cell.Dot ? "•" : "",
                        HorizontalAlignment = HorizontalAlignment.Center
                    };

                    Grid.SetRow(lbl, i);
                    Grid.SetColumn(lbl, j);
                    gameField.Children.Add(lbl);
                }
            }

            DrawEntity(player, "😃");

            foreach (var enemy in enemies)
            {
                DrawEntity(enemy, "👻");
            }
        }

        private void DrawEntity(Pos entity, string text)
        {
            var lbl = new Label
            {
                Content = text,
                HorizontalAlignment = HorizontalAlignment.Center,
                FontSize = 20
            };
            Grid.SetRow(lbl, entity.X);
            Grid.SetColumn(lbl, entity.Y);
            gameField.Children.Add(lbl);
        }

        private void ShowScore()
        {
            ScoreCounter.Content = "Your score: " + score;
            if (score == scoreToWin) GameOver();
        }

        private void MovePlayer(object sender, KeyEventArgs keyEventArgs)
        {
            switch (keyEventArgs.Key)
            {
                case Key.Up:
                    if (player.X - 1 < 0) break;
                    if (map[player.X - 1, player.Y] == Cell.Dot) score++;
                    map[player.X - 1, player.Y] = map[player.X, player.Y];
                    player.X--;
                    break;
                case Key.Down:
                    if (player.X + 1 >= map.GetLength(0)) break;
                    if (map[player.X + 1, player.Y] == Cell.Dot) score++;
                    map[player.X + 1, player.Y] = map[player.X, player.Y];
                    player.X++;
                    break;
                case Key.Left:
                    if (player.Y - 1 < 0) break;
                    if (map[player.X, player.Y - 1] == Cell.Dot) score++;
                    map[player.X, player.Y - 1] = map[player.X, player.Y];
                    player.Y--;
                    break;
                case Key.Right:
                    if (player.Y + 1 >= map.GetLength(1)) break;
                    if (map[player.X, player.Y + 1] == Cell.Dot) score++;
                    map[player.X, player.Y + 1] = map[player.X, player.Y];
                    player.Y++;
                    break;
            }

            CheckPlayerEnemyCollision();
            ShowScore();
            DrawObjects();
        }

        private void MoveEnemies(object sender, EventArgs e)
        {
            for (int i = 0; i < enemies.Length; i++) 
            {
                var dirs = new[] { (1, 0), (0, 1), (-1, 0), (0, -1) };
                var dirChoice = dirs[rnd.Next(4)];

                int newRow = enemies[i].X + dirChoice.Item1;
                int newCol = enemies[i].Y + dirChoice.Item2;

                if (newRow < 0 || newRow >= gameField.RowDefinitions.Count) continue;
                if (newCol < 0 || newCol >= gameField.ColumnDefinitions.Count) continue;

                if (IsEnemyAt(newRow, newCol, i)) continue;

                enemies[i].X = newRow;
                enemies[i].Y = newCol;
            }

            DrawObjects();
        }

        private void CheckPlayerEnemyCollision()
        {
            if  (  (player.X == enemies[0].X && player.Y == enemies[0].Y)
                || (player.X == enemies[1].X && player.Y == enemies[1].Y)
                || (player.X == enemies[2].X && player.Y == enemies[2].Y)
                || (player.X == enemies[3].X && player.Y == enemies[3].Y))
            {
                GameOver();
            }
        }

        private bool IsEnemyAt(int x, int y, int exceptIndex = -1)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                if (i == exceptIndex) continue;

                if (enemies[i].X == x && enemies[i].Y == y)
                    return true;
            }
            return false;
        }

        private void GameOver()
        {
            MessageBox.Show("Game over");
            dispatcherTimer.Stop();
            GameInitialization();
        }
    }
}
