using System;
using System.Collections.Generic;
using Shared;

namespace ViewModel
{
    /// <summary>
    /// Модель представления фильтрации
    /// </summary>
    public class FilterViewModel : ViewModelBase
    {
        private readonly IModel _model;

        public FilterViewModel(IModel model)
        {
            _model = model;
        }
    }
}
