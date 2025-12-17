using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Viajes.Controller;
using ViajesWPF.View.Views;

namespace ViajesWPF.View.Windows
{
    public partial class NuevoViajeWindow : Window
    {
        // Instancia del API de Viajes
        private readonly ViajesAPI _viajesApi;

        public NuevoViajeWindow(ViajesAPI viajesApi)
        {
            InitializeComponent();
            _viajesApi = viajesApi;
        }

        // Oculta placeholder de Destino al obtener foco
        private void TxtDestino_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderDestino.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de Destino al perder foco si está vacío
        private void TxtDestino_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDestino.Text))
                placeholderDestino.Visibility = Visibility.Visible;
        }

        // Oculta placeholder de Precio al obtener foco
        private void TxtPrecio_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderPrecio.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de Precio al perder foco si está vacío
        private void TxtPrecio_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                placeholderPrecio.Visibility = Visibility.Visible;
        }

        // Oculta placeholder de Plazas al obtener foco
        private void TxtPlazas_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderPlazas.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de Plazas al perder foco si está vacío
        private void TxtPlazas_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlazas.Text))
                placeholderPlazas.Visibility = Visibility.Visible;
        }

        // Evento click para crear el viaje
        private async void BtnCrear_Click(object sender, RoutedEventArgs e)
        {
            // Valida el formulario y crea el viaje
            if (ValidarFormulario())
            {
                try
                {
                    // Crea un nuevo viaje con los datos del formulario
                    await _viajesApi.CrearViajeAsync(new ViajeDto
                    {
                        Destino = txtDestino.Text.Trim(),
                        Precio = decimal.Parse(txtPrecio.Text.Trim()),
                        PlazasDisponibles = int.Parse(txtPlazas.Text.Trim())
                    });

                    // Cierra la ventana con resultado OK
                    this.DialogResult = true;
                    this.Close();
                }
                catch (SqlException ex)
                {
                    UiHelpers.MostrarErrorSql(ex);
                }
                catch (Exception ex)
                {
                    UiHelpers.MostrarError(ex);
                }
            }
        }

        // Evento click para cerrar la ventana sin guardar
        private void BtnAtras_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        // Valida los campos del formulario
        private bool ValidarFormulario()
        {
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtDestino.Text))
            {
                MessageBox.Show(
                    "El destino del viaje es obligatorio",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (int.TryParse(txtDestino.Text, out _))
            {
                MessageBox.Show(
                    "El destino del viaje no puede ser solo números",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show(
                    "El precio del viaje es obligatorio",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show(
                    "El precio del viaje debe ser un número válido",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (precio <= 0)
            {
                MessageBox.Show(
                    "El precio del viaje debe ser mayor que cero",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (string.IsNullOrWhiteSpace(txtPlazas.Text))
            {
                MessageBox.Show(
                    "Las plazas disponibles del viaje son obligatorias",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (!int.TryParse(txtPlazas.Text, out int plazas))
            {
                MessageBox.Show(
                    "Las plazas disponibles del viaje deben ser un número entero",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (plazas < 0)
            {
                MessageBox.Show(
                    "Las plazas disponibles no pueden ser negativas",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }

            return ok;
        }
    }
}
