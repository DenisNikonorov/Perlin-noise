using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PerlinNoise
{
    internal class Grid
    {
        private const int kDefaultGridSize = 3;
        public const int kGridWidth = 300;
        public Vector[,] grid;
        private Line[] gridLines = new Line[kDefaultGridSize * kDefaultGridSize + 2]; 
        public double xPosition { get; set; }
        public double yPosition { get; set; }
        public int gridSize { get; set; }

        public Grid(double x, double y)
        {
            this.xPosition = x;
            this.yPosition = y;
            this.grid = new Vector[kDefaultGridSize, kDefaultGridSize];
            for (int i = 0; i < kDefaultGridSize; ++i)
            {
                for (int j = 0; j < kDefaultGridSize; ++j)
                {
                    Random rand = new Random();
                    double angle = rand.Next(0, 7);
                    double vx = 20 * Math.Cos(angle);
                    double vy = 20 * Math.Sin(angle);

                    double vxp = (kGridWidth / kDefaultGridSize) * i + xPosition;
                    double vyp = (kGridWidth / kDefaultGridSize) * j + yPosition;

                    grid[i, j] = new Vector(vxp, vyp, vx, vy);
                }
            } 
        }

        public Grid(double x, double y, int gridSize)
        {
            this.xPosition = x;
            this.yPosition = y;
            this.gridSize = gridSize;

            if (gridSize <= 1)
            {
                throw new ArgumentException("Very small!");
            }

            this.grid = new Vector[gridSize, gridSize];
            Random rand = new Random();

            for (int i = 0; i < gridSize; ++i)
            {
                for (int j = 0; j < gridSize; ++j)
                {
                    double angle = rand.NextDouble() * 2 * Math.PI;
                    double vx = 20 * Math.Cos(angle);
                    double vy = 20 * Math.Sin(angle);

                    double vxp = (kGridWidth / (gridSize - 1)) * i + xPosition;
                    double vyp = (kGridWidth / (gridSize - 1)) * j + yPosition;

                    Vector gridVector = new Vector(vxp, vyp, vx, vy);
                    gridVector.Normalize();
                    this.grid[i, j] = gridVector;
                }
            }

            double cellSize = kGridWidth / (gridSize - 1);
            this.gridLines = new Line[gridSize + gridSize];

            for (int i = 0; i <= gridSize; i++)
            {
                gridLines[i] = new Line()
                {
                    X1 = this.xPosition + i * cellSize,
                    Y1 = this.yPosition,
                    X2 = this.xPosition + i * cellSize,
                    Y2 = this.yPosition + kGridWidth,
                    Stroke = Brushes.Blue,
                    StrokeThickness = 2
                };
            }

            for (int i = 0; i < gridSize; i++)
            {
                int index = gridSize + i;
                gridLines[index] = new Line()
                {
                    X1 = this.xPosition,
                    Y1 = this.yPosition + i * cellSize,
                    X2 = this.xPosition + kGridWidth,
                    Y2 = this.yPosition + i * cellSize,
                    Stroke = Brushes.Blue,
                    StrokeThickness = 2
                };
            }
        }

        public void draw(Canvas canvas)
        {
            foreach(Line x in gridLines) { canvas.Children.Add(x); }
            foreach (Vector x in grid) { canvas.Children.Add(x.shape); }
        }
    }
}
