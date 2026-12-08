# Gestión Clínica de Cirugía Plástica — Tanger Clinic

Proyecto Final de **Programación IV** desarrollado por **Leanny** y **Andhy**.

[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=lea2018_GestionCirugiaPlastica_ProyectoFinal&metric=alert_status)](https://sonarcloud.io/summary/overall?id=lea2018_GestionCirugiaPlastica_ProyectoFinal)
[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=lea2018_GestionCirugiaPlastica_ProyectoFinal&metric=reliability_rating)](https://sonarcloud.io/summary/overall?id=lea2018_GestionCirugiaPlastica_ProyectoFinal)
[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=lea2018_GestionCirugiaPlastica_ProyectoFinal&metric=security_rating)](https://sonarcloud.io/summary/overall?id=lea2018_GestionCirugiaPlastica_ProyectoFinal)
[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=lea2018_GestionCirugiaPlastica_ProyectoFinal&metric=sqale_rating)](https://sonarcloud.io/summary/overall?id=lea2018_GestionCirugiaPlastica_ProyectoFinal)

- **Panel público de SonarCloud**: https://sonarcloud.io/summary/overall?id=lea2018_GestionCirugiaPlastica_ProyectoFinal

---

## Arquitectura del Proyecto (Clean Architecture)

La solución `GestionCirugiaPlastica.slnx` está organizada por capas desacopladas y tres clientes que consumen la API REST:

| Proyecto | Responsabilidad |
| --- | --- |
| `GestionCirugiaPlastica.Infrastructure` | Contexto de EF Core (`GestionCirugiaPlasticaContext`) y modelos de entidades generados a partir del esquema SQL Server. |
| `GestionCirugiaPlastica.Application` | Lógica de negocio, validaciones y servicios que estandarizan sus respuestas con `Aplicada1.Core` (`Result`, `Result<T>`). |
| `GestionCirugiaPlastica.API` | API REST en .NET 10 con autenticación JWT, documentación OpenAPI/Scalar y controladores por módulo. |
| `GestionCirugiaPlastica.Blazor` | Cliente web en Blazor WebAssembly con soporte de roles y portal público/paciente. |
| `GestionCirugiaPlastica.WinForms` | Aplicación de escritorio Windows (.NET 10 Windows Forms) con formularios diseñados en Visual Studio (`MainForm`, `PublicAppointmentForm`, `PatientForm`, `AppointmentForm`, `PatientRegisterForm`, `EntityDialog`) y `UserControl` en `Controls/`. |
| `GestionCirugiaPlastica.Android` | Cliente móvil nativo en Kotlin / Jetpack Compose (`app/`) con consumo REST vía Retrofit y bloqueo de dependencias Gradle. |
| `GestionCirugiaPlastica.Application.UnitTests` | Suite de pruebas unitarias automatizadas (431 pruebas). |

---

## Requisitos Previos

- **.NET 10 SDK**
- **SQL Server / SQL Server Express**
- **Android Studio** (opcional, para ejecutar `GestionCirugiaPlastica.Android`)

---

## Pasos de Ejecución

### 1. Base de Datos (SQL Server)
1. Ejecuta el script principal en `Scrip/BaseDatosCompleta_Azure.sql` (o `Scrip/Scrip Gestion Cirugia Plastica.sql` seguido de `Scrip/SincronizarEsquemaCompleto.sql`) en tu instancia de SQL Server.
2. Verifica la cadena de conexión `DefaultConnection` en `GestionCirugiaPlastica.API/appsettings.json` (o configúrala con *User Secrets* para tu instancia local).

### 2. Ejecutar la API REST (`GestionCirugiaPlastica.API`)
```powershell
dotnet run --project GestionCirugiaPlastica.API\GestionCirugiaPlastica.Api.csproj
```
La API escucha por defecto en `https://localhost:7214` y `http://localhost:5258`.

### 3. Ejecutar el cliente Web (`GestionCirugiaPlastica.Blazor`)
```powershell
dotnet run --project GestionCirugiaPlastica.Blazor\GestionCirugiaPlastica.Blazor.csproj
```

### 4. Ejecutar el cliente de Escritorio (`GestionCirugiaPlastica.WinForms`)
En Windows (o directamente desde Visual Studio):
```powershell
dotnet run --project GestionCirugiaPlastica.WinForms\GestionCirugiaPlastica.WinForms.csproj
```
*(Configura `Api:BaseUrl` en `GestionCirugiaPlastica.WinForms/appsettings.json` si usas un puerto distinto).*

### 5. Ejecutar el cliente Móvil (`GestionCirugiaPlastica.Android`)
1. Abre la carpeta `GestionCirugiaPlastica.Android` en **Android Studio**.
2. Sincroniza Gradle y ejecuta la app en un emulador o dispositivo físico (en emulador Android, la URL local del host es `http://10.0.2.2:5258/`).

---

## Pruebas Automatizadas y CI/CD

Para ejecutar todas las pruebas unitarias localmente:
```powershell
dotnet restore GestionCirugiaPlastica.slnx -p:EnableWindowsTargeting=true
dotnet build GestionCirugiaPlastica.slnx --configuration Release --no-restore -p:EnableWindowsTargeting=true
dotnet test GestionCirugiaPlastica.slnx --configuration Release --no-build --verbosity minimal
```

El pipeline de integración continua está definido en `.github/workflows/dotnet.yml` y se ejecuta automáticamente en cada `push` y `pull_request` hacia `main`.
