using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Weather.Models;
using Weather.Services;

namespace Weather.ViewModels
{
    public class WeatherViewModel : INotifyPropertyChanged
    {
        private readonly WeatherService _service = new WeatherService();

        private CurrentWeather _currentWeather;
        public CurrentWeather CurrentWeather
        {
            get => _currentWeather;
            set
            {
                _currentWeather = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<DailyWeather> DailyForecast { get; } = new ObservableCollection<DailyWeather>();

        // 🔹 Thuộc tính cho ô tìm kiếm
        private ObservableCollection<string> _filteredCities;
        public ObservableCollection<string> FilteredCities
        {
            get => _filteredCities;
            set
            {
                _filteredCities = value;
                OnPropertyChanged();
            }
        }

        private bool _isCityListVisible;
        public bool IsCityListVisible
        {
            get => _isCityListVisible;
            set
            {
                _isCityListVisible = value;
                OnPropertyChanged();
            }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterCities(_searchText);
            }
        }

        public WeatherViewModel()
        {
            // 🔹 Khởi tạo danh sách các tỉnh/thành Việt Nam
            FilteredCities = new ObservableCollection<string>(VietnamCities.Cities);
            IsCityListVisible = false;

            // 🔹 Mặc định load TP.HCM khi khởi động
            _ = LoadWeatherAsync("Ho Chi Minh");
        }

        // 🔹 Hàm lọc gợi ý khi nhập
        public void FilterCities(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                FilteredCities.Clear();
                IsCityListVisible = false;
                return;
            }

            var filtered = VietnamCities.Cities
                .Where(c => c.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .Take(10)
                .ToList();

            FilteredCities.Clear();
            foreach (var city in filtered)
                FilteredCities.Add(city);

            IsCityListVisible = FilteredCities.Count > 0;
        }

        // 🔹 Hàm load dữ liệu thời tiết (hiện tại + dự báo)
        public async Task LoadWeatherAsync(string city)
        {
            try
            {
                var (current, daily) = await _service.GetWeatherAsync(city);

                if (current == null)
                    return;

                CurrentWeather = current;

                DailyForecast.Clear();
                foreach (var d in daily)
                    DailyForecast.Add(d);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi load thời tiết: {ex.Message}");
            }
        }

        // 🔹 Sự kiện property changed để binding hoạt động
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
