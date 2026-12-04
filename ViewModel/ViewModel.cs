using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    /// <summary>
    /// Базовый класс модели представления, реализующий <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Возникает при изменении значения свойства.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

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
    }
}
