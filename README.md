# Club de Recetas Compartidas

Aplicación web ASP.NET Core MVC (.NET 10) para compartir recetas. Los usuarios se registran, publican recetas (que revisa un administrador antes de mostrarlas) y guardan sus favoritas.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Acceso a la base de datos SQL Server del proyecto
- (Opcional) Una cuenta de Gmail para enviar emails

## Puesta en marcha

1. Clona el repositorio y abre `ClubRecetasCompartidas.slnx` con Rider o Visual Studio.
2. Configura la conexión a la base de datos (ver abajo).
3. (Opcional) Configura el envío de emails (ver abajo).
4. Ejecuta el proyecto `ClubRecetasCompartidas` con el perfil `https` o `http`.

Desde la terminal:

```bash
dotnet run --project ClubRecetasCompartidas --launch-profile https
```

## Configuración

### Base de datos

La cadena de conexión de `appsettings.json` usa marcadores que se sustituyen al arrancar por variables de entorno:

| Variable | Descripción |
|---|---|
| `SERVIDOR_SQL` | Servidor y puerto (`host,puerto`) |
| `DATABASE_NOMBRE` | Nombre de la base de datos |
| `USUARIO_SQL` | Usuario de SQL Server |
| `CLAVE_SQL` | Contraseña de SQL Server |

Los perfiles de `Properties/launchSettings.json` ya las definen para desarrollo.

### Envío de emails (Gmail)

Los emails se envían con [MailKit](https://github.com/jstedfast/MailKit) desde `Tools/EmailHelper.cs`. Host, puerto y nombre del remitente están en la sección `Email` de `appsettings.json`. **Las credenciales no se suben al repositorio**: cada desarrollador las guarda con [user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets).

1. En la cuenta de Gmail que vaya a enviar los correos, activa la verificación en dos pasos.
2. Crea una contraseña de aplicación en <https://myaccount.google.com/apppasswords>.
3. Guarda las credenciales:

```bash
dotnet user-secrets set "Email:Usuario"   "cuenta@gmail.com"     --project ClubRecetasCompartidas
dotnet user-secrets set "Email:Clave"     "xxxx xxxx xxxx xxxx"  --project ClubRecetasCompartidas
# Opcional: dirección que verá el destinatario como remitente
dotnet user-secrets set "Email:Remitente" "cuenta+app@gmail.com" --project ClubRecetasCompartidas
```

- `Email:Usuario` debe ser la cuenta **real** dueña de la contraseña de aplicación (sin `+alias`).
- `Email:Remitente` puede ser una variante `+alias` de esa cuenta. Si se deja vacío se usa `Email:Usuario`.
- Desde Rider también se pueden editar: clic derecho en el proyecto → **Tools → Open Project User Secrets**.

Otros comandos útiles:

```bash
dotnet user-secrets list   --project ClubRecetasCompartidas   # muestra los valores (¡incluida la clave!)
dotnet user-secrets remove "Email:Remitente" --project ClubRecetasCompartidas
dotnet user-secrets clear  --project ClubRecetasCompartidas
```

Sin credenciales la aplicación funciona igual: no envía emails y lo indica en el log.

> Si te envías un email a ti mismo, Gmail lo guarda en **Enviados** y no en la bandeja de entrada. Para probar, usa otra dirección como destinatario.

## Funcionalidades de email

| Email | Cuándo se envía |
|---|---|
| Bienvenida | Al registrarse (`AutenticationController.SignUp`) |
| Cambio de email | Al cambiarlo en Configuración (`UsuarioController.ChangeEmail`). Se avisa a la dirección antigua y a la nueva |
| Receta publicada | Cuando el administrador acepta una receta (`EditorController.AceptarReceta`) |
| Receta rechazada | Función `EnviarRecetaRechazadaAsync` disponible; todavía no hay acción de rechazar que la llame |
| Código de recuperación | Al pedir restablecer la contraseña |

Si un envío falla, se registra el error en el log y la acción continúa: un problema con el correo no impide registrarse ni publicar una receta.

Para enviar un email nuevo, inyecta `EmailHelper` en el constructor del controlador y llama a `EnviarEmailAsync(destinatario, asunto, cuerpoHtml)` o crea una función específica en `EmailHelper`. Escapa con `WebUtility.HtmlEncode` cualquier dato que venga del usuario.

## Recuperación de contraseña

1. En el Login, enlace **"¿Has olvidado tu contraseña?"** → `Autentication/OlvidePassword`.
2. El usuario escribe su **NickName** (el email no es único en la base de datos) y recibe un código de 6 dígitos en su email.
3. En `Autentication/ResetPassword` introduce el código y la nueva contraseña.

Detalles (`Tools/CodigoRecuperacionHelper.cs`):

- El código caduca a los **15 minutos**, es de **un solo uso** y se anula tras **5 intentos fallidos**.
- Se guarda **en memoria**, no en la base de datos: si la aplicación se reinicia, hay que pedir otro.
- La página muestra el mismo mensaje exista o no el usuario, para no revelar qué cuentas existen.

## Estructura

```
ClubRecetasCompartidas/
├── Controllers/   Controladores MVC (Home, Receta, Editor, Usuario, Autentication)
├── Dal/           Contexto y entidades de EF Core (generados con EF Core Power Tools)
├── Models/        ViewModels
├── Tools/         Utilidades: PasswordHelper, EmailHelper, CodigoRecuperacionHelper
├── Views/         Vistas Razor
└── wwwroot/       Archivos estáticos
DAL/               Proyecto de acceso a datos
```

## Problemas conocidos

### "The view 'Index' was not found" en Linux (Fedora Atomic / Silverblue / Bazzite)

En estos sistemas `/home` es un enlace a `/var/home`. Rider puede compilar con las dos rutas mezcladas y MSBuild registraba las vistas solo por su nombre (`/Index.cshtml` en lugar de `/Views/Home/Index.cshtml`). Está resuelto en `ClubRecetasCompartidas.csproj` fijando el `TargetPath` de los `.cshtml`; en Windows o en otros Linux no cambia nada. Si vuelve a aparecer, haz **Build → Rebuild Solution**.

### "libhostpolicy.so ... was not found" al ejecutar

Significa que en `bin/` falta la DLL de la aplicación porque una compilación quedó a medias (por ejemplo, dos compilaciones a la vez desde Rider y la terminal). Vuelve a compilar con **Build → Rebuild Solution** y revisa la ventana **Build** de Rider si da errores.
