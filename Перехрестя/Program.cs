using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class TrafficSimulationForm : Form
    {
        private Timer timer;
        private List<Car> cars;
        private TrafficLight verticalLight;
        private TrafficLight horizontalLight;
        private Random random;
        private int spawnCounter;

        // Константи
        private const int ROAD_WIDTH = 80;
        private const int LANE_WIDTH = 40;
        private const int INTERSECTION_SIZE = 200;

        public TrafficSimulationForm()
        {
            this.Text = "Рух машин на перехресті";
            this.Size = new Size(800, 800);
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;

            random = new Random();
            cars = new List<Car>();

            verticalLight = new TrafficLight(true);
            horizontalLight = new TrafficLight(false);

            timer = new Timer();
            timer.Interval = 30; // ~33 FPS
            timer.Tick += Timer_Tick;
            timer.Start();

            spawnCounter = 0;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            verticalLight.Update();
            horizontalLight.Update();
            spawnCounter++;
            if (spawnCounter > 60)
            {
                SpawnCar();
                spawnCounter = 0;
            }

            for (int i = cars.Count - 1; i >= 0; i--)
            {
                cars[i].Update(cars, verticalLight, horizontalLight);

                if (cars[i].X < -50 || cars[i].X > this.ClientSize.Width + 50 ||
                    cars[i].Y < -50 || cars[i].Y > this.ClientSize.Height + 50)
                {
                    cars.RemoveAt(i);
                }
            }

            this.Invalidate();
        }

        private void SpawnCar()
        {
            int direction = random.Next(4);
            Point position;
            int dir = direction;

            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            switch (direction)
            {
                case 0:
                    position = new Point(centerX - LANE_WIDTH / 2, -30);
                    break;
                case 1:
                    position = new Point(centerX + LANE_WIDTH / 2, this.ClientSize.Height + 30);
                    break;
                case 2:
                    position = new Point(-30, centerY + LANE_WIDTH / 2);
                    break;
                case 3:
                    position = new Point(this.ClientSize.Width + 30, centerY - LANE_WIDTH / 2);
                    break;
                default:
                    position = new Point(0, 0);
                    break;
            }

            Color carColor = GetRandomCarColor();
            cars.Add(new Car(position.X, position.Y, dir, carColor));
        }

        private Color GetRandomCarColor()
        {
            Color[] colors = { Color.Red, Color.Blue, Color.Green, Color.Yellow,
                             Color.Orange, Color.Purple, Color.Cyan, Color.White };
            return colors[random.Next(colors.Length)];
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            g.FillRectangle(Brushes.DarkGreen, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            g.FillRectangle(Brushes.DarkGray, 0, centerY - ROAD_WIDTH, this.ClientSize.Width, ROAD_WIDTH * 2);
            g.FillRectangle(Brushes.DarkGray, centerX - ROAD_WIDTH, 0, ROAD_WIDTH * 2, this.ClientSize.Height);

            DrawRoadMarkings(g, centerX, centerY);
            DrawTrafficLight(g, centerX - 100, centerY - 100, verticalLight);
            DrawTrafficLight(g, centerX + 100, centerY + 100, verticalLight);
            DrawTrafficLight(g, centerX - 100, centerY + 100, horizontalLight);
            DrawTrafficLight(g, centerX + 100, centerY - 100, horizontalLight);

            foreach (var car in cars)
            {
                car.Draw(g);
            }

            string info = $"Машин: {cars.Count}\n";
            info += $"Світловор 1: {verticalLight.CurrentState}\n";
            info += $"Світлофор 2: {horizontalLight.CurrentState}";

            g.FillRectangle(new SolidBrush(Color.FromArgb(200, 0, 0, 0)), 10, 10, 250, 70);
            g.DrawString(info, new Font("Arial", 10), Brushes.White, 20, 20);
        }

        private void DrawRoadMarkings(Graphics g, int centerX, int centerY)
        {
            Pen yellowPen = new Pen(Color.Yellow, 3);
            Pen whitePen = new Pen(Color.White, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };

            g.DrawLine(yellowPen, 0, centerY, centerX - INTERSECTION_SIZE / 2, centerY);
            g.DrawLine(yellowPen, centerX + INTERSECTION_SIZE / 2, centerY, this.ClientSize.Width, centerY);
            g.DrawLine(yellowPen, centerX, 0, centerX, centerY - INTERSECTION_SIZE / 2);
            g.DrawLine(yellowPen, centerX, centerY + INTERSECTION_SIZE / 2, centerX, this.ClientSize.Height);
        }

        private void DrawTrafficLight(Graphics g, int x, int y, TrafficLight light)
        {
            g.FillRectangle(Brushes.Black, x - 10, y - 30, 20, 70);
            g.DrawRectangle(Pens.Gray, x - 10, y - 30, 20, 70);

            Color redColor = light.CurrentState == LightState.Red ? Color.Red : Color.DarkRed;
            Color yellowColor = light.CurrentState == LightState.Yellow ? Color.Yellow : Color.DarkGoldenrod;
            Color greenColor = light.CurrentState == LightState.Green ? Color.Lime : Color.DarkGreen;

            g.FillEllipse(new SolidBrush(redColor), x - 7, y - 25, 14, 14);
            g.FillEllipse(new SolidBrush(yellowColor), x - 7, y - 5, 14, 14);
            g.FillEllipse(new SolidBrush(greenColor), x - 7, y + 15, 14, 14);
        }
    }

    public enum LightState { Red, Yellow, Green }

    public class TrafficLight
    {
        public LightState CurrentState { get; private set; }
        private int timer;
        private int redDuration = 180;
        private int yellowDuration = 60;
        private int greenDuration = 180;

        public TrafficLight(bool startGreen)
        {
            CurrentState = startGreen ? LightState.Green : LightState.Red;
            timer = 0;
        }

        public void Update()
        {
            timer++;

            switch (CurrentState)
            {
                case LightState.Green:
                    if (timer >= greenDuration)
                    {
                        CurrentState = LightState.Yellow;
                        timer = 0;
                    }
                    break;
                case LightState.Yellow:
                    if (timer >= yellowDuration)
                    {
                        CurrentState = LightState.Red;
                        timer = 0;
                    }
                    break;
                case LightState.Red:
                    if (timer >= redDuration)
                    {
                        CurrentState = LightState.Green;
                        timer = 0;
                    }
                    break;
            }
        }

        public bool CanPass()
        {
            return CurrentState == LightState.Green || CurrentState == LightState.Yellow;
        }
    }

    public class Car
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Direction { get; set; }
        public Color CarColor { get; set; }
        private float speed = 2.5f;
        private const int CAR_WIDTH = 20;
        private const int CAR_HEIGHT = 35;

        public Car(float x, float y, int direction, Color color)
        {
            X = x;
            Y = y;
            Direction = direction;
            CarColor = color;
        }

        public void Update(List<Car> allCars, TrafficLight verticalLight, TrafficLight horizontalLight)
        {
            bool shouldStop = ShouldStopAtLight(verticalLight, horizontalLight);
            bool carAhead = CheckCarAhead(allCars);

            if (!shouldStop && !carAhead)
            {
                switch (Direction)
                {
                    case 0: Y += speed; break;
                    case 1: Y -= speed; break;
                    case 2: X += speed; break;
                    case 3: X -= speed; break;
                }
            }
        }

        private bool ShouldStopAtLight(TrafficLight verticalLight, TrafficLight horizontalLight)
        {
            float intersectionX = 400;
            float intersectionY = 400;
            float stopDistance = 100;

            if (Direction == 0 && Y < intersectionY - stopDistance)
            {
                if (!verticalLight.CanPass() && Y > intersectionY - stopDistance - 50)
                    return true;
            }
            else if (Direction == 1 && Y > intersectionY + stopDistance)
            {
                if (!verticalLight.CanPass() && Y < intersectionY + stopDistance + 50)
                    return true;
            }
            else if (Direction == 2 && X < intersectionX - stopDistance)
            {
                if (!horizontalLight.CanPass() && X > intersectionX - stopDistance - 50)
                    return true;
            }
            else if (Direction == 3 && X > intersectionX + stopDistance)
            {
                if (!horizontalLight.CanPass() && X < intersectionX + stopDistance + 50)
                    return true;
            }

            return false;
        }

        private bool CheckCarAhead(List<Car> allCars)
        {
            float checkDistance = 50;

            foreach (var car in allCars)
            {
                if (car == this || car.Direction != this.Direction)
                    continue;

                float distance = 0;

                switch (Direction)
                {
                    case 0:
                        if (car.Y > Y && car.Y - Y < checkDistance && Math.Abs(car.X - X) < 30)
                            return true;
                        break;
                    case 1:
                        if (car.Y < Y && Y - car.Y < checkDistance && Math.Abs(car.X - X) < 30)
                            return true;
                        break;
                    case 2:
                        if (car.X > X && car.X - X < checkDistance && Math.Abs(car.Y - Y) < 30)
                            return true;
                        break;
                    case 3:
                        if (car.X < X && X - car.X < checkDistance && Math.Abs(car.Y - Y) < 30)
                            return true;
                        break;
                }
            }

            return false;
        }

        public void Draw(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var state = g.Save();
            g.TranslateTransform(X, Y);
            switch (Direction)
            {
                case 0: g.RotateTransform(0); break;
                case 1: g.RotateTransform(180); break;
                case 2: g.RotateTransform(90); break;
                case 3: g.RotateTransform(270); break;
            }

            g.FillRectangle(new SolidBrush(CarColor), -CAR_WIDTH / 2, -CAR_HEIGHT / 2, CAR_WIDTH, CAR_HEIGHT);
            g.DrawRectangle(Pens.Black, -CAR_WIDTH / 2, -CAR_HEIGHT / 2, CAR_WIDTH, CAR_HEIGHT);
            g.FillRectangle(Brushes.LightBlue, -CAR_WIDTH / 2 + 2, -CAR_HEIGHT / 2 + 5, CAR_WIDTH - 4, 10);
            g.FillRectangle(Brushes.LightBlue, -CAR_WIDTH / 2 + 2, CAR_HEIGHT / 2 - 15, CAR_WIDTH - 4, 10);
            g.Restore(state);
        }
    }

    public class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TrafficSimulationForm());
        }
    }
}