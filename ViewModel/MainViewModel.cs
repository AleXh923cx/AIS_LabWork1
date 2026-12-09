using System;
using System.Collections.Generic;
using System.ComponentModel;
using Shared;

namespace ViewModel
{
    /// <summary>
    /// Главная модель представления
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IModel _model;

        public MainViewModel(IModel model)
        {
            _model = model;
        }

        public void EditCharacter()
        {
            RequestOpen(new CharacterEditViewModel(_model));
        }

        public void Close()
        {
            RequestClose();
        }
    }
}
