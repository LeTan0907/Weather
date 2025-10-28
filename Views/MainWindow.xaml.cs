using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Weather.ViewModels;

namespace Weather.Views
{
    public partial class MainWindow : Window
    {
        private readonly WeatherViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new WeatherViewModel();
            DataContext = _viewModel;

            Loaded += async (s, e) =>
            {
                await _viewModel.LoadWeatherAsync("ho-chi-minh");
            };
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // this.DragMove(); nếu muốn kéo window
        }

        private void textSearch_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Xử lý click vào TextBlock Search
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var vm = DataContext as WeatherViewModel;
            vm?.FilterCities(txtSearch.Text);
        }
        private async void lstSuggestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstSuggestions.SelectedItem == null) return;

            string city = lstSuggestions.SelectedItem.ToString();
            txtSearch.Text = city;

            var vm = DataContext as WeatherViewModel;
            vm.IsCityListVisible = false; // ẩn gợi ý

            await vm.LoadWeatherAsync(city); // gọi API WeatherAPI để load dữ liệu
        }

    }
}
