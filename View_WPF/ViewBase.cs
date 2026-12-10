using System;
using System.Collections.Generic;
using System.Windows;

namespace View_WPF
{
    /// <summary>
    /// Базовое окно приложения. DataContext задаётся ViewManager,
    /// code-behind наследников содержит только InitializeComponent().
    /// </summary>
    public class ViewBase : Window
    {
        /// <summary>
        /// Настраивает общее начальное положение окна.
        /// </summary>
        public ViewBase()
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
    }
}
