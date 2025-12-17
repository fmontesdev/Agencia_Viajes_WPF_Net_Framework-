using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Viajes.Controller;
using ViajesWPF.View.Views;

namespace ViajesWPF.View
{
    public partial class MainWindow : Window
    {
        // Instancias únicas de las vistas (que se reutilizan)
        private ClientesView _clientesView;
        private ReservasView _reservasView;

        public MainWindow()
        {
            InitializeComponent();
            // Carga la vista Dashboard por defecto
            MostrarVista(new DashboardView());
        }

        // Método para cambiar la vista en el ContentControl
        private void MostrarVista(UserControl vista)
        {
            switch (vista)
            {
                case DashboardView _:
                    // Crea una nueva instancia cada vez (para recargar datos automáticamente)
                    vista = new DashboardView();
                    // Actualiza el título
                    txtTitulo.Text = "Panel de Estadísticas";
                    break;
                case ClientesView _:
                    // Asegura que solo haya una instancia de ClientesView
                    if (_clientesView == null)
                        _clientesView = new ClientesView();
                    vista = _clientesView;
                    // Actualiza el título
                    txtTitulo.Text = "Gestión de Clientes";
                    break;
                case ViajesView _:
                    // Crea una nueva instancia cada vez (para recargar datos automáticamente)
                    vista = new ViajesView();
                    // Actualiza el título
                    txtTitulo.Text = "Gestión de Viajes";
                    break;
                case ReservasView _:
                    // Asegura que solo haya una instancia de ReservasView
                    if (_reservasView == null)
                        _reservasView = new ReservasView();
                    vista = _reservasView;
                    // Actualiza el título
                    txtTitulo.Text = "Gestión de Reservas";
                    break;
            }
            // Cambia el contenido del ContentControl a la vista seleccionada
            MainContent.Content = vista;
        }

        // Manejadores de eventos para los botones del menú
        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            MostrarVista(new DashboardView());
        }

        private void BtnClientes_Click(object sender, RoutedEventArgs e)
        {
            MostrarVista(new ClientesView());
        }

        private void BtnViajes_Click(object sender, RoutedEventArgs e)
        {
            MostrarVista(new ViajesView());
        }

        private void BtnReservas_Click(object sender, RoutedEventArgs e)
        {
            MostrarVista(new ReservasView());
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            // Confirma la salida de la aplicación
            var resultado = MessageBox.Show(
                "¿Está seguro que desea salir?",
                "Confirmar salida",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (resultado == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        // Métodos públicos para controlar el overlay desde las vistas
        public void MostrarOverlay()
        {
            ModalOverlay.Visibility = Visibility.Visible;
        }

        public void OcultarOverlay()
        {
            ModalOverlay.Visibility = Visibility.Collapsed;
        }
    }
}
