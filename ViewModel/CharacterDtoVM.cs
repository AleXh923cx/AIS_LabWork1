using Shared;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ViewModel
{
    /// <summary>
    /// DTO модели представлении персонажа
    /// </summary>
    public class CharacterDtoVM : INotifyPropertyChanged
    {
        private readonly CharacterDto _dto;

        /// <summary>
        /// Доступ к исходному объекту DTO (при необходимости передачи обратно в модель).
        /// </summary>
        public CharacterDto Dto => _dto;

        /// <summary>
        /// Создаёт DTO представления поверх обычного DTO персонажа.
        /// </summary>
        /// <param name="dto">Данные персонажа.</param>
        public CharacterDtoVM(CharacterDto dto)
        {
            _dto = dto;
        }

        /// <summary>Идентификатор персонажа.</summary>
        public int Id
        {
            get => _dto.Id;
            set
            {
                if (_dto.Id != value)
                {
                    _dto.Id = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>Имя персонажа.</summary>
        public string Name
        {
            get => _dto.Name;
            set
            {
                if (_dto.Name != value)
                {
                    _dto.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>Вид персонажа.</summary>
        public string Genus
        {
            get => _dto.Genus;
            set
            {
                if (_dto.Genus != value)
                {
                    _dto.Genus = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>Возраст персонажа.</summary>
        public int Age
        {
            get => _dto.Age;
            set
            {
                if (_dto.Age != value)
                {
                    _dto.Age = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Level));
                }
            }
        }

        /// <summary>Уровень, вычисляемый из возраста.</summary>
        public int Level => _dto.Level;

        /// <summary>
        /// Возникает после изменения свойства DTO.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Сообщает представлению об изменении свойства.
        /// </summary>
        /// <param name="propertyName">Имя свойства; по умолчанию подставляется компилятором.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
