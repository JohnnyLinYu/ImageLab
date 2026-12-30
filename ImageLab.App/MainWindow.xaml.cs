using Microsoft.Win32;
using System.IO;
using System.Runtime.InteropServices;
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

namespace ImageLab.App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Parameters parameters;
        public MainWindow()
        {
            InitializeComponent();

            parameters = new Parameters();
        }
        
        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "影像檔案|*.bmp;"
            };
            if(dialog.ShowDialog() != true)
            {
                return;
            }
            try
            {
                parameters.Src.BeginInit();
                parameters.Src.CacheOption = BitmapCacheOption.OnLoad;
                parameters.Src.UriSource = new Uri(dialog.FileName);
                parameters.Src.EndInit();

                SourceImage.Source = parameters.Src;
                ResultImage.Source = null;
                StatusText.Text = $"{System.IO.Path.GetFileName(dialog.FileName)}  {parameters.Src.PixelWidth} x {parameters.Src.PixelHeight}  {parameters.Src.Format}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"無法載入影像：{ex.Message}");
            }
        }
    }
}