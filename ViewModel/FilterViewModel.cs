namespace ViewModel
{
    /// <summary>
    /// Модель представления фильтра по минимальному возрасту.
    /// </summary>
    public class FilterViewModel : ViewModelBase
    {
        private string _minAgeText;
        private string? _lastError;

        /// <summary>
        /// Создаёт модель фильтра с текущим значением возраста.
        /// </summary>
        /// <param name="currentMinAge">Текущий минимальный возраст или null.</param>
        public FilterViewModel(int? currentMinAge)
        {
            _minAgeText = currentMinAge?.ToString() ?? string.Empty;
            ApplyCommand = new RelayCommand(Apply);
            ResetCommand = new RelayCommand(Reset);
            CancelCommand = new RelayCommand(RequestClose);
        }

        /// <summary>
        /// Возникает после выбора корректного фильтра. Null отключает фильтр.
        /// </summary>
        public event Action<int?>? FilterApplied;

        /// <summary>
        /// Введённый пользователем минимальный возраст.
        /// </summary>
        public string MinAgeText
        {
            get => _minAgeText;
            set => Set(ref _minAgeText, value);
        }

        /// <summary>
        /// Текст ошибки ввода.
        /// </summary>
        public string? LastError
        {
            get => _lastError;
            private set => Set(ref _lastError, value);
        }

        /// <summary>Команда применения фильтра.</summary>
        public RelayCommand ApplyCommand { get; }
        /// <summary>Команда отключения фильтра.</summary>
        public RelayCommand ResetCommand { get; }
        /// <summary>Команда закрытия окна без применения фильтра.</summary>
        public RelayCommand CancelCommand { get; }

        private void Apply()
        {
            if (string.IsNullOrWhiteSpace(MinAgeText))
            {
                LastError = "Введите минимальный возраст или используйте сброс фильтра.";
                return;
            }

            if (!int.TryParse(MinAgeText, out int minAge) || minAge < 0)
            {
                LastError = "Минимальный возраст должен быть целым неотрицательным числом.";
                return;
            }

            LastError = null;
            FilterApplied?.Invoke(minAge);
            RequestClose();
        }

        private void Reset()
        {
            FilterApplied?.Invoke(null);
            RequestClose();
        }
    }
}
