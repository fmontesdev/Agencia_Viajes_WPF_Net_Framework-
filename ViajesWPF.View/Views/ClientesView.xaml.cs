using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Viajes.Controller;
using ViajesWPF.View.Windows;

namespace ViajesWPF.View.Views
{
    public partial class ClientesView : UserControl
    {
        // Instancias de las APIs
        private readonly ClientesAPI _clientesApi = new ClientesAPI();
        private readonly ReservasAPI _reservasApi = new ReservasAPI();
        // Lista local de clientes
        private List<ClienteDto> _clientes = new List<ClienteDto>();

        public ClientesView()
        {
            InitializeComponent();
            this.dgClientes.SelectionChanged += DgClientes_SelectionChanged;
        }

        private async void ClientesView_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            // Resaltar solo fila seleccionada
            ResaltarFilaSeleccionada();

            // Carga la lista de viajes desde la base de datos
            await CargarClientes();

            // Refresca el DataGridView y actualiza las estadísticas
            RefrescarGrid();
            ActualizarTotal();

            // Selecciona la primera fila al cargar el formulario
            SeleccionarPrimeraFila();
        }

        // Carga la lista de clientes desde la base de datos
        private async Task CargarClientes()
        {
            try
            {
                _clientes = await _clientesApi.ObtenerClientesAsync();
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

        // Refresca el DataGridView con la lista de clientes
        private void RefrescarGrid()
        {
            // Rellena el DataGridView con la lista si esta no está vacia
            if (_clientes.Count != 0)
            {
                // Enlaza el grid con la lista
                dgClientes.ItemsSource = _clientes;
            }
            else if (_clientes.Count == 0)
            {
                dgClientes.ItemsSource = null;
                LimpiarCampos();
            }
        }

        // Selecciona la primera fila del DataGrid
        private void SeleccionarPrimeraFila()
        {
            if (dgClientes.Items.Count > 0)
            {
                // Marca la primera fila completa
                dgClientes.SelectedIndex = 0;
            }
        }

        // Resalta solo la fila seleccionada en el DataGrid
        private void ResaltarFilaSeleccionada()
        {
            // Al hacer clic en cualquier celda, se selecciona toda la fila
            dgClientes.SelectionUnit = DataGridSelectionUnit.FullRow;
        }

        // Dispara al cambiar la selección en el DataGrid y carga los datos en los campos correspondientes
        private void DgClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Verifica que haya una fila seleccionada
            if (dgClientes.SelectedItem != null)
            {
                // Obtiene el cliente seleccionado desde el DataGrid
                ClienteDto clienteSeleccionado = dgClientes.SelectedItem as ClienteDto;
                RellenarCampos(clienteSeleccionado);
            }
        }

        // Actualiza el total de clientes mostrados
        private void ActualizarTotal()
        {
            // Total clientes
            int totalClientes = _clientes.Count;
            txtTotalClientes.Text = totalClientes.ToString();
        }

        // Rellena los campos del formulario con los datos del cliente seleccionado
        private void RellenarCampos(ClienteDto cliente)
        {
            if (cliente == null)
            {
                LimpiarCampos();
            }
            else
            {
                txtNombre.Text = cliente.Nombre;
                txtApellidos.Text = cliente.Apellidos;
                txtEmail.Text = cliente.Email;
            }
        }

        // Limpia los campos del formulario
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEmail.Clear();
        }

        // Evento click para abrir la ventana de crear un nuevo cliente
        private async void CrearCliente_Click(object sender, RoutedEventArgs e)
        {
            // Muestra el overlay oscuro
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.MostrarOverlay();

            // Abre la ventana modal para crear un nuevo cliente
            var ventanaNuevoCliente = new NuevoClienteWindow(_clientesApi)
            {
                // Establece la ventana principal como propietaria
                Owner = mainWindow
            };
            var result = ventanaNuevoCliente.ShowDialog();

            // Oculta el overlay
            mainWindow?.OcultarOverlay();
            
            if (result == true)
            {
                try
                {
                    // Recarga la lista de clientes desde la base de datos
                    await CargarClientes();
                    // Refresca el DataGrid
                    RefrescarGrid();
                    // Actualiza el total de clientes
                    ActualizarTotal();
                    
                    // Selecciona el último cliente creado
                    if (dgClientes.Items.Count > 0)
                    {
                        // Selecciona la última fila
                        dgClientes.SelectedIndex = dgClientes.Items.Count - 1;
                        // Hace scroll hasta la última fila
                        dgClientes.ScrollIntoView(dgClientes.Items[dgClientes.Items.Count - 1]);
                    }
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

        // Evento click para editar cliente seleccionado
        private async void EditarCliente_Click(object sender, RoutedEventArgs e)
        {
            // Verifica que haya una fila seleccionada
            if (dgClientes.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un cliente para editar.");

            }
            else if (ValidarFormulario())
            {
                try
                {
                    // Obtiene el cliente seleccionado desde el DataGrid
                    ClienteDto clienteSeleccionado = dgClientes.SelectedItem as ClienteDto;

                    // Obtiene los nuevos valores desde los campos del formulario
                    string nombre = txtNombre.Text;
                    string apellidos = txtApellidos.Text;
                    string email = txtEmail.Text;

                    // Actualiza el cliente en la base de datos
                    await _clientesApi.ActualizarClienteAsync(new ClienteDto
                    {
                        IdCliente = clienteSeleccionado.IdCliente,
                        Nombre = nombre,
                        Apellidos = apellidos,
                        Email = email
                    });

                    // Recarga la lista desde la base de datos para reflejar los cambios
                    await CargarClientes();
                    RefrescarGrid();
                    
                    // Mantiene seleccionado el cliente editado
                    dgClientes.SelectedItem = _clientes.FirstOrDefault(c => c.IdCliente == clienteSeleccionado.IdCliente);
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

        // Evento click para eliminar un cliente seleccionado
        private async void EliminarCliente_Click(object sender, RoutedEventArgs e)
        {
            // Verifica que haya una fila seleccionada
            if (dgClientes.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un cliente para eliminar.");
            }
            else
            {
                try
                {
                    // Guarda índice actual
                    int indicePrevio = dgClientes.SelectedIndex;

                    // Obtiene el cliente seleccionado desde el DataGrid
                    ClienteDto clienteSeleccionado = dgClientes.SelectedItem as ClienteDto;

                    // Obtiene las reservas asociadas al cliente
                    List<ReservaDto> reservasCliente = clienteSeleccionado.Reservas;

                    // Verifica si el cliente tiene reservas activas
                    List<ReservaDto> reservasActivas = reservasCliente
                        .Where(r => r.FechaReserva >= DateTime.Now).ToList();

                    // Si tiene reservas activas, no permite eliminar
                    if (reservasActivas.Count > 0)
                    {
                        MessageBox.Show(
                            "No se puede eliminar el cliente porque tiene reservas activas asociadas",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                    else
                    {
                        // Confirma con el usuario antes de eliminar, dependiendo si tiene historial de reservas o no
                        var confirmacion = MessageBoxResult.No;
                        if (reservasCliente.Count == 0)
                        {
                            confirmacion = MessageBox.Show(
                                $"¿Seguro que quieres eliminar al cliente {clienteSeleccionado.Nombre} {clienteSeleccionado.Apellidos}?",
                                "Confirmar eliminación",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question
                            );
                        }
                        else
                        {
                            confirmacion = MessageBox.Show(
                                $"El cliente {clienteSeleccionado.Nombre} {clienteSeleccionado.Apellidos} tiene un historial de reservas. ¿Seguro que quieres eliminarlo junto el historial?",
                                "Confirmar eliminación",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question
                            );
                        }

                        if (confirmacion == MessageBoxResult.Yes)
                        {
                            // Elimina el cliente de la base de datos
                            await _clientesApi.EliminarClienteAsync(clienteSeleccionado.IdCliente);

                            // Recarga la lista desde la base de datos para reflejar los cambios
                            await CargarClientes();
                            RefrescarGrid();
                            ActualizarTotal();

                            // Si hay filas en el DataGrid, reposiciona la selección al eliminar y rellena campos
                            if (dgClientes.Items.Count > 0)
                            {
                                int indiceNuevo = Math.Min(indicePrevio, dgClientes.Items.Count - 1);
                                dgClientes.SelectedIndex = indiceNuevo;
                                dgClientes.ScrollIntoView(dgClientes.Items[indiceNuevo]);
                            }
                            else
                            {
                                // Si ya no quedan filas, limpia campos
                                LimpiarCampos();
                            }
                        }
                    }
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

        // Valida los campos del formulario
        private bool ValidarFormulario()
        {
            bool ok = true;

            // Patrón de email
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrEmpty(txtNombre.Text))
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
            else if (string.IsNullOrEmpty(txtApellidos.Text))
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
            else if (string.IsNullOrEmpty(txtEmail.Text))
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
