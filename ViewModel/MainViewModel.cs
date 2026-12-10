using System;
using System.Collections.Generic;
using System.ComponentModel;
using Shared;

namespace ViewModel
{
    /// <summary>
    /// Главная модель вьюхи
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IModel _model;

        public MainViewModel(IModel model)
        {
            _model = model;
        }

        /// <summary>
        /// Пользовательская команда открытия окна редактирования персонажа.
        /// Создаёт <see cref="CharacterEditViewModel"/> и запрашивает его показ
        /// через <see cref="ViewModelBase.RequestOpen"/>.
        /// </summary>
        public void EditCharacter()
        {
            RequestOpen(new CharacterEditViewModel(_model));
        }

        /// <summary>
        /// Пользовательская команда закрытия текущего окна.
        /// Отправляет запрос менеджеру через <see cref="ViewModelBase.RequestClose"/>.
        /// Очистку ресурсов выполнит <see cref="ViewModelBase.Close"/>.
        /// </summary>
        public void CloseView()
        {
            RequestClose();
        }
    }
}
