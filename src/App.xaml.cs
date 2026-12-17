using System;
using System.Windows;
using System.Windows.Threading;
using System.Globalization;
using System.Threading;
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Checks")]

namespace Stroy
{
    public partial class App : Application
    {
        public App()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;
        }

        private void ShowError(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(e.Exception.GetBaseException().Message, "Ошибка выполнения", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
            if (MainWindow == null || !MainWindow.IsVisible)
                Shutdown(1);
        }

        internal static void TryAction(Window parent, Action action)
        {
            try
            {
                action();
            }
            catch (Exception error)
            {
                MessageBox.Show(parent, error.Message, "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        internal static bool Confirm(Window parent, string text)
        {
            return MessageBox.Show(parent, text + "\nОтменить это действие нельзя.", "Подтвердите удаление",
                MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        }
    }
}