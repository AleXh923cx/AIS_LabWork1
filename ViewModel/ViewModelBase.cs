using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ViewModel
{
    /// <summary>
    /// Базовый класс модели вьюхи, реализующий <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>
        /// Возникает при изменении значения свойства.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Запрос на открытие другой ViewModel.
        /// </summary>
        public event Action<ViewModelBase>? OpenRequested;

        /// <summary>
        /// Запрос на закрытие текущей ViewModel.
        /// </summary>
        public event Action<ViewModelBase>? CloseRequested;

        /// <summary>
        /// Вызывает событие <see cref="PropertyChanged"/> для указанного свойства.
        /// </summary>
        /// <param name="name">Имя изменившегося свойства.</param>
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Вспомогательный метод для сеттера свойства: устанавливает новое значение
        /// и уведомляет подписчиков об изменении свойства.
        /// </summary>
        /// <typeparam name="T">Заполнитель для любого типа.</typeparam>
        /// <param name="field">Поле по ссылке.</param>
        /// <param name="value">Новое значение.</param>
        /// <param name="name">Имя свойства для уведомления.
        /// Обычно часто там <see cref="CallerMemberNameAttribute"/> добавляет, тогда не
        /// надо передавать имя вручную.</param>
        /// <returns>
        /// <see langword="true"/>, если значение изменилось и событие уведомления отправлено;
        /// <see langword="false"/>, если новое значение равно текущему (изменения не было).
        /// </returns>
        protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(name);
            return true;
        }

        /// <summary>
        /// Запросить открытие другой ViewModel.
        /// </summary>
        /// <param name="viewModel">Модель вьюхи.</param>
        protected void RequestOpen(ViewModelBase viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            OpenRequested?.Invoke(viewModel);
        }

        /// <summary>
        /// Запросить закрытие текущей ViewModel.
        /// </summary>
        protected void RequestClose()
        {
            CloseRequested?.Invoke(this);
        }

        /// <summary>
        /// Инициализация ViewModel. Вызывается менеджером до показа View.
        /// </summary>
        public virtual void Initialize()
        {
        }

        /// <summary>
        /// Освобождение ресурсов / завершение работы ViewModel.
        /// Вызывается менеджером ПОСЛЕ того, как окно решено закрыть.
        /// Не должен отправлять OpenRequested/CloseRequested - иначе рекурсия.
        /// Переопределяйте только для отписок и очистки.
        /// </summary>
        public virtual void Close()
        {
        }
    }
}
