using System;
using System.Collections.Generic;
using Shared;

namespace ViewModel
{
    /// <summary>
    /// Модель представления изменении персонажа
    /// </summary>
    public class CharacterEditViewModel : ViewModelBase
    {
        private readonly IModel _model;

        public CharacterEditViewModel(IModel model)
        {
            _model = model;
        }
    }
}
