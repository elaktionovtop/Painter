using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Painter
{
    public partial class MainWindow : Window
    {
        enum Sizes
        {
            Small = 4, Medium = 8, Large = 12
        }

        Brush brush = Brushes.Black;
        int diameter = (int)Sizes.Medium;
        bool shouldPaint = false;
        bool shouldErase = false;

        public MainWindow()
        {
            InitializeComponent();

            paintCanvas.MouseLeftButtonDown += (s, e) => shouldPaint = true;
            paintCanvas.MouseRightButtonDown += (s, e) => shouldErase = true;
            paintCanvas.MouseLeftButtonUp += (s, e) => shouldPaint = false;
            paintCanvas.MouseRightButtonUp += (s, e) => shouldErase = false;

            red.Checked += (s, e) => brush = Brushes.Red;
            blue.Checked += (s, e) => brush = Brushes.Blue;
            green.Checked += (s, e) => brush = Brushes.Green;
            black.Checked += (s, e) => brush = Brushes.Black;

            small.Checked += (s, e) => diameter = (int)Sizes.Small;
            medium.Checked += (s, e) => diameter = (int)Sizes.Medium;
            large.Checked += (s, e) => diameter = (int)Sizes.Large;

            clear.Click += (s, e) => paintCanvas.Children.Clear();
        }

        void canvasMouseMove(object sender, MouseEventArgs e)
        {
            if(shouldPaint || shouldErase)
            {
                DrawPoint(e.GetPosition(paintCanvas),
                    shouldPaint ? brush : paintCanvas.Background);
            }
        }

        void DrawPoint(Point point, Brush brush)
        {
            Ellipse newPoint = new()
            {
                Width = diameter,
                Height = diameter,
                Fill = brush,
            };
            Canvas.SetLeft(newPoint, point.X);
            Canvas.SetTop(newPoint, point.Y);
            paintCanvas.Children.Add(newPoint);
        }

        void undoPaint(object sender, RoutedEventArgs e)
        {
            int count = paintCanvas.Children.Count;
            if(count > 0)
            {
                paintCanvas.Children.RemoveAt(count - 1);
            }
        }
    }
}