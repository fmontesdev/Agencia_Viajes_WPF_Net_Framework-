using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Viajes.Controller;
using ViajesWPF.View.Views;

namespace ViajesWPF.View.Windows
{
    public partial class NuevoClienteWindow : Window
    {
        // Instancia del API de Clientes
        private readonly ClientesAPI _clientesApi;

        public NuevoClienteWindow(ClientesAPI clientesApi)
        {
            InitializeComponent();
            _clientesApi = clientesApi;
        }

        // Oculta placeholder de Nombre al obtener foco
        private void TxtNombre_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderNombre.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de Nombre al perder foco si está vacío
        private void TxtNombre_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                placeholderNombre.Visibility = Visibility.Visible;
        }

        // Oculta placeholder de Apellidos al obtener foco
        private void TxtApellidos_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderApellidos.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de Apellidos al perder foco si está vacío
        private void TxtApellidos_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
                placeholderApellidos.Visibility = Visibility.Visible;
        }

        // Oculta placeholder de Email al obtener foco
        private void TxtEmail_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderEmail.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de Email al perder foco si está vacío
        private void TxtEmail_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
                placeholderEmail.Visibility = Visibility.Visible;
        }

        // Evento click para crear el cliente
        private async void BtnCrear_Click(object sender, RoutedEventArgs e)
        {
            // Valida el formulario y crea el cliente
            if (ValidarFormulario())
            {
                try
                {
                    // Crea un nuevo cliente con los datos del formulario
                    await _clientesApi.CrearClienteAsync(new ClienteDto
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Apellidos = txtApellidos.Text.Trim(),
                        Email = txtEmail.Text.Trim()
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

            // Patrón de email
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    "El nombre del cliente es obligatorio",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (int.TryParse(txtNombre.Text, out _))
            {
                MessageBox.Show(
                    "El nombre del cliente no pueden ser números",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show(
                    "Los apellidos del cliente son obligatorios",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (int.TryParse(txtApellidos.Text, out _))
            {
                MessageBox.Show(
                    "Los apellidos del cliente no pueden ser números",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "El email del cliente es obligatorio",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (!Regex.IsMatch(txtEmail.Text, patron))
            {
                MessageBox.Show(
                    "El email debe tener un formato válido (ejemplo@email.com)",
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
