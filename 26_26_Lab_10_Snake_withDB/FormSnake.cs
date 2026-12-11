using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Authentication.ExtendedProtection.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _26_26_Lab_10_Snake_withDB
{
    public partial class FormSnake : Form
    {
        DBDataContext db = new DBDataContext();
        private Random random = new Random();
        private int fieldSize = 50; //px
        private Size boardSize = new Size(11, 7); //fields
        private Timer timer;
        private List<Point> snake;//First Head
        private Keys snakeDirection;
        private Point apple;
        private int appleCount;
        public FormSnake()
        {
            InitializeComponent();

            //wyłącza miganie
            DoubleBuffered = true;

            //przestrzeń robocza
            this.ClientSize = new Size(boardSize.Width * fieldSize,
                                       boardSize.Height * fieldSize);
            //rozmiar całego okna
            MinimumSize = Size;
            MaximumSize = Size;

            InitGame();
            Invalidate();
        }

        private void InitGame()
        {
            snake = new List<Point>();
            snake.Add(new Point(boardSize.Width / 2, boardSize.Height));
            snake.Add(new Point(boardSize.Width / 2, boardSize.Height + 1));
            snake.Add(new Point(boardSize.Width / 2, boardSize.Height + 2));
            snakeDirection = Keys.Up;

            generateApple();

            appleCount = 0;

            timer = new Timer();
            timer.Interval = 250;
            timer.Tick += Timer_Tick;
            timer.Start(); //timer.Enabled = true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            Point newHead = Point.Empty;

            switch (snakeDirection)
            {
                case Keys.Up:
                    //snake[0] lub snake.First()
                    newHead = new Point(snake.First().X, snake.First().Y - 1);
                    break;
                case Keys.Down:
                    newHead = new Point(snake.First().X, snake.First().Y + 1);
                    break;
                case Keys.Left:
                    newHead = new Point(snake.First().X - 1, snake.First().Y);
                    break;
                case Keys.Right:
                    newHead = new Point(snake.First().X + 1, snake.First().Y);
                    break;
            }

            if (snake.Contains(newHead) ||
               newHead.X < 0 ||
               newHead.X >= boardSize.Width ||
               newHead.Y < 0 ||
               newHead.Y >= boardSize.Height)
            {
                timer.Stop();

                GameResult result = new GameResult();
                result.Name = "Sebastian";
                result.DateTime = DateTime.Now;
                result.AppleCount = this.appleCount;
                db.GameResults.InsertOnSubmit(result);
                db.SubmitChanges();

                string allResults = "";

                foreach (GameResult res in db.GameResults.OrderByDescending(x => x.AppleCount))
                {
                    allResults += $"{res.AppleCount} - {res.Name} ({res.DateTime.ToLongDateString()} {res.DateTime.ToLongTimeString()})\n";
                }
                MessageBox.Show(allResults, "GameOver!");
                InitGame();
                return;
            }
            snake.Insert(0, newHead);

            if (newHead == apple)
            {
                appleCount++;
                generateApple();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
                //snake.Remove(snake.Last());
            }
            Invalidate();
        }

        private void generateApple()
        {
            do
            {
                apple = new Point(random.Next(boardSize.Width),
                                  random.Next(boardSize.Height));
            } while (snake.Contains(apple));
        }

        private void FormSnake_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.GreenYellow);

            foreach (Point p in snake)
            {
                e.Graphics.FillEllipse(new SolidBrush(Color.DarkOliveGreen),
                                       p.X * fieldSize,
                                       p.Y * fieldSize,
                                       fieldSize,
                                       fieldSize);
            }
            e.Graphics.FillEllipse(new SolidBrush(Color.IndianRed),
                                       apple.X * fieldSize,
                                       apple.Y * fieldSize,
                                       fieldSize,
                                       fieldSize);

            e.Graphics.DrawString($"Score: {appleCount}",
                                  new Font("Arial", fieldSize / 2),
                                  new SolidBrush(Color.Brown),
                                  fieldSize / 2,
                                  fieldSize / 2);
        }

        private void FormSnake_KeyDown(object sender, KeyEventArgs e)
        {
            if (new Keys[] { Keys.Up,
                            Keys.Down,
                            Keys.Left,
                            Keys.Right}.Contains(e.KeyCode))
            {
                snakeDirection = e.KeyCode;
            }
        }
    }
}
