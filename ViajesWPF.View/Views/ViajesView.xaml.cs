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
    public partial class ViajesView : UserControl
    {
        // Instancias de las APIs
        private readonly ViajesAPI _viajesApi = new ViajesAPI();
        private readonly ReservasAPI _reservasApi = new ReservasAPI();
        // Lista local de viajes
        private List<ViajeDto> _viajes = new List<ViajeDto>();

        public ViajesView()
        {
            InitializeComponent();
            this.dgViajes.SelectionChanged += DgViajes_SelectionChanged;
        }

        private async void ViajesView_Loaded(object sender, RoutedEventArgs e)
        {
            // Resaltar solo fila seleccionada
            ResaltarFilaSeleccionada();

            // Carga la lista de viajes desde la base de datos
            await CargarViajes();

            // Refresca el DataGrid y actualiza las estadísticas
            RefrescarGrid();
            ActualizarTotal();

            // Selecciona la primera fila al cargar el formulario
            SeleccionarPrimeraFila();
        }

        // Carga la lista de viajes desde la base de datos
        private async Task CargarViajes()
        {
            try
            {
                _viajes = await _viajesApi.ObtenerViajesAsync();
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

        // Refresca el DataGrid con la lista de viajes
        private void RefrescarGrid()
        {
            // Rellena el DataGrid con la lista si esta no está vacia
            if (_viajes.Count != 0)
            {
                // Enlaza el grid con la lista
                dgViajes.ItemsSource = _viajes;
            }
            else
            {
                dgViajes.ItemsSource = null;
                LimpiarCampos();
            }
        }

        // Selecciona la primera fila del DataGrid
        private void SeleccionarPrimeraFila()
        {
            if (dgViajes.Items.Count > 0)
            {
                // Marca la primera fila completa
                dgViajes.SelectedIndex = 0;
            }
        }

        // Resalta solo la fila seleccionada en el DataGrid
        private void ResaltarFilaSeleccionada()
        {
            // Al hacer clic en cualquier celda, se selecciona toda la fila
            dgViajes.SelectionUnit = DataGridSelectionUnit.FullRow;
        }

        // Dispara al cambiar la selección en el DataGrid y carga los datos en los campos correspondientes
        private void DgViajes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Verifica que haya una fila seleccionada
            if (dgViajes.SelectedItem != null)
            {
                // Obtiene el viaje seleccionado desde el DataGrid
                ViajeDto viajeSeleccionado = dgViajes.SelectedItem as ViajeDto;
                RellenarCampos(viajeSeleccionado);
            }
        }

        // Actualiza el total de viajes mostrados
        private void ActualizarTotal()
        {
            // Total viajes
            int totalViajes = _viajes.Count;
            txtTotalViajes.Text = totalViajes.ToString();
        }

        // Rellena los campos del formulario con los datos del viaje seleccionado
        private void RellenarCampos(ViajeDto viaje)
        {
            if (viaje == null)
            {
                LimpiarCampos();
            }
            else
            {
                txtDestino.Text = viaje.Destino;
                txtPrecio.Text = viaje.Precio.ToString();
                txtPlazas.Text = viaje.PlazasDisponibles.ToString();
            }
        }

        // Limpia los campos del formulario
        private void LimpiarCampos()
        {
            txtDestino.Clear();
            txtPrecio.Clear();
            txtPlazas.Clear();
        }

        // Evento click para abrir la ventana de crear un nuevo viaje
        private async void CrearViaje_Click(object sender, RoutedEventArgs e)
        {
            // Muestra el overlay oscuro
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.MostrarOverlay();

            // Abre la ventana modal para crear un nuevo viaje
            var ventanaNuevoViaje = new NuevoViajeWindow(_viajesApi)
            {
                // Establece la ventana principal como propietaria
                Owner = mainWindow
            };
            var result = ventanaNuevoViaje.ShowDialog();

            // Oculta el overlay
            mainWindow?.OcultarOverlay();

            if (result == true)
            {
                try
                {
                    // Recarga la lista de viajes desde la base de datos
                    await CargarViajes();
                    // Refresca el DataGrid
                    RefrescarGrid();
                    // Actualiza el total de viajes
                    ActualizarTotal();

                    // Selecciona el último viaje creado
                    if (dgViajes.Items.Count > 0)
                    {
                        dgViajes.SelectedIndex = dgViajes.Items.Count - 1;
                        dgViajes.ScrollIntoView(dgViajes.Items[dgViajes.Items.Count - 1]);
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

        // Evento click para editar viaje seleccionado
        private async void EditarViaje_Click(object sender, RoutedEventArgs e)
        {
            // Verifica que haya una fila seleccionada
            if (dgViajes.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un viaje para editar", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else if (ValidarFormulario())
            {
                try
                {
                    // Obtiene el viaje seleccionado desde el DataGrid
                    ViajeDto viajeSeleccionado = dgViajes.SelectedItem as ViajeDto;

                    // Obtiene los nuevos valores desde los campos del formulario
                    string destino = txtDestino.Text;
                    decimal precio = decimal.Parse(txtPrecio.Text);
                    int plazas = int.Parse(txtPlazas.Text);

                    // Actualiza el viaje en la base de datos
                    await _viajesApi.ActualizarViajeAsync(new ViajeDto
                    {
                        IdViaje = viajeSeleccionado.IdViaje,
                        Destino = destino,
                        Precio = precio,
                        PlazasDisponibles = plazas
                    });

                    // Recarga la lista desde la base de datos para reflejar los cambios
                    await CargarViajes();
                    RefrescarGrid();

                    // Mantiene seleccionado el viaje editado
                    dgViajes.SelectedItem = _viajes.FirstOrDefault(v => v.IdViaje == viajeSeleccionado.IdViaje);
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

        // Evento click para eliminar un viaje seleccionado
        private async void EliminarViaje_Click(object sender, RoutedEventArgs e)
        {
            // Verifica que haya una fila seleccionada
            if (dgViajes.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un viaje para eliminar", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                try
                {
                    // Guarda índice actual
                    int indicePrevio = dgViajes.SelectedIndex;

                    // Obtiene el viaje seleccionado desde el DataGrid
                    ViajeDto viajeSeleccionado = dgViajes.SelectedItem as ViajeDto;

                    // Obtiene las reservas asociadas al viaje
                    List<ReservaDto> reservasViaje = viajeSeleccionado.Reservas ?? new List<ReservaDto>();

                    // Verifica si el viaje tiene reservas activas
                    List<ReservaDto> reservasActivas = reservasViaje
                        .Where(r => r.FechaReserva >= DateTime.Now).ToList();

                    // Si tiene reservas activas, no permite eliminar
                    if (reservasActivas.Count > 0)
                    {
                        MessageBox.Show(
                            "No se puede eliminar el viaje porque tiene reservas activas asociadas",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                    else
                    {
                        // Confirma con el usuario antes de eliminar, dependiendo si tiene historial de reservas o no
                        var confirmacion = MessageBoxResult.No;
                        if (reservasViaje.Count == 0)
                        {
                            confirmacion = MessageBox.Show(
                                $"¿Seguro que quieres eliminar el viaje con destino {viajeSeleccionado.Destino}?",
                                "Confirmar eliminación",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question
                            );
                        }
                        else
                        {
                            confirmacion = MessageBox.Show(
                                $"El viaje con destino {viajeSeleccionado.Destino} tiene un historial de reservas. ¿Seguro que quieres eliminarlo junto con el historial?",
                                "Confirmar eliminación",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question
                            );
                        }

                        if (confirmacion == MessageBoxResult.Yes)
                        {
                            // Elimina el viaje de la base de datos
                            await _viajesApi.EliminarViajeAsync(viajeSeleccionado.IdViaje);

                            // Recarga la lista desde la base de datos para reflejar los cambios
                            await CargarViajes();
                            RefrescarGrid();
                            ActualizarTotal();

                            // Si hay filas en el DataGrid, reposiciona la selección al eliminar y rellena campos
                            if (dgViajes.Items.Count > 0)
                            {
                                int indiceNuevo = Math.Min(indicePrevio, dgViajes.Items.Count - 1);
                                dgViajes.SelectedIndex = indiceNuevo;
                                dgViajes.ScrollIntoView(dgViajes.Items[indiceNuevo]);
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
