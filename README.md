# ServiceAdmin

## Descripción

ServiceAdmin es una aplicación de escritorio desarrollada en VB.NET que permite gestionar un taller de reparación de servicios técnicos. La aplicación facilita la administración de clientes, servicios de reparación y presupuestos de manera integral.

## Características Principales

### 🏢 Gestión de Clientes
- Registro y administración de información de clientes
- Almacenamiento de datos de contacto (nombre, dirección, teléfono, email)
- Códigos únicos de identificación para cada cliente

### 🔧 Gestión de Servicios
- Registro de productos para reparación
- Seguimiento del estado de reparación:
  - **Revisado**: Indica si el producto ha sido evaluado
  - **Reparado**: Estado de finalización de la reparación
  - **Entregado**: Control de entrega al cliente
- Información detallada del servicio:
  - Nombre y modelo del producto
  - Descripción del producto
  - Descripción de la falla reportada
  - Repuestos necesarios y sus costos
  - Fecha de ingreso

### 💰 Sistema de Presupuestos
- Generación de presupuestos detallados
- Cálculo de costos:
  - Costo de repuestos
  - Mano de obra
  - Ganancia total
- Estado de aceptación del presupuesto por parte del cliente

### 🔄 Funciones Auxiliares
- **Conversión de números a texto**: Funcionalidad para convertir valores numéricos a su representación en palabras (útil para facturación)
- **Conexión a base de datos**: Sistema robusto de conexión mediante ODBC

## Estructura del Proyecto

```
ServiceAdmin/
├── Form1.vb (MenuInicio)     # Ventana principal del menú
├── AgregarService.vb         # Formulario para agregar nuevos servicios
├── EditarService.vb          # Formulario para editar servicios existentes
├── Cliente.vb                # Formulario de gestión de clientes
├── Module1.vb                # Módulo con funciones compartidas y conexión DB
├── App.config                # Configuración de la aplicación
└── BD ServiceAdmin.sql       # Script de creación de base de datos
```

## Base de Datos

El sistema utiliza una base de datos MySQL con las siguientes tablas:

### Tabla `cliente`
- `codCliente` (Primary Key): Código único del cliente
- `nombre`: Nombre completo del cliente
- `direccion`: Dirección del cliente
- `tel`: Número de teléfono
- `email`: Correo electrónico

### Tabla `service`
- `codService` (Primary Key): Código único del servicio
- `codCliente` (Foreign Key): Referencia al cliente
- `fecha`: Fecha de ingreso del servicio
- `nomProducto`: Nombre del producto a reparar
- `modelo`: Modelo del producto
- `descrip`: Descripción del producto
- `descripFalla`: Descripción de la falla
- `revisado`: Estado de revisión (boolean)
- `repuesto`: Repuestos necesarios
- `costoRepuesto`: Costo de los repuestos
- `reparado`: Estado de reparación (boolean)
- `entregado`: Estado de entrega (boolean)

### Tabla `presupuesto`
- `codPresupuesto` (Primary Key): Código único del presupuesto
- `codService` (Foreign Key): Referencia al servicio
- `costo`: Costo total
- `manoDeObra`: Costo de mano de obra
- `gananciaTotal`: Ganancia total calculada
- `aceptado`: Estado de aceptación (boolean)

## Requisitos del Sistema

### Software Necesario
- **.NET Framework 4.0** o superior
- **Visual Studio** (para desarrollo)
- **MySQL Server** (para la base de datos)
- **MySQL ODBC Driver** (para la conexión)

### Configuración de Base de Datos
1. Ejecutar el script `BD ServiceAdmin.sql` para crear la base de datos
2. Configurar un DSN ODBC llamado "service" que apunte a la base de datos
3. Verificar la conexión desde el panel de control de ODBC

## Uso de la Aplicación

1. **Menú Principal**: Al iniciar, se presenta el menú principal con opciones para agregar y editar servicios
2. **Agregar Servicio**: Permite registrar nuevos servicios y acceder a la gestión de clientes
3. **Editar Servicio**: Funcionalidad para modificar servicios existentes
4. **Gestión de Clientes**: Registro y mantenimiento de información de clientes

## Tecnologías Utilizadas

- **Lenguaje**: Visual Basic .NET (VB.NET)
- **Framework**: .NET Framework 4.0
- **Base de Datos**: MySQL
- **Conectividad**: ODBC (Open Database Connectivity)
- **Interfaz**: Windows Forms

## Contribución

Las contribuciones son bienvenidas. Para contribuir:

1. Fork el proyecto
2. Crear una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir un Pull Request

## Autor

**Lucas I. Borrat** - [LucasIBorrat](https://github.com/LucasIBorrat)

## Estado del Proyecto

🚧 **En Desarrollo** - Este proyecto está en desarrollo activo. Algunas funcionalidades pueden estar incompletas.

---

*Para más información o soporte, por favor contacta al desarrollador a través de GitHub.*