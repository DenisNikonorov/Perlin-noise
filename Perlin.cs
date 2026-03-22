
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PerlinNoise
{
    public enum NoiseVisualizationType { blackWhite, Colored, Fire, Landscape, };

    internal class Perlin
    {
        private const int kDefaultNoiseSize = 9;
        private const int kGridWidth = 300;

        private double x;
        private double y;
        public double[,] noise = new double[kDefaultNoiseSize, kDefaultNoiseSize];
        public int noiseSize = kDefaultNoiseSize;

        public int precision { get; set; } = 3;
        public Rectangle[,] visual = new Rectangle[kDefaultNoiseSize, kDefaultNoiseSize];

        public Perlin(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public Perlin(double x, double y, int precision)
        {
            this.x = x;
            this.y = y;
            this.precision = precision;
        }

        private static double Lerp(double a, double b, double t)
        {
            return a + t * (b - a);
        }

        private static double SmoothestStep(double t)
        {
            return 0.5 - Math.Cos(t * Math.PI) * 0.5;
        }

        private static double Quintic(double t)
        {
            return t * t * t * (t * (t * 6 - 15) + 10);
        }
        public double[,] Fill(Grid grid)
        {

            this.noiseSize = (grid.gridSize - 1) * precision;
            this.noise = new double[noiseSize, noiseSize];
            this.visual = new Rectangle[noiseSize, noiseSize];

            double cellWidth = kGridWidth / (grid.gridSize - 1);

            for (int i = 0; i < grid.gridSize - 1; i++)
            {
                for (int j = 0; j < grid.gridSize - 1; j++)
                {
                    for (int k = 0; k < precision; k++)
                    {
                        for (int l = 0; l < precision; l++)
                        {
                            double absX = grid.grid[i, j].xPosition + k * (cellWidth / precision) + (cellWidth / precision) / 2;
                            double absY = grid.grid[i, j].yPosition + l * (cellWidth / precision) + (cellWidth / precision) / 2;

                            double cellX = (double)k / (precision);
                            double cellY = (double)l / (precision);

                            Vector v1 = new Vector(), v2 = new Vector(), v3 = new Vector(), v4 = new Vector();

                            v1.CreateVectorFromCoords(grid.grid[i, j].xPosition, grid.grid[i, j].yPosition, absX, absY);
                            v2.CreateVectorFromCoords(grid.grid[i, j + 1].xPosition, grid.grid[i, j + 1].yPosition, absX, absY - 1);
                            v3.CreateVectorFromCoords(grid.grid[i + 1, j].xPosition, grid.grid[i + 1, j].yPosition, absX - 1, absY);
                            v4.CreateVectorFromCoords(grid.grid[i + 1, j + 1].xPosition, grid.grid[i + 1, j + 1].yPosition, absX - 1, absY - 1);

                            double scalar1 = (v1 * grid.grid[i, j]) / (cellWidth);
                            double scalar2 = (v2 * grid.grid[i, j + 1]) / (cellWidth);
                            double scalar3 = (v3 * grid.grid[i + 1, j]) / (cellWidth);
                            double scalar4 = (v4 * grid.grid[i + 1, j + 1]) / (cellWidth);

                            double pointX = Quintic(cellX);
                            double pointY = Quintic(cellY);

                            double result = Lerp(Lerp(scalar1, scalar3, pointX), Lerp(scalar2, scalar4, pointX), pointY);
                            this.noise[i * precision + k, j * precision + l] = result;
                        }
                    }
                }
            }
            return noise;
        }

        public void CreateVisualization(Canvas canvas, Grid grid, NoiseVisualizationType type)
        {
            double cellWidth = 300 / (grid.gridSize - 1);
            double rectSize = cellWidth / precision;

            for (int i = 0; i < noiseSize; i++)
            {
                for (int j = 0; j < noiseSize; j++)
                {
                    double noiseValue = noise[i, j];
                    Brush rectFill = GetColorFromNoise(noiseValue);

                    switch (type)
                    {
                        case NoiseVisualizationType.blackWhite:
                            break;
                        case NoiseVisualizationType.Colored:
                            rectFill = GetRGBColorFromNoise(noiseValue);
                            break;
                        case NoiseVisualizationType.Fire:
                            rectFill = GetFireColor(noiseValue);
                            break;
                        case NoiseVisualizationType.Landscape:
                            rectFill = GetLandscapeFromNoise(noiseValue);
                            break;
                    }

                    Rectangle rect = new Rectangle()
                    {
                        Width = rectSize,
                        Height = rectSize,
                        Fill = rectFill,
                    };

                    Canvas.SetLeft(rect, x + i * rectSize);
                    Canvas.SetTop(rect, y + j * rectSize);

                    visual[i, j] = rect;

                    canvas.Children.Add(rect);
                }
            }
        }

        private Brush GetColorFromNoise(double noiseValue)
        {
            byte intensity = (byte)((noiseValue + 1) * 128);
            return new SolidColorBrush(Color.FromRgb(intensity, intensity, intensity));
        }

        private Brush GetRGBColorFromNoise(double noiseValue)
        {
            double normalized = (noiseValue + 1) / 2;

            byte r, g, b;

            if (normalized < 0.33)
            {
                double t = normalized * 3;
                r = (byte)(t * 128);
                g = 0;
                b = 255;
            }
            else if (normalized < 0.66)
            {
                double t = (normalized - 0.33) * 3;
                r = (byte)(128 + t * 127);
                g = (byte)(t * 255);
                b = (byte)((1 - t) * 255);
            }
            else
            {
                double t = (normalized - 0.66) * 3;
                r = 255;
                g = (byte)((1 - t) * 255);
                b = 0;
            }

            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        private Brush GetFireColor(double noiseValue)
        {
            double normalized = (noiseValue + 1) / 2;

            byte r, g, b;

            if (normalized < 0.2)
            {
                double t = normalized / 0.2;
                r = (byte)(t * 150);
                g = 0;
                b = 0;
            }
            else if (normalized < 0.4)
            {
                double t = (normalized - 0.2) / 0.2;
                r = (byte)(150 + t * 105);
                g = (byte)(t * 80);
                b = 0;
            }
            else if (normalized < 0.7)
            {
                double t = (normalized - 0.4) / 0.3;
                r = 255;
                g = (byte)(80 + t * 120);
                b = (byte)(t * 30);
            }
            else
            {
                double t = (normalized - 0.7) / 0.3;
                r = 255;
                g = (byte)(200 + t * 55);
                b = (byte)(30 + t * 70);
            }

            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        private Brush GetLandscapeFromNoise(double noiseValue)
        {
            double normalized = (noiseValue + 1) / 2;
            byte r, g, b;

            if (normalized < 0.3)
            {
                r = 17;
                g = 11;
                b = 255;
            }
            else if (normalized < 0.4)
            {
                // синий (вода)
                r = 79;
                g = 74;
                b = 255;
            }
            else if (normalized < 0.45)
            {
                r = 125;
                g = 135;
                b = 255;
            }
            else if (normalized < 0.5)
            {
                // желтый (песок)
                r = 241;
                g = 247;
                b = 51;
            }
            else if (normalized < 0.75)
            {
                // зеленый (трава)
                r = 11;
                g = 217;
                b = 0;
            }
            else if (normalized < 0.8)
            {
                // серый (горы)
                r = 168;
                g = 168;
                b = 168;
            }
            else
            {
                // белый (снег)
                r = 250;
                g = 250;
                b = 250;
            }

            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }
    }
}
