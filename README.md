# 🛡️ Sistema de Gestión de Seguros - API LAFISE

[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-512bd4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927?style=flat&logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)

## 📌 Propósito de la API
Esta API fue diseñada para centralizar y automatizar la gestión de **Cobranza y Pagos** dentro del ecosistema de seguros. Su objetivo principal es permitir la trazabilidad completa desde la emisión de una póliza hasta el registro de pagos, validando en tiempo real la existencia de clientes y planes asociados para minimizar errores humanos en la operación financiera.

---

## 🚀 Funcionalidades Principales
* **Gestión de Pólizas:** Consulta detallada de pólizas incluyendo datos del cliente y plan contratado.
* **Control de Cobranza:** Registro, edición y eliminación de pagos.
* **Validación Dinámica:** Verificación asíncrona de existencia de pólizas mediante ID antes de procesar cualquier transacción.
* **Filtros Avanzados:** Búsqueda predictiva de registros por número de póliza, nombre de cliente o método de pago.
* **Resumen de Clientes:** Endpoint especializado para obtener la cantidad de pólizas y total pagado por cada cliente.
* **Integración con UI:** Interfaz amigable desarrollada con Bootstrap 5 y SweetAlert2.

---

## 🛠️ Tecnologías Utilizadas
### **Backend**
* **Framework:** ASP.NET Core Web API (versión 8.0)
* **ORM:** Entity Framework Core
* **Serialización:** System.Text.Json con manejo de ignorado de ciclos de referencia.
* **Arquitectura:** Controlador-Servicio (MVC simplificado para API).

### **Frontend (Cliente)**
* **Lenguajes:** HTML5, CSS3, JavaScript (ES6+)
* **Estilos:** Bootstrap 5.3.2
* **Alertas:** SweetAlert2 (Notificaciones interactivas)

### **Base de Datos**
* **Motor:** Microsoft SQL Server

---

## ⚙️ Configuración del Entorno

### 1. Requisitos Previos
* [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
* [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms)
* Visual Studio 2022 o VS Code

### 2. Base de Datos (Instrucciones de Ejecución)
Sigue estos pasos para preparar la base de datos:
1.  Localiza el archivo ubicado en `/DB/script.sql`.
2.  Abre **SQL Server Management Studio**.
3.  Conéctate a tu instancia local.
4.  Haz clic en **"New Query"** y pega el contenido del script (o arrastra el archivo al editor).
5.  Presiona **F5** para ejecutar. Esto creará la base de datos `SegurosLafiseDB` y las tablas con datos de prueba.

### 3. Conexión de la API
Edita el archivo `appsettings.json` en la raíz del proyecto y actualiza tu `ConnectionString`:

```json
"ConnectionStrings": {
  "SegurosConnection": "Server=localhost;Database=SegurosLafiseDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
