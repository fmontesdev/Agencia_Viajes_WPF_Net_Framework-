# Agencia de Viajes - Sistema de Gestión

Sistema de gestión para agencias de viajes desarrollado en **Windows Presentation Foundation (WPF)** con **.NET Framework 4.8**.

## Objetivo

Gestionar clientes, viajes y reservas de una agencia de viajes mediante una interfaz gráfica intuitiva con operaciones CRUD completas.

## Arquitectura MVC

- **ViajesWPF.View**: Interfaz de usuario (WPF con XAML)
- **Viajes.Controller**: Lógica de negocio (APIs, DTOs y Mappers)
- **Viajes.Model**: Acceso a datos (Entity Framework, Repositorios)

## Estructura de la Aplicación

### 🏠 **Ventana Principal** (`MainWindow`)
Punto de entrada de la aplicación que contiene:
- **Menú lateral** con navegación entre las diferentes vistas
- **Área de contenido** donde se cargan dinámicamente las vistas (Dashboard, Clientes, Viajes, Reservas)
- **Sistema de overlay** para ventanas modales

---

## Pantallas y Funcionalidades

### 📊 **Dashboard** (`DashboardView`)
Panel con estadísticas generales:
- Visualizar total de clientes
- Visualizar total de viajes
- Visualizar total de reservas
- Visualizar ticket medio de reservas

---

### 👥 **Gestión de Clientes** (`ClientesView`)
- **Listar** todos los clientes en DataGrid
- **Crear** nuevo cliente mediante ventana modal (`NuevoClienteWindow`)
- **Editar** datos de cliente existente
- **Eliminar** cliente (valida reservas activas)
- Validación de formato de email
- Interfaz moderna con placeholders y estilos personalizados

---

### ✈️ **Gestión de Viajes** (`ViajesView`)
- **Listar** todos los viajes disponibles en DataGrid
- **Crear** nuevo viaje mediante ventana modal (`NuevoViajeWindow`)
- **Editar** datos de viaje existente
- **Eliminar** viaje (valida reservas activas e historial)
- Control de plazas disponibles
- Actualización automática de plazas al crear/cancelar reservas

---

### 📋 **Gestión de Reservas** (`ReservasView`)
- **Listar** todas las reservas en DataGrid
- **Crear** nueva reserva mediante ventana modal (`NuevaReservaWindow`)
- **Editar** fecha de reserva existente
- **Cancelar** (eliminar) reserva
- **Buscar** por cliente o destino con filtros en tiempo real
- **ComboBox editables** con autocompletado para cliente y viaje
- Validación de fechas (no permite fechas pasadas)
- Decremento automático de plazas al crear reserva
- Incremento automático de plazas al cancelar reserva
- Filtrado dinámico de viajes con plazas disponibles

---

## Características Técnicas

### Interfaz de Usuario (WPF)
✅ **WPF con XAML** para interfaz moderna y declarativa  
✅ **Ventanas modales** con overlay oscuro  
✅ **Estilos reutilizables** y temas consistentes  
✅ **Placeholders** en campos de texto y ComboBox  
✅ **ComboBox editables** con filtrado en tiempo real  
✅ **DataGrid personalizado** con estilos modernos  
✅ **Navegación fluida** entre vistas mediante menú lateral

### Arquitectura y Lógica de Negocio
✅ **Arquitectura MVC** en 3 capas separadas (Model, View, Controller) 
✅ **Entity Framework** para acceso a datos  
✅ **Operaciones asíncronas** (async/await)  
✅ **Patrón Repository** para abstracción de datos  
✅ **DTOs y Mappers** para separación de capas  
✅ **Validaciones de negocio** robustas  
✅ **Manejo de errores SQL** con mensajes descriptivos  
✅ **Mensajes de confirmación** intuitivos  

## Base de Datos

Entidades principales:
- **Clientes**: Id, Nombre, Apellidos, Email
- **Viajes**: Id, Destino, Precio, PlazasDisponibles
- **Reservas**: Id, IdCliente, IdViaje, FechaReserva

Relaciones:
- Un cliente puede tener múltiples reservas
- Un viaje puede tener múltiples reservas
- Una reserva pertenece a un cliente y un viaje
