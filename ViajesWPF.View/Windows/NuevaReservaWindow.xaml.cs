using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using Viajes.Controller;
using ViajesWPF.View.Views;

namespace ViajesWPF.View.Windows
{
    public partial class NuevaReservaWindow : Window
    {
        // Instancias de las APIs
        private readonly ReservasAPI _reservasApi;
        private readonly ClientesAPI _clientesApi = new ClientesAPI();
        private readonly ViajesAPI _viajesApi = new ViajesAPI();

        // Listas locales
        private List<ClienteDto> _clientes = new List<ClienteDto>();
        private List<ViajeDto> _viajes = new List<ViajeDto>();

        public NuevaReservaWindow(ReservasAPI reservasApi)
        {
            InitializeComponent();
            _reservasApi = reservasApi;
        }

        // Evento loaded para la carga de datos
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Carga los datos en los ComboBox
            await CargarClientes();
            await CargarViajes();

            // Establece la fecha actual en el DatePicker
            dpFechaReserva.SelectedDate = DateTime.Now.Date;
        }

        // Carga los datos de todos los clientes en el ComboBox
        private async Task CargarClientes()
        {
            try
            {
                _clientes = await _clientesApi.ObtenerClientesAsync();
                cbCliente.ItemsSource = _clientes;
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

        // Carga los datos de todos los viajes con plazas disponibles en el ComboBox
        private async Task CargarViajes()
        {
            try
            {
                _viajes = await _viajesApi.ObtenerViajesAsync();
                cbViaje.ItemsSource = _viajes.Where(v => v.PlazasDisponibles > 0).ToList();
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

        // Oculta placeholder de Cliente al obtener foco
        private void CbCliente_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderCliente.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de Cliente al perder foco si está vacío
        private void CbCliente_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbCliente.Text))
                placeholderCliente.Visibility = Visibility.Visible;
        }

        // Oculta placeholder de Viaje al obtener foco
        private void CbViaje_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderViaje.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de Viaje al perder foco si está vacío
        private void CbViaje_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbViaje.Text))
                placeholderViaje.Visibility = Visibility.Visible;
        }

        // Evento para la selección del cliente al hacer click en el ComboBox
        private void CbCliente_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            // Selecciona todo el texto del ComboBox editable
            if (cbCliente.IsEditable && cbCliente.Template.FindName("PART_EditableTextBox", cbCliente) is TextBox textBox)
            {
                textBox.SelectAll();
            }
        }

        // Evento para filtrar los clientes al escribir en el ComboBox
        private void CbCliente_KeyUp(object sender, KeyEventArgs e)
        {
            // Obtiene los criterios de filtrado
            string criterioCliente = cbCliente.Text;

            List<ClienteDto> listaMostrar;

            // Si no hay criterio, muestra todos los clientes
            if (string.IsNullOrEmpty(criterioCliente))
            {
                listaMostrar = _clientes;
            }
            else
            {
                listaMostrar = _clientes
                    .Where(c => c.NombreCompleto.ToUpper().Contains(criterioCliente.Trim().ToUpper()))
                    .ToList();
            }

            // Vuelve a asignar el origen de datos
            cbCliente.ItemsSource = listaMostrar;

            // Abre el dropdown
            cbCliente.IsDropDownOpen = true;

            // Restaura el texto
            cbCliente.Text = criterioCliente;

            // Pone el cursor al final del texto
            if (cbCliente.Template.FindName("PART_EditableTextBox", cbCliente) is TextBox textBox)
            {
                textBox.SelectionStart = criterioCliente.Length;
            }

            // Si no hay resultados, limpia la selección
            if (listaMostrar.Count == 0)
            {
                cbCliente.SelectedIndex = -1;
            }
        }

        // Evento para la selección del viaje al hacer click en el ComboBox
        private void CbViaje_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            // Selecciona todo el texto del ComboBox editable
            if (cbViaje.IsEditable && cbViaje.Template.FindName("PART_EditableTextBox", cbViaje) is TextBox textBox)
            {
                textBox.SelectAll();
            }
        }

        // Evento para filtrar los viajes al escribir en el ComboBox
        private void CbViaje_KeyUp(object sender, KeyEventArgs e)
        {
            // Obtiene los criterios de filtrado
            string criterioViaje = cbViaje.Text;

            List<ViajeDto> listaMostrar;

            // Si no hay criterio, muestra todos los viajes
            if (string.IsNullOrEmpty(criterioViaje))
            {
                listaMostrar = _viajes.Where(v => v.PlazasDisponibles > 0).ToList();
            }
            else
            {
                listaMostrar = _viajes
                    .Where(v => v.PlazasDisponibles > 0 && v.Destino.ToUpper().Contains(criterioViaje.Trim().ToUpper()))
                    .ToList();
            }

            // Vuelve a asignar el origen de datos
            cbViaje.ItemsSource = listaMostrar;

            // Abre el dropdown
            cbViaje.IsDropDownOpen = true;

            // Restaura el texto
            cbViaje.Text = criterioViaje;

            // Pone el cursor al final del texto
            if (cbViaje.Template.FindName("PART_EditableTextBox", cbViaje) is TextBox textBox)
            {
                textBox.SelectionStart = criterioViaje.Length;
            }

            // Si no hay resultados, limpia la selección
            if (listaMostrar.Count == 0)
            {
                cbViaje.SelectedIndex = -1;
            }
        }

        // Evento click del botón para crear la reserva
        private async void BtnCrear_Click(object sender, RoutedEventArgs e)
        {
            // Valida formulario y crea la reserva
            if (ValidarFormulario())
            {
                try
                {
                    await _reservasApi.CrearReservaAsync(new ReservaDto
                    {
                        IdCliente = (int)cbCliente.SelectedValue,
                        IdViaje = (int)cbViaje.SelectedValue,
                        FechaReserva = dpFechaReserva.SelectedDate.Value.Date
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

            if (cbCliente.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Debes seleccionar un cliente",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (cbViaje.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Debes seleccionar un viaje",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (!dpFechaReserva.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Debes seleccionar una fecha para la reserva",
                    "Advertencia",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                ok = false;
            }
            else if (dpFechaReserva.SelectedDate.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show(
                    "La fecha para la reserva debe ser posterior o igual al día de hoy",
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
