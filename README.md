# ReportaCampus

Aplicación móvil hecha en **.NET MAUI** para **reportar daños en aulas y laboratorios** de la Escuela Politécnica Nacional, conversando con un asistente (**Remi**) en lugar de llenar un formulario.

**Autora:** Michelle Villavicencio · Escuela Politécnica Nacional

---

## 1. Problema

Cuando algo se daña en un aula, el aviso se pierde en el camino:

| Problema | Consecuencia |
|---|---|
| Se avisa de palabra o por correo, sin un canal único | Cada quien reporta como puede |
| Nadie sabe si ya se reportó | Se repiten avisos o, peor, nadie avisa |
| No hay seguimiento | El daño puede tardar semanas en repararse |

## 2. Solución

Reportar un daño es tan fácil como enviar un mensaje. La app maneja dos roles en la interfaz:

| Rol | Qué hace |
|---|---|
| **Solicitante** | Conversa con Remi, envía el reporte y sigue su avance |
| **Administrador** | Ve lo pendiente y lo asigna a un técnico en un toque |

El **técnico** aparece como persona asignada al reporte y como autor de mensajes en el chat del detalle. En esta versión no tiene una pantalla propia.

## 3. Objetivo

Implementar todas las interfaces de ReportaCampus a partir del diseño, usando en cada pantalla los controles de .NET MAUI adecuados (`Border`, `CollectionView` con `DataTemplateSelector`, `FlexLayout`, `GraphicsView`, `Entry` y `Button`) y una navegación clara con `Shell`.

## 4. Pantallas

La app tiene **6 pantallas** que forman un solo recorrido.

| # | Pantalla | Archivo | Qué muestra |
|---|---|---|---|
| 1 | **Inicio** | `Pages/InicioPage` | Saludo con el nombre del usuario, botón principal «Algo está dañado» y el último reporte activo con su anillo de progreso |
| 2 | **Asistente Remi** | `Pages/AsistentePage` | Chat que pregunta edificio, aula y qué se dañó con respuestas rápidas en burbujas, y un resumen final para confirmar |
| 3 | **Reporte enviado** | `Pages/EnviadoPage` | Confirmación con código único (por ejemplo `REP-0013`), resumen y dos salidas: ver el reporte o volver al inicio |
| 4 | **Mis reportes** | `Pages/MisReportesPage` | Selector Activos / Resueltos con totales, lista agrupada por fecha (Hoy, Esta semana, mes) y estado con texto y color |
| 5 | **Detalle del reporte** | `Pages/DetallePage` | Anillo con el paso actual (3 de 4), técnico asignado, urgencia y chat directo con el técnico |
| 6 | **Gestión (administrador)** | `Pages/GestionPage` | Contadores (sin asignar, en proceso, resueltos), selección de técnico por avatar, botón Asignar y urgencia Alta / Media / Baja en cada tarjeta |

### Flujo de navegación

```
Inicio ──► Asistente Remi ──► Reporte enviado ──► Detalle
  │                                                  ▲
  ├──────────► Mis reportes ─────────────────────────┘
  │
  └──────────► Gestión (administrador)
```

La navegación usa `Shell`. Las pestañas principales son `inicio`, `asistente`, `reportes` y `gestion`. Las pantallas `enviado` y `detalle` se abren encima mediante `Shell.GoToAsync` (por ejemplo `detalle?numero=12`).

## 5. CRUD de reportes

La app permite crear, consultar, editar y eliminar reportes.

| Operación | Dónde se hace | Cómo funciona |
|---|---|---|
| **Crear** (Create) | Asistente Remi | Remi pregunta edificio, aula y daño; al confirmar se llama a `AppState.CrearReporte` |
| **Consultar** (Read) | Inicio, Mis reportes, Detalle y Gestión | Listas agrupadas y detalle de cada reporte con su hilo de mensajes |
| **Editar** (Update) | Detalle → botón **Editar** | Cuadros de diálogo para cambiar título y lugar, y un selector de urgencia (Alta, Media, Baja). Usa `AppState.Actualizar` y deja un mensaje de sistema en el hilo |
| **Eliminar** (Delete) | Detalle → botón **Eliminar** | Pide confirmación con `DisplayAlert` y llama a `AppState.Eliminar`; luego regresa a la pantalla anterior |

Los botones Editar y Eliminar solo aparecen en los reportes propios del usuario (`EsMio`). Los datos se guardan en memoria, así que se reinician al cerrar la app.

## 6. Estados de un reporte

El avance de un reporte tiene **4 pasos**:

1. Reportado
2. Asignado
3. En proceso
4. Resuelto

| Estado | Color del anillo |
|---|---|
| Pendiente | Coral |
| En proceso | Ámbar |
| Resuelto | Verde azulado |

La **urgencia** puede ser Alta, Media o Baja. Por ejemplo, un daño de proyector o computadora se crea con urgencia Alta.

## 7. Componentes visuales de .NET MAUI

| Elemento del diseño | Control en .NET MAUI |
|---|---|
| Tarjetas redondeadas | `Border` con `StrokeShape` `RoundRectangle` |
| Chat con Remi y con el técnico | `CollectionView` + `DataTemplateSelector` (`MensajeTemplateSelector`: bot, usuario, técnico, sistema, estado) |
| Respuestas rápidas | `FlexLayout` con `Wrap` y `Button` redondeados |
| Anillos de progreso | `GraphicsView` con la clase `AnilloProgreso` (`IDrawable`) que dibuja el arco |
| Ilustración de edificio en Inicio | `GraphicsView` con `EdificioDrawable` (`IDrawable`) |
| Chips de estado | `Border` + `Label` con `EstadoAColorConverter` (`IValueConverter`) |
| Lista agrupada de reportes | `CollectionView` con `IsGrouped` y `GrupoReportes` |
| Campos de texto | `Entry` dentro de un `Border` |
| Barra flotante de navegación | Control propio `BarraFlotante` (`ContentView`), modos usuario y administrador |
| Tarjeta de asignación | Control propio `TarjetaAsignacion` (`ContentView`) |
| Avatares | `Border` con `StrokeShape` `Ellipse` |
| Diálogos | `DisplayAlert` |
| Iconos | Archivos `.svg` en `Resources/Images` |

## 8. Sistema visual

| Color | Valor | Uso |
|---|---|---|
| Verde azulado | `#0F5257` | Principal |
| Coral | `#F2765E` | Acción |
| Tinta | `#10282A` | Texto |
| Menta | `#D5ECE6` | Selección |
| Fondo | `#EEF3F1` | Pantallas |
| Ámbar | `#C99A1A` | Progreso |

- Tipografía del diseño: **Nunito** (ExtraBold para títulos, Regular para texto). El proyecto actual usa **Open Sans** (`OpenSansSemibold` y `OpenSansRegular`, registradas en `MauiProgram.cs`). Para cambiarla, ajusta `FuenteTexto` y `FuenteTitulo` en `App.xaml`.
- Los colores están definidos en `App.xaml` y en `Services/Paleta.cs` para usarlos desde C#.
- La app siempre se muestra en **modo claro**, aunque el sistema esté en modo oscuro (`AppShell.xaml.cs`).

## 9. Estructura del proyecto

```
ReportaCampus/
├── ReportaCampus.slnx
└── ReportaCampus/
    ├── App.xaml / App.xaml.cs        Estilos y colores globales
    ├── AppShell.xaml / .cs           Navegación con Shell y rutas
    ├── MauiProgram.cs                Configuración de la app
    ├── Pages/                        Las 6 pantallas (XAML + C#)
    ├── Controls/                     BarraFlotante, TarjetaAsignacion, AnilloProgreso,
    │                                 EdificioDrawable, MensajeTemplateSelector
    ├── Converters/                   EstadoAColorConverter
    ├── Models/                       Reporte, Tecnico, MensajeChat, GrupoReportes, enums
    ├── Services/                     AppState (datos de ejemplo), Paleta (colores)
    ├── Platforms/                    Código específico de cada plataforma
    └── Resources/Images/             Iconos SVG
```

## 10. Datos

La app **no usa servidor ni base de datos**. `Services/AppState.cs` carga datos de ejemplo: un usuario (María), tres técnicos (Jorge Andrade, Ana Vega y Luis Mena), reportes activos, un reporte de otra persona para el administrador y ocho reportes resueltos. Los reportes nuevos creados con Remi se guardan solo mientras la app está abierta.

## 11. Requisitos y ejecución

- Visual Studio 2022 o superior con la carga de trabajo **.NET Multi-platform App UI (MAUI)**
- SDK de .NET compatible con el proyecto (ver `TargetFrameworks` en `ReportaCampus.csproj`: Android, iOS, Mac Catalyst y Windows)

Pasos:

1. Clona el repositorio.
2. Abre `ReportaCampus.slnx` en Visual Studio.
3. Elige el destino (emulador de Android o **Windows Machine**).
4. Pulsa **Iniciar** (`F5`).

## 12. Alcance actual

- Incluidas: las 6 interfaces, navegación entre ellas, chat simulado con Remi, CRUD de reportes y datos de ejemplo.
- No incluidas: inicio de sesión real, servidor, notificaciones y subida real de fotos.
