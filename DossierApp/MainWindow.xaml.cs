using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DossierApp
{
    public partial class MainWindow : Window
    {
        private ICollectionView _view;

        // Своё разворачивание окна (у окна без рамки стандартное работает криво)
        private bool _isMaximized;
        private Rect _restoreBounds;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => LoadData();
        }

        // ---------- Заголовок окна ----------

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                ToggleMaximize();
                return;
            }

            // В развёрнутом состоянии окно не перетаскивается
            if (!_isMaximized && e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void Maximize_Click(object sender, RoutedEventArgs e) => ToggleMaximize();

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void ToggleMaximize()
        {
            if (!_isMaximized)
            {
                _restoreBounds = new Rect(Left, Top, Width, Height);
                Rect area = GetWorkArea();

                ResizeMode = ResizeMode.CanMinimize;
                Left = area.Left;
                Top = area.Top;
                Width = area.Width;
                Height = area.Height;

                _isMaximized = true;
                MaxButton.Content = "2"; // значок «Восстановить» в шрифте Marlett
            }
            else
            {
                ResizeMode = ResizeMode.CanResize;
                Left = _restoreBounds.Left;
                Top = _restoreBounds.Top;
                Width = _restoreBounds.Width;
                Height = _restoreBounds.Height;

                _isMaximized = false;
                MaxButton.Content = "1"; // значок «Развернуть»
            }
        }

        // Рабочая область монитора, на котором находится окно (без панели задач)
        private Rect GetWorkArea()
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;
                IntPtr monitor = MonitorFromWindow(hwnd, 2); // MONITOR_DEFAULTTONEAREST

                var info = new MONITORINFO();
                info.cbSize = Marshal.SizeOf<MONITORINFO>();

                if (monitor != IntPtr.Zero && GetMonitorInfo(monitor, ref info))
                {
                    DpiScale dpi = VisualTreeHelper.GetDpi(this);
                    return new Rect(
                        info.rcWork.Left / dpi.DpiScaleX,
                        info.rcWork.Top / dpi.DpiScaleY,
                        (info.rcWork.Right - info.rcWork.Left) / dpi.DpiScaleX,
                        (info.rcWork.Bottom - info.rcWork.Top) / dpi.DpiScaleY);
                }
            }
            catch
            {
                // если что-то пошло не так, берём основной монитор
            }

            return SystemParameters.WorkArea;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);

        [DllImport("user32.dll")]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Досье\n\nУчебная практика, WPF + SQL Server.\nСделано Паршиным Сергеем.",
                "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ---------- Данные ----------

        private void LoadData()
        {
            try
            {
                var list = Database.GetAll();
                _view = CollectionViewSource.GetDefaultView(list);
                PeopleList.ItemsSource = _view;
                CountText.Text = "Записей: " + list.Count;

                if (list.Count > 0)
                    PeopleList.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных.\n\n" +
                    "Проверь строку подключения в файле Database.cs и что скрипт CreateDatabase.sql выполнен.\n\n" +
                    ex.Message,
                    "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_view == null) return;

            string text = SearchBox.Text.Trim();
            _view.Filter = string.IsNullOrEmpty(text)
                ? null
                : o => ((Person)o).FullName.Contains(text, StringComparison.OrdinalIgnoreCase);
        }

        private void PeopleList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PeopleList.SelectedItem is not Person p)
            {
                DossierPanel.Visibility = Visibility.Collapsed;
                EmptyText.Visibility = Visibility.Visible;
                return;
            }

            EmptyText.Visibility = Visibility.Collapsed;
            DossierPanel.Visibility = Visibility.Visible;

            NameText.Text = p.FullName;
            NumberText.Text = p.DossierNumber;
            CrimesControl.ItemsSource = p.CrimesList;
            ShowPhoto(p.PhotoUrl);
        }

        private void ShowPhoto(string url)
        {
            PhotoImage.Source = null;
            if (string.IsNullOrWhiteSpace(url)) return;

            try
            {
                string path = url.Trim();

                // Ссылка из интернета используется как есть,
                // относительный путь считается от папки с программой.
                bool isWeb = path.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                          || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

                if (!isWeb)
                {
                    if (!Path.IsPathRooted(path))
                        path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);

                    if (!File.Exists(path)) return;
                }

                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(path, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                PhotoImage.Source = bmp;
            }
            catch
            {
                // Битая ссылка: останется надпись «Нет фото»
            }
        }
    }
}
