using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PerlinNoise
{
    internal class Vector
    {
        const int kVectorWidth = 2;
        public double x { get; set; }
        public double y { get; set; }

        public double xPosition {get; set;}
        public double yPosition {get; set;}
        public SolidColorBrush color { get; set; }
        public Line shape;

        public Vector()
        {
            this.x = 0;
            this.y = 0;
            shape = new Line() {};
            this.color = Brushes.Red;
        }

        public Vector(double xPosition, double yPosition, double x, double y)
        {
            this.x = x;
            this.y = y;
            this.xPosition = xPosition;
            this.yPosition = yPosition;
            this.color = Brushes.Red;
            shape = new Line() { X1 = xPosition, Y1 = yPosition, X2 = xPosition + x, Y2 = yPosition + y, StrokeThickness = kVectorWidth, Stroke = this.color };
        }

        public void Normalize()
        {
            double len = Math.Sqrt(x*x + y*y);
            if (len > 0)
            {
                x /= len;
                y /= len;
            }
        }

        public void CreateVectorFromCoords(double x1, double y1, double x2, double y2)
        {
            this.xPosition = x1;
            this.yPosition = y1;
            this.x = x2 - x1;
            this.y = y2 - y1;
            this.shape = new Line() { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, StrokeThickness = kVectorWidth, Stroke = this.color };
        }

        public void draw(Canvas canvas)
        {
            canvas.Children.Add(this.shape);
        }

        public static Vector operator+(Vector lhs, Vector rhs)
        {
            double xPos = lhs.xPosition;
            double yPos = lhs.yPosition;
            double x = lhs.x + rhs.x;
            double y = lhs.y + rhs.y;

            return new Vector(xPos, yPos, x, y);
        }

        public static double operator*(Vector lhs, Vector rhs)
        {
            return lhs.x * rhs.x + lhs.y * rhs.y;
        }
    }
}
