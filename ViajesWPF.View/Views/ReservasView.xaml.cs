using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Viajes.Controller;
using ViajesWPF.View.Windows;

namespace ViajesWPF.View.Views
{
    public partial class ReservasView : UserControl
    {
        // Instancia de las API
        private readonly ReservasAPI _reservasApi = new ReservasAPI();        
        // Lista local
        private List<ReservaDto> _reservas = new List<ReservaDto>();

        public ReservasView()
        {
            InitializeComponent();
            this.dgReservas.SelectionChanged += DgReservas_SelectionChanged;
            this.txtBuscarCliente.TextChanged += TxtBuscarCliente_TextChanged;
            this.txtBuscarDestino.TextChanged += TxtBuscarDestino_TextChanged;
        }

        private async void ReservasView_Loaded(object sender, RoutedEventArgs e)
        {
            // Resaltar solo fila seleccionada
            ResaltarFilaSeleccionada();

            // Carga la lista de reservas desde la base de datos
            await CargarReservas();

            // Refresca el DataGrid y actualiza las estadísticas
            RefrescarGrid();
            ActualizarTotal();

            // Selecciona la primera fila al cargar
            SeleccionarPrimeraFila();
        }

        // Carga la lista de reservas desde la base de datos
        private async Task CargarReservas()
        {
            try
            {
                _reservas = await _reservasApi.ObtenerReservasAsync();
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

        // Refresca el DataGrid con la lista de reservas
        private void RefrescarGrid()
        {
            // Rellena el DataGrid con la lista si no está vacia
            if (_reservas.Count != 0)
            {
                AplicarFiltro();
            }
            else
            {
                dgReservas.ItemsSource = null;
                LimpiarCampos();
            }
        }

        // Selecciona la primera fila del DataGrid
        private void SeleccionarPrimeraFila()
        {
            if (dgReservas.Items.Count > 0)
            {
                dgReservas.SelectedIndex = 0;
            }
        }

        // Resalta solo la fila seleccionada en el DataGrid
        private void ResaltarFilaSeleccionada()
        {
            // Al hacer clic en cualquier celda, se selecciona toda la fila
            dgReservas.SelectionUnit = DataGridSelectionUnit.FullRow;
        }

        // Dispara al cambiar la selección en el DataGrid
        private void DgReservas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgReservas.SelectedItem != null)
            {
                ReservaDto reservaSeleccionada = dgReservas.SelectedItem as ReservaDto;
                RellenarCampos(reservaSeleccionada);
            }
        }

        // Oculta placeholder de búsqueda de Cliente al obtener foco
        private void TxtBuscarCliente_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderBuscarCliente.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de búsqueda de Cliente al perder foco si está vacío
        private void TxtBuscarCliente_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarCliente.Text))
                placeholderBuscarCliente.Visibility = Visibility.Visible;
        }

        // Oculta placeholder de búsqueda de Destino al obtener foco
        private void TxtBuscarDestino_GotFocus(object sender, RoutedEventArgs e)
        {
            placeholderBuscarDestino.Visibility = Visibility.Collapsed;
        }

        // Muestra placeholder de búsqueda de Destino al perder foco si está vacío
        private void TxtBuscarDestino_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarDestino.Text))
                placeholderBuscarDestino.Visibility = Visibility.Visible;
        }

        // Filtra la lista de vehículos al escribir en el TextBox de búsqueda de cliente
        private void TxtBuscarCliente_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        // Filtra la lista de vehículos al escribir en el TextBox de búsqueda de viaje
        private void TxtBuscarDestino_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        // Aplica el filtro de cliente y/o viaje, y actualiza el DataGrid
        private void AplicarFiltro()
        {
            // Obtiene los criterios de búsqueda
            string criterioCliente = txtBuscarCliente.Text.Trim().ToUpper();
            string criterioViaje = txtBuscarDestino.Text.Trim().ToUpper();

            List<ReservaDto> listaMostrar;

            // Si no hay criterio, muestra todas las reservas
            if (string.IsNullOrEmpty(criterioCliente) && string.IsNullOrEmpty(criterioViaje))
            {
                listaMostrar = _reservas;
            }
            else
            {
                listaMostrar = _reservas
                    .Where(r =>
                        (r.Cliente.NombreCompleto != null && r.Cliente.NombreCompleto.ToUpper().Contains(criterioCliente)) &&
                        (r.Viaje.Destino != null && r.Viaje.Destino.ToUpper().Contains(criterioViaje)))
                    .ToList();
            }

            // Enlaza el grid con la lista filtrada
            dgReservas.ItemsSource = listaMostrar;
            SeleccionarPrimeraFila();

            // Si no hay resultados, limpia los campos
            if (listaMostrar.Count == 0) LimpiarCampos();
        }

        // Actualiza el total de reservas mostradas
        private void ActualizarTotal()
        {
            // Total reservas
            int totalReservas = _reservas.Count;
            txtTotalReservas.Text = totalReservas.ToString();
        }

        // Rellena los campos del formulario con los datos de la reserva seleccionada
        private void RellenarCampos(ReservaDto reserva)
        {
            if (reserva == null)
            {
                LimpiarCampos();
            }
            else
            {
                txtCliente.Text = reserva.ClienteNombreCompleto;
                txtViaje.Text = reserva.ViajeDestino;
                dpFechaReserva.SelectedDate = reserva.FechaReserva;
            }
        }

        // Limpia los campos del formulario
        private void LimpiarCampos()
        {
            txtCliente.Text = "Cliente";
            txtViaje.Text = "Viaje";
            dpFechaReserva.SelectedDate = null;
        }

        // Evento click para abrir la ventana de crear una nueva reserva
        private async void CrearReserva_Click(object sender, RoutedEventArgs e)
        {
            // Muestra el overlay oscuro
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.MostrarOverlay();

            // Abre la ventana modal para crear una nueva reserva
            var ventanaNuevaReserva = new NuevaReservaWindow(_reservasApi)
            {
                // Establece la ventana principal como propietaria
                Owner = mainWindow
            };
            var result = ventanaNuevaReserva.ShowDialog();

            // Oculta el overlay
            mainWindow?.OcultarOverlay();

            if (result == true)
            {
                try
                {
                    // Recarga la lista de reservas desde la base de datos
                    await CargarReservas();
                    // Refresca el DataGrid
                    RefrescarGrid();
                    // Actualiza el total de reservas
                    ActualizarTotal();

                    // Selecciona la última reserva creada
                    if (dgReservas.Items.Count > 0)
                    {
                        dgReservas.SelectedIndex = dgReservas.Items.Count - 1;
                        dgReservas.ScrollIntoView(dgReservas.Items[dgReservas.Items.Count - 1]);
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

        // Evento click para editar reserva seleccionada
        private async void EditarReserva_Click(object sender, RoutedEventArgs e)
        {
            if (dgReservas.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una reserva para editar", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else if (ValidarFormulario())
            {
                try
                {
                    // Obtiene la reserva seleccionada desde el DataGridView
                    ReservaDto reservaSeleccionada = dgReservas.SelectedItem as ReservaDto;

                    // Obtiene los nuevos valores desde los campos del formulario
                    DateTime nuevaFecha = dpFechaReserva.SelectedDate.Value;

                    // Actualiza la reserva en la base de datos
                    await _reservasApi.ActualizarReservaAsync(new ReservaDto
                    {
                        IdReserva = reservaSeleccionada.IdReserva,
                        FechaReserva = nuevaFecha
                    });

                    // Recarga la lista desde la base de datos y actualiza el DataGrid
                    await CargarReservas();
                    RefrescarGrid();

                    // Mantiene seleccionada la reserva editada
                    dgReservas.SelectedItem = _reservas.FirstOrDefault(r => r.IdReserva == reservaSeleccionada.IdReserva);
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

        // Evento click para cancelar (eliminar) una reserva
        private async void CancelarReserva_Click(object sender, RoutedEventArgs e)
        {
            if (dgReservas.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una reserva para cancelar", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                try
                {
                    // Guarda índice actual
                    int indicePrevio = dgReservas.SelectedIndex;

                    // Obtiene la reserva seleccionada desde el DataGrid
                    ReservaDto reservaSeleccionada = dgReservas.SelectedItem as ReservaDto;

                    // Confirma con el usuario antes de eliminar
                    var confirmacion = MessageBox.Show(
                        $"¿Seguro que quieres cancelar la reserva de {reservaSeleccionada.ClienteNombreCompleto} para {reservaSeleccionada.ViajeDestino}?",
                        "Confirmar cancelación",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );

                    if (confirmacion == MessageBoxResult.Yes)
                    {
                        // Elimina la reserva de la base de datos
                        await _reservasApi.EliminarReservaAsync(reservaSeleccionada.IdReserva);

                        // Recarga la lista desde la base de datos
                        await CargarReservas();
                        RefrescarGrid();
                        ActualizarTotal();

                        // Reposiciona la selección
                        if (dgReservas.Items.Count > 0)
                        {
                            int indiceNuevo = Math.Min(indicePrevio, dgReservas.Items.Count - 1);
                            dgReservas.SelectedIndex = indiceNuevo;
                            dgReservas.ScrollIntoView(dgReservas.Items[indiceNuevo]);
                        }
                        else
                        {
                            LimpiarCampos();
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

        // Evento click para limpiar el campo de búsqueda
        private void BtnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            txtBuscarCliente.Clear();
            txtBuscarDestino.Clear();
            SeleccionarPrimeraFila();
        }

        // Valida los campos del formulario
        private bool ValidarFormulario()
        {
            bool ok = true;

            if (dpFechaReserva.SelectedDate.Value < DateTime.Now.Date)
            {
                MessageBox.Show(
                    "La fecha para la reserva debe de ser posterior o igual al dia de hoy",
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
