using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace KPOlab6
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer animationTimer;
        private FlyingObject ball;
        private List<Obstacle> obstacles;
        private Random random;
        private const int TimerInterval = 16;
        private const int BallSize = 40;
        private const int BallSpeed = 7;
        public Form1()
        {
            InitializeComponent();
            InitializeGame();
            SetupTimer();
        }
        private void InitializeGame()
        {
            random = new Random();
            obstacles = new List<Obstacle>();
            ball = new FlyingObject(
                Width / 2 - BallSize / 2,
                Height / 2 - BallSize / 2,
                BallSize,
                BallSpeed,
                GetRandomDirection()
            );
            CreateObstacles();
            DoubleBuffered = true;
            BackColor = Color.DodgerBlue;
        }
        private void CreateObstacles()
        {
            obstacles.Clear();
            obstacles.Add(new Obstacle(0, -10, Width, 10, false)); 
            obstacles.Add(new Obstacle(0, Height - 35, Width, 10, false)); 
            obstacles.Add(new Obstacle(-10, 0, 10, Height, false));
            obstacles.Add(new Obstacle(Width - 10, 0, 10, Height, false)); 
            obstacles.Add(new Obstacle(100, 100, 200, 20, true));
            obstacles.Add(new Obstacle(800, 200, 20, 150, true)); 
            obstacles.Add(new Obstacle(300, 300, 100, 100, true)); 
            obstacles.Add(new Obstacle(550, 600, 300, 20, true)); 
            obstacles.Add(new Obstacle(1400, 100, 150, 20, true)); 
            obstacles.Add(new Obstacle(1600, 700, 100, 200, true)); 
        }
        private Point GetRandomDirection()
        {
            int dx = random.Next(2) == 0 ? 1 : -1;
            int dy = random.Next(2) == 0 ? 1 : -1;
            return new Point(dx, dy);
        }
        private void SetupTimer()
        {
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = TimerInterval;
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }
        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            ball.Move();
            foreach (var obstacle in obstacles)
            {
                if (ball.CheckCollision(obstacle))
                {
                    ball.HandleCollision(obstacle);
                    break; 
                }
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (ball == null || obstacles == null)
                return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            foreach (var obstacle in obstacles)
            {
                obstacle.Draw(g);
            }
            ball.Draw(g);           
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (obstacles != null && obstacles.Count >= 4)
            {
                UpdateBoundaries();
            }
            if (ball != null)
            {
                int newX = Width / 2 - ball.Bounds.Width / 2;
                int newY = Height / 2 - ball.Bounds.Height / 2;
                ball.SetPosition(newX, newY);
            }
        }
        private void UpdateBoundaries()
        {
            if (obstacles == null || obstacles.Count < 4)
                return;
            obstacles[0] = new Obstacle(0, -10, Width, 10, false);
            obstacles[1] = new Obstacle(0, Height - 35, Width, 10, false);
            obstacles[2] = new Obstacle(-10, 0, 10, Height, false); 
            obstacles[3] = new Obstacle(Width - 10, 0, 10, Height, false);
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (obstacles == null)
            {
                InitializeGame();
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (animationTimer != null)
            {
                animationTimer.Stop();
                animationTimer.Dispose();
                animationTimer = null;
            }
            base.OnFormClosing(e);
        }
        private void Form1_Load(object sender, EventArgs e)
        {            
        }

        public class FlyingObject
        {
            public Rectangle Bounds { get; private set; }
            public Point Direction { get; private set; }
            public int Speed { get; private set; }
            public Color Color { get; set; }

            public FlyingObject(int x, int y, int size, int speed, Point direction)
            {
                Bounds = new Rectangle(x, y, size, size);
                Speed = speed;
                Direction = direction;
                Color = Color.IndianRed;
            }
            public void Move()
            {
                Bounds = new Rectangle(
                    Bounds.X + Direction.X * Speed,
                    Bounds.Y + Direction.Y * Speed,
                    Bounds.Width,
                    Bounds.Height
                );
            }

            public bool CheckCollision(Obstacle obstacle)
            {
                return Bounds.IntersectsWith(obstacle.Bounds);
            }

            public void HandleCollision(Obstacle obstacle)
            {
                Rectangle intersection = Rectangle.Intersect(Bounds, obstacle.Bounds);
                if (intersection.Width > intersection.Height)
                {
                    Direction = new Point(Direction.X, -Direction.Y);
                }
                else
                {
                    Direction = new Point(-Direction.X, Direction.Y);
                }
                Bounds = new Rectangle(
                    Bounds.X + Direction.X * Speed,
                    Bounds.Y + Direction.Y * Speed,
                    Bounds.Width,
                    Bounds.Height
                );
            }
            public void Draw(Graphics g)
            {
                using (Brush brush = new SolidBrush(Color))
                {
                    g.FillEllipse(brush, Bounds);
                    using (Pen pen = new Pen(Color.Black, 2))
                    {
                        g.DrawEllipse(pen, Bounds);
                    }
                    int eyeSize = Bounds.Width / 4;
                    int eyeX = Bounds.X + Bounds.Width / 2 + (Direction.X * Bounds.Width / 3) - eyeSize / 2;
                    int eyeY = Bounds.Y + Bounds.Height / 2 + (Direction.Y * Bounds.Height / 3) - eyeSize / 2;
                    using (Brush eyeBrush = new SolidBrush(Color.Gold))
                    {
                        g.FillEllipse(eyeBrush, eyeX, eyeY, eyeSize, eyeSize);
                    }
                }
            }
            public void SetPosition(int x, int y)
            {
                Bounds = new Rectangle(x, y, Bounds.Width, Bounds.Height);
            }
        }
        public class Obstacle
        {
            public Rectangle Bounds { get; private set; }
            public Color Color { get; set; }
            public bool IsVisible { get; set; }
            public Obstacle(int x, int y, int width, int height, bool isVisible = true)
            {
                Bounds = new Rectangle(x, y, width, height);
                Color = Color.Crimson;
                IsVisible = isVisible;
            }
            public void Draw(Graphics g)
            {
                if (!IsVisible)
                    return;
                using (Brush brush = new SolidBrush(Color))
                {
                    g.FillRectangle(brush, Bounds);                    
                }
                using (Pen pen = new Pen(Color.Black, 2))
                {
                    g.DrawRectangle(pen, Bounds);
                }
            }
        }
    }
}