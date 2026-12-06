using Shared;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ViewModel
{
    /// <summary>
    /// DTO модели представлении персонажа
    /// </summary>
    public class CharacterDtoViewModel : INotifyPropertyChanged
    {
        private readonly CharacterDto _dto;

        /// <summary>
        /// Доступ к исходному объекту DTO (при необходимости передачи обратно в модель).
        /// </summary>
        public CharacterDto Dto => _dto;

        public CharacterDtoViewModel(CharacterDto dto)
        {
            _dto = dto;
        }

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

        public int Level => _dto.Level;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
