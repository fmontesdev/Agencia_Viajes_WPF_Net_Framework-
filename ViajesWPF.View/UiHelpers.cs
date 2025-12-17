using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ViajesWPF.View.Views
{
    internal class UiHelpers
    {
        public static void MostrarError(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }

        public static void MostrarErrorSql(Exception ex)
        {
            MessageBox.Show(
                "Error de base de datos:\n" + ex.Message,
                "Error de base de datos",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }
}
