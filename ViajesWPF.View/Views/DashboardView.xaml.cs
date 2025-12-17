using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Controls;
using Viajes.Controller;

namespace ViajesWPF.View.Views
{
    public partial class DashboardView : UserControl
    {
        // Instancias de las APIs
        private readonly ClientesAPI _clientesApi = new ClientesAPI();
        private readonly ViajesAPI _viajesApi = new ViajesAPI();
        private readonly ReservasAPI _reservasApi = new ReservasAPI();
        // Listas locales
        private List<ClienteDto> _clientes = new List<ClienteDto>();
        private List<ViajeDto> _viajes = new List<ViajeDto>();
        private List<ReservaDto> _reservas = new List<ReservaDto>();

        public DashboardView()
        {
            InitializeComponent();
        }

        private async void DashboardView_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            // Carga todos los datos necesarios y las estadísticas
            await CargarDatos();
            CargarEstadísticas();
        }

        // Carga los datos desde las APIs
        private async Task CargarDatos()
        {
            _clientes = await _clientesApi.ObtenerClientesAsync();
            _viajes = await _viajesApi.ObtenerViajesAsync();
            _reservas = await _reservasApi.ObtenerReservasAsync();
        }

        // Carga todas las estadísticas del formulario de inicio
        private void CargarEstadísticas()
        {
            // Total de clientes
            int totalClientes = _clientes.Count;
            txtTotalClientes.Text = totalClientes.ToString();

            // Total de viajes
            int totalViajes = _viajes.Count;
            txtTotalViajes.Text = totalViajes.ToString();

            // Total de reservas
            int totalReservas = _reservas.Count;
            txtTotalReservas.Text = totalReservas.ToString();

            // Ticket medio
            decimal ticketMedio = totalReservas > 0
                ? _reservas.Average(r => r.ViajePrecio)
                : 0;
            txtTicketMedio.Text = ticketMedio.ToString("F0");
        }
    }
}
