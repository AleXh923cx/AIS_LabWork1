using System.ComponentModel;
using Shared;

namespace ViewModel
{
    /// <summary>
    /// Главная модель вьюхи: список персонажей, выбор,
    /// сортировка, фильтрация и команды работы с персонажами.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private readonly EventHandler<List<CharacterDto>> _charactersLoadedHandler;
        private readonly EventHandler<string> _errorOccurredHandler;
        private readonly EventHandler<OperationResult> _operationSucceededHandler;

        private CharacterDtoVM? _selectedCharacter;
        private string? _lastError;
        private string _statusMessage = string.Empty;
        private SortOption _currentSortOption = SortOption.ById;
        private int? _currentMinAge;

        /// <summary>
        /// Создаёт главную модель вьюхи и её команды.
        /// </summary>
        /// <param name="model">Модель, через которую выполняются операции.</param>
        public MainViewModel(IModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            Characters = new BindingList<CharacterDtoVM>();

            _charactersLoadedHandler = (_, characters) => UpdateCharacters(characters);
            _errorOccurredHandler = (_, message) => LastError = message;
            _operationSucceededHandler = (_, result) => StatusMessage = result.Message;

            AddCommand = new RelayCommand(AddCharacter);
            EditCommand = new RelayCommand(EditCharacter, () => SelectedCharacter is not null);
            DeleteCommand = new RelayCommand(DeleteCharacter, () => SelectedCharacter is not null);
            OpenFilterCommand = new RelayCommand(OpenFilter);
            ResetFilterCommand = new RelayCommand(ResetFilter);
            SortByIdCommand = new RelayCommand(SortById);
            SortByGenusCommand = new RelayCommand(SortByGenus);
            CloseCommand = new RelayCommand(CloseView);
        }

        /// <summary>
        /// Персонажи, показанные в таблице.
        /// </summary>
        public BindingList<CharacterDtoVM> Characters { get; }

        /// <summary>
        /// Выбранный персонаж. При смене выбора обновляет доступность команд.
        /// </summary>
        public CharacterDtoVM? SelectedCharacter
        {
            get => _selectedCharacter;
            set
            {
                if (Set(ref _selectedCharacter, value))
                {
                    EditCommand.RaiseCanExecuteChanged();
                    DeleteCommand.RaiseCanExecuteChanged();
                }
            }
        }

        /// <summary>
        /// Текст последней ошибки.
        /// </summary>
        public string? LastError
        {
            get => _lastError;
            private set => Set(ref _lastError, value);
        }

        /// <summary>
        /// Текст последней успешной операции.
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            private set => Set(ref _statusMessage, value);
        }

        /// <summary>
        /// Описание текущего фильтра по возрасту.
        /// </summary>
        public string FilterDescription => _currentMinAge is int minAge
            ? $"Минимальный возраст: {minAge}"
            : "Фильтр по возрасту не задан";

        /// <summary>Команда добавления персонажа.</summary>
        public RelayCommand AddCommand { get; }
        /// <summary>Команда изменения выбранного персонажа.</summary>
        public RelayCommand EditCommand { get; }
        /// <summary>Команда удаления выбранного персонажа.</summary>
        public RelayCommand DeleteCommand { get; }
        /// <summary>Команда открытия окна фильтра.</summary>
        public RelayCommand OpenFilterCommand { get; }
        /// <summary>Команда сброса фильтра.</summary>
        public RelayCommand ResetFilterCommand { get; }
        /// <summary>Команда сортировки по идентификатору.</summary>
        public RelayCommand SortByIdCommand { get; }
        /// <summary>Команда сортировки по виду.</summary>
        public RelayCommand SortByGenusCommand { get; }
        /// <summary>Команда закрытия главного окна.</summary>
        public RelayCommand CloseCommand { get; }

        /// <summary>
        /// Подписывается на события модели и загружает персонажей.
        /// </summary>
        public override void Initialize()
        {
            _model.CharactersLoaded += _charactersLoadedHandler;
            _model.ErrorOccurred += _errorOccurredHandler;
            _model.OperationSucceeded += _operationSucceededHandler;
            LoadCharacters();
        }

        /// <summary>
        /// Отписывается от событий модели.
        /// </summary>
        public override void Close()
        {
            _model.CharactersLoaded -= _charactersLoadedHandler;
            _model.ErrorOccurred -= _errorOccurredHandler;
            _model.OperationSucceeded -= _operationSucceededHandler;
            base.Close();
        }

        private void LoadCharacters()
        {
            LastError = null;
            _model.Load(_currentSortOption, _currentMinAge);
        }

        private void UpdateCharacters(List<CharacterDto> characters)
        {
            int? selectedId = SelectedCharacter?.Id;
            Characters.Clear();

            foreach (CharacterDto character in characters)
                Characters.Add(new CharacterDtoVM(character));

            SelectedCharacter = Characters.FirstOrDefault(character => character.Id == selectedId);
        }

        private void AddCharacter() => RequestOpen(new CharacterEditViewModel(_model));

        /// <summary>
        /// Открывает окно изменения выбранного персонажа.
        /// </summary>
        public void EditCharacter()
        {
            if (SelectedCharacter is not null)
                RequestOpen(new CharacterEditViewModel(_model, SelectedCharacter.Dto));
        }

        private void DeleteCharacter()
        {
            if (SelectedCharacter is null)
                return;

            LastError = null;
            _model.Delete(SelectedCharacter.Id);
        }

        private void OpenFilter()
        {
            var filterViewModel = new FilterViewModel(_currentMinAge);
            filterViewModel.FilterApplied += OnFilterApplied;
            RequestOpen(filterViewModel);
        }

        private void OnFilterApplied(int? minAge)
        {
            _currentMinAge = minAge;
            OnPropertyChanged(nameof(FilterDescription));
            LoadCharacters();
        }

        private void ResetFilter() => OnFilterApplied(null);

        private void SortById()
        {
            _currentSortOption = SortOption.ById;
            LoadCharacters();
        }

        private void SortByGenus()
        {
            _currentSortOption = SortOption.ByGenus;
            LoadCharacters();
        }

        /// <summary>
        /// Запрашивает закрытие главного окна.
        /// </summary>
        public void CloseView() => RequestClose();
    }
}
