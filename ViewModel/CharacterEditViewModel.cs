using Shared;

namespace ViewModel
{
    /// <summary>
    /// Модель представления добавления или изменения персонажа.
    /// Работает с отдельной копией DTO и закрывается только после успеха.
    /// </summary>
    public class CharacterEditViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private readonly bool _isEdit;
        private readonly EventHandler<string> _errorOccurredHandler;
        private readonly EventHandler<OperationResult> _operationSucceededHandler;
        private string? _lastError;
        private string _ageText;

        /// <summary>
        /// Создаёт модель добавления или редактирования персонажа.
        /// </summary>
        /// <param name="model">Модель, выполняющая сохранение.</param>
        /// <param name="source">Исходный DTO для редактирования или null для добавления.</param>
        public CharacterEditViewModel(IModel model, CharacterDto? source = null)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _isEdit = source is not null;

            CharacterDto dto = source is null
                ? new CharacterDto(0, string.Empty, string.Empty, 0)
                : new CharacterDto(source.Id, source.Name, source.Genus, source.Age);

            Character = new CharacterDtoVM(dto);
            Title = _isEdit ? "Изменение персонажа" : "Добавление персонажа";

            _ageText = Character.Age.ToString();

            _errorOccurredHandler = (_, message) => LastError = message;
            _operationSucceededHandler = (_, result) =>
            {
                if (result.IsSuccess && result.CanCloseSubform)
                    RequestClose();
            };

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(RequestClose);
        }

        /// <summary>
        /// DTO, данные которого редактируются в окне.
        /// </summary>
        public CharacterDtoVM Character { get; }

        /// <summary>
        /// Заголовок окна добавления или изменения.
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Введённый пользователем возраст. В DTO переносится только после успешной валидации.
        /// </summary>
        public string AgeText
        {
            get => _ageText;
            set => Set(ref _ageText, value);
        }

        /// <summary>
        /// Текст ошибки сохранения.
        /// </summary>
        public string? LastError
        {
            get => _lastError;
            private set => Set(ref _lastError, value);
        }

        /// <summary>Команда сохранения персонажа.</summary>
        public RelayCommand SaveCommand { get; }
        /// <summary>Команда отмены без сохранения.</summary>
        public RelayCommand CancelCommand { get; }

        /// <summary>
        /// Подписывается на результат операции и ошибки модели.
        /// </summary>
        public override void Initialize()
        {
            _model.ErrorOccurred += _errorOccurredHandler;
            _model.OperationSucceeded += _operationSucceededHandler;
        }

        /// <summary>
        /// Отписывается от событий модели.
        /// </summary>
        public override void Close()
        {
            _model.ErrorOccurred -= _errorOccurredHandler;
            _model.OperationSucceeded -= _operationSucceededHandler;
            base.Close();
        }

        private void Save()
        {
            LastError = null;

            if (!Validation.TryParseAge(AgeText, out int age, out string ageError))
            {
                LastError = ageError;
                return;
            }

            if (!Validation.ValidateCharacter(Character.Name, Character.Genus, age, out string characterError))
            {
                LastError = characterError;
                return;
            }

            Character.Age = age;

            if (_isEdit)
                _model.Update(Character.Dto);
            else
                _model.Add(Character.Dto);
        }
    }
}
