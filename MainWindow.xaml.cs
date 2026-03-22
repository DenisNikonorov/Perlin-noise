using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace PerlinNoise
{
    public partial class MainWindow : Window
    {
        //[DllImport("kernel32.dll")]
        //static extern bool AllocConsole();

        const double kGridPositionX = 300;
        const double kGridPositionY = 50;
        const int kDefaultgridSize = 4;
        const int kDefaultPerlinPrecision = 10;

        private int gridSize = kDefaultgridSize;
        private int perlinPrecision = kDefaultPerlinPrecision;

        Grid grid = new Grid(kGridPositionX, kGridPositionY, kDefaultgridSize);
        Canvas canvas = new Canvas();
        bool showGrid = true;

        Perlin perlinNoise = new Perlin(kGridPositionX, kGridPositionY, kDefaultPerlinPrecision);
        NoiseVisualizationType visualType = NoiseVisualizationType.blackWhite;

        public MainWindow()
        {
            InitializeComponent();
            //AllocConsole();
            //FillVisualComboBox();

            perlinNoise.Fill(grid);
            perlinNoise.CreateVisualization(canvas, grid, visualType);
            //Console.WriteLine($"Время заполнения 100 раз сетки {grid.gridSize} на {grid.gridSize}: {FillTime(100)}");
            DrawContent();
            FillGridSizeComboBox();
            FillVisualComboBox();
        }

        private void DrawContent()
        {
            canvas.Width = 600;
            canvas.Height = 800;
            this.Content = canvas;

            var parentPanel = newGridButton.Parent as Panel;
            parentPanel?.Children.Remove(newGridButton);
            parentPanel?.Children.Remove(showGridLinesButton);
            parentPanel?.Children.Remove(gridSizeChooseBox);
            parentPanel?.Children.Remove(visualizationTypeChooseBox);
            canvas.Children.Add(newGridButton);
            canvas.Children.Add(showGridLinesButton);
            canvas.Children.Add(gridSizeChooseBox);
            canvas.Children.Add(visualizationTypeChooseBox);

            grid.draw(canvas);
        }

        private void ContentUpdate()
        {
            canvas.Children.Clear();
            canvas.Children.Add(newGridButton);
            canvas.Children.Add(showGridLinesButton);
            canvas.Children.Add(gridSizeChooseBox);
            canvas.Children.Add(visualizationTypeChooseBox);
            perlinNoise.CreateVisualization(canvas, grid, visualType);
            //for (int i = 0; i < 10; ++i)
            //{
            //Console.WriteLine($"Замер {i + 1}: Время заполнения 100 раз сетки {grid.gridSize} на {grid.gridSize}: {FillTime(100)}");
            //}
            if (showGrid) { grid.draw(canvas); }
        }

        private void newGridButton_Click(object sender, RoutedEventArgs e)
        {
            this.grid = new Grid(kGridPositionX,kGridPositionY, gridSize);
            perlinNoise = new Perlin(kGridPositionX, kGridPositionY, perlinPrecision);
            perlinNoise.Fill(grid);
            Console.WriteLine();

            //вывод матрицы значений шума в консоль
            for (int i = 0; i < perlinNoise.noiseSize; ++i)
            {
                for (int j = 0; j < perlinNoise.noiseSize; j++)
                {
                    Console.Write($"{Math.Round(perlinNoise.noise[i, j], 2)}  ");
                }
                Console.WriteLine();
            }

            ContentUpdate();
        }

        private string FillTime(int count)
        {
            string result = string.Empty;
            if (grid.grid != null)
            {
                Stopwatch timer = new Stopwatch();
                timer.Start();
                for (int i = 0; i < count; ++i)
                {
                    perlinNoise.Fill(grid);
                }
                timer.Stop();

                var fillTime = timer.Elapsed;
                result = $"{fillTime.Seconds} s {fillTime.Milliseconds} ms";
            }
            return result;
        }

        private void showGridLinesButton_Click(object sender, RoutedEventArgs e)
        {
            showGrid = !showGrid;
            ContentUpdate();
        }

        private void gridSizeChooseBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (gridSizeChooseBox.SelectedItem is ComboBoxItem selectedItem)
            {
                this.gridSize = (int)selectedItem.Tag;
            }
        }

        private void FillGridSizeComboBox()
        {
            for (int i = 3; i < 10; ++i)
            {
                ComboBoxItem item = new ComboBoxItem();
                item.Content = $"{i - 1} x {i - 1}";
                item.Tag = i;
                gridSizeChooseBox.Items.Add(item);
            }

            gridSizeChooseBox.SelectedIndex = 1;
        }

        private void visualizationTypeChooseBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (visualizationTypeChooseBox.SelectedItem is ComboBoxItem select)
            {
                this.visualType = (NoiseVisualizationType)select.Tag;
                ContentUpdate();
            }
        }

        private void FillVisualComboBox()
        {
            ComboBoxItem blackWhiteItem = new ComboBoxItem();
            blackWhiteItem.Content = "Черно-белый";
            blackWhiteItem.Tag = NoiseVisualizationType.blackWhite;
            visualizationTypeChooseBox.Items.Add(blackWhiteItem);

            ComboBoxItem ColoredItem = new ComboBoxItem();
            ColoredItem.Content = "Разноцветный";
            ColoredItem.Tag = NoiseVisualizationType.Colored;
            visualizationTypeChooseBox.Items.Add(ColoredItem);

            ComboBoxItem FireItem = new ComboBoxItem();
            FireItem.Content = "Огонь";
            FireItem.Tag = NoiseVisualizationType.Fire;
            visualizationTypeChooseBox.Items.Add(FireItem);

            ComboBoxItem LandscapeItem = new ComboBoxItem();
            LandscapeItem.Content = "Ландшафт";
            LandscapeItem.Tag = NoiseVisualizationType.Landscape;
            visualizationTypeChooseBox.Items.Add(LandscapeItem);

            visualizationTypeChooseBox.SelectedIndex = 0;
        }
    }
}