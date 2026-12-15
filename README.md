# Club de Recetas Compartidas

Aplicación web ASP.NET Core MVC (.NET 10) para compartir recetas. Los usuarios se registran, publican recetas (que revisa un administrador antes de mostrarlas) y guardan sus favoritas.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Acceso a la base de datos SQL Server del proyecto
- (Opcional) Una cuenta de Gmail para enviar emails

## Puesta en marcha

1. Clona el repositorio y abre `ClubRecetasCompartidas.slnx` con Rider o Visual Studio.
2. Guarda los user-secrets de la base de datos (ver abajo): sin ellos la app no conecta.
3. (Opcional) Configura el envío de emails (ver abajo).
4. Ejecuta el proyecto `ClubRecetasCompartidas` con el perfil `https` o `http`.

Desde la terminal:

```bash
dotnet run --project ClubRecetasCompartidas --launch-profile https
```

## Configuración

### Base de datos

La cadena de conexión de `appsettings.json` usa marcadores que se sustituyen al arrancar por valores de la configuración: **user-secrets** en desarrollo y variables de entorno en producción. **No se guardan en el repositorio** (tampoco en `Properties/launchSettings.json`).

| Secreto (user-secrets / variable de entorno) | Descripción |
|---|---|
| `SERVIDOR_SQL` | Servidor y puerto (`host,puerto`) |
| `DATABASE_NOMBRE` | Nombre de la base de datos |
| `USUARIO_SQL` | Usuario de SQL Server |
| `CLAVE_SQL` | Contraseña de SQL Server |

Guárdalos una vez en tu máquina:

```bash
dotnet user-secrets set "SERVIDOR_SQL"    "host,1433"           --project ClubRecetasCompartidas
dotnet user-secrets set "DATABASE_NOMBRE" "ClubRecetasCompartidas" --project ClubRecetasCompartidas
dotnet user-secrets set "USUARIO_SQL"     "usuario"             --project ClubRecetasCompartidas
dotnet user-secrets set "CLAVE_SQL"       "contraseña"          --project ClubRecetasCompartidas
```

Sin ellos la conexión queda vacía y la aplicación no puede acceder a los datos. Se pueden pedir a quien administre la base de datos del proyecto.

#### Cambios de esquema

El proyecto es *database-first*: los cambios se hacen directamente en la base de datos y después se regeneran las entidades de `Dal/` con **EF Core Power Tools**.

| Tabla | Columna | Tipo | Notas |
|---|---|---|---|
| `Usuario` | `EmailVerificado` | `bit NOT NULL`, por defecto `0` | Los usuarios que ya existían se marcan a `1` |

Si la aplicación da *"Invalid column name 'EmailVerificado'"*, falta añadir esa columna en tu base de datos.

#### Regenerar las entidades

- **Visual Studio:** extensión EF Core Power Tools, usa `efpt.config.json`.
- **Terminal (Linux/macOS/Windows):** herramienta `efcpt`, usa `efcpt-config.json` (misma configuración: salida en `Dal/Models` y `Dal/Data`, sin pluralizar nombres).

```bash
dotnet tool install -g ErikEJ.EFCorePowerTools.Cli
cd ClubRecetasCompartidas
efcpt "Server=...;Database=ClubRecetasCompartidas;User ID=...;Password=...;Encrypt=True;TrustServerCertificate=True;" mssql
```

Revisa después el resultado con `git diff -- Dal/`: se pierde cualquier cambio hecho a mano en esos archivos.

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

### Resumen de secretos

Los de base de datos son **obligatorios** para que la web acceda a los datos. Los de email e IA no: sin ellos la web funciona, pero sin la función correspondiente.

| Secreto (user-secrets) | Variable de entorno (producción) | Para qué sirve |
|---|---|---|
| `SERVIDOR_SQL` | `SERVIDOR_SQL` | Servidor y puerto de SQL Server (`host,puerto`) |
| `DATABASE_NOMBRE` | `DATABASE_NOMBRE` | Nombre de la base de datos |
| `USUARIO_SQL` | `USUARIO_SQL` | Usuario de SQL Server |
| `CLAVE_SQL` | `CLAVE_SQL` | Contraseña de SQL Server |
| `Email:Usuario` | `Email__Usuario` | Cuenta de Gmail que envía los correos |
| `Email:Clave` | `Email__Clave` | Contraseña de aplicación de esa cuenta |
| `Email:Remitente` | `Email__Remitente` | Dirección que ve el destinatario (opcional) |
| `Gemini:ApiKey` | `Gemini__ApiKey` | Clave de Google AI Studio para el análisis de recetas con IA |

Para listar los que tienes guardados: `dotnet user-secrets list --project ClubRecetasCompartidas`.

## Navegación

- La barra superior muestra **Home**, **Favoritos** y, con la sesión iniciada, **Crear receta**.
- El menú del usuario (nombre arriba a la derecha) contiene **Mis recetas** y **Ajustes**. Si el usuario es administrador, también **Panel Admin** (`Editor/ListadoEditor`), con las recetas pendientes de revisar.

## Formulario de receta (crear y modificar)

**Crear receta** (`Receta/CrearReceta`) y **Modificar receta** (`Editor/ModificarRecetaEditor`, solo recetas propias aún no publicadas) comparten el mismo formulario y el mismo modelo, `CrearRecetaViewModel`. `IdReceta` vale `0` al crear y el id de la receta al modificar.

| Pieza | Dónde |
|---|---|
| Formulario (nombre, comensales/tiempo/dificultad, fotos, ingredientes, electrodomésticos, categorías, elaboración) | `Views/Shared/_FormRecetaPartial.cshtml` |
| Modales para añadir ingredientes, electrodomésticos y tipos de comida | `Views/Shared/Modales/` |
| Scripts del formulario y los modales | `Views/Shared/Modales/_ScriptsFormRecetaPartial.cshtml` y `wwwroot/js/modal-lista.js` |
| Carga de desplegables, nombres de las líneas y validación de ids y repetidos | `Tools/RecetaFormulario.cs` |

- Los ingredientes, electrodomésticos y categorías se añaden y se quitan desde los modales. Cada línea lleva inputs ocultos `Ingredientes[i].Campo` para que el binding funcione al enviar.
- Al modificar, las líneas que siguen se actualizan, las quitadas se borran y las nuevas se añaden. Las fotos nuevas se **suman** a las anteriores.
- Se aplican las mismas reglas en los dos casos: comensales de 1 a 10, tiempo de 1 a 200 minutos, elaboración de 10 a 15000 caracteres y al menos un tipo de comida.
- Si el administrador rechazó la receta, al guardar los cambios vuelve a su cola de revisión.
- Para añadir un campo al formulario, cámbialo en `CrearRecetaViewModel` y en `_FormRecetaPartial`: los dos casos lo reciben a la vez.

## Revisión de recetas (administrador)

En el detalle de una receta pendiente (`Editor/DetalleRecetaEditor`) el administrador ve un único panel **"Revisión de la receta"**, centrado bajo la receta:

- **✔ Aceptar y publicar:** un solo clic y la receta queda publicada. No pide confirmación y se avisa al autor por email.
- **✖ Rechazar receta:** exige un motivo (máximo 500 caracteres), pide confirmación y se avisa al autor por email.
- **✨ Analizar con IA:** opinión orientativa, ver [Análisis de recetas con IA](#análisis-de-recetas-con-ia-gemini).

Aceptar y rechazar solo actúan si la receta sigue pendiente, para no pisar la decisión de otro administrador.

## Funcionalidades de email

| Email | Cuándo se envía |
|---|---|
| Bienvenida (con código de verificación) | Al registrarse (`AutenticationController.SignUp`) |
| Código de verificación | Al pedir otro código desde el aviso (`UsuarioController.ReenviarVerificacion`) |
| Código para cambiar el email | Al cambiarlo en Configuración, a la dirección **nueva** (`UsuarioController.ChangeEmail`) |
| Aviso de cambio de email | Al confirmar el cambio, a la dirección **antigua** (`UsuarioController.ConfirmarCambioEmail`) |
| Receta publicada | Cuando el administrador acepta una receta (`EditorController.AceptarReceta`) |
| Receta rechazada (con el motivo) | Cuando el administrador rechaza una receta (`EditorController.RechazarReceta`) |
| Código de recuperación | Al pedir restablecer la contraseña |

Si un envío falla, se registra el error en el log y la acción continúa: un problema con el correo no impide registrarse ni publicar una receta.

Para enviar un email nuevo, inyecta `EmailHelper` en el constructor del controlador y llama a `EnviarEmailAsync(destinatario, asunto, cuerpoHtml)` o crea una función específica en `EmailHelper`. Escapa con `WebUtility.HtmlEncode` cualquier dato que venga del usuario.

## Análisis de recetas con IA (Gemini)

En el panel de revisión de una receta pendiente, el administrador ve el botón **"Analizar con IA"** (`EditorController.AnalizarReceta`, código en `Tools/ModeracionIaHelper.cs`). Gemini (API de Google) devuelve una recomendación (`aceptar`, `rechazar` o `revisar`), un motivo redactado para el autor y una lista de problemas detectados. Con **"Usar como motivo de rechazo"** el motivo se copia al formulario de rechazo, donde se puede editar.

- Es solo orientativo: **no cambia nada en la base de datos**. La decisión sigue siendo del administrador.
- El contenido de la receta lo escribe un usuario, así que se envía como JSON y el prompt indica al modelo que lo trate como datos. Aun así, la respuesta se valida y se recorta antes de mostrarla.
- Límite de 20 análisis cada 15 min por IP (`LimitesPeticiones.AnalisisIa`).
- Sin clave configurada la web funciona igual: el botón responde que el análisis no está configurado.

Configuración: crea una clave en <https://aistudio.google.com/apikey> y guárdala con user-secrets. El modelo se cambia en la sección `Gemini` de `appsettings.json` (`Modelo`); usa el nombre exacto que aparezca en Google AI Studio. Por defecto es `gemini-3.5-flash-lite`; Google retira modelos con el tiempo, y si la API responde 404 con "model ... is no longer available", cambia ese valor. Se usa el endpoint de Gemini compatible con el formato de OpenAI (`chat/completions`).

```bash
dotnet user-secrets set "Gemini:ApiKey" "AIza..." --project ClubRecetasCompartidas
```

## Verificación del email

- Al registrarse, el email de bienvenida incluye un código. Mientras no se verifica, el usuario puede usar la web con normalidad, pero ve un aviso con el botón **"Verificar ahora"** (`Usuario/VerificarEmail`), desde donde también puede pedir otro código.
- **Cambio de email:** en Configuración, el email no cambia al momento. Se envía un código a la dirección nueva y el cambio se aplica al introducirlo (`Usuario/ConfirmarCambioEmail`). La dirección nueva queda verificada y se avisa a la antigua.
- Los usuarios que ya existían antes de esta función quedan como verificados (`EmailVerificado = 1`).

## Recuperación de contraseña

1. En el Login, enlace **"¿Has olvidado tu contraseña?"** → `Autentication/OlvidePassword`.
2. El usuario escribe su **NickName** (el email no es único en la base de datos) y recibe un código de 6 dígitos en su email.
3. En `Autentication/ResetPassword` introduce el código y la nueva contraseña.

- **Solo se envía a emails verificados.** Si el email tuviera una errata, el código llegaría a un desconocido que podría quedarse con la cuenta.
- La página muestra el mismo mensaje en todos los casos, para no revelar qué cuentas existen.

## Códigos y límites de peticiones

Todos los códigos (recuperar contraseña, verificar email, cambiar email) los gestiona `Tools/CodigoVerificacionHelper.cs`:

- Son de 6 dígitos, caducan a los **15 minutos**, son de **un solo uso** y se anulan tras **5 intentos fallidos**. Un código de un tipo no sirve para otro.
- Se guardan **en memoria**, no en la base de datos: si la aplicación se reinicia, hay que pedir otro.

Para evitar que alguien llene el buzón de otra persona o gaste el cupo de envíos de Gmail, hay dos niveles de límite:

| Límite | Dónde | Valor |
|---|---|---|
| Por usuario y tipo de código | `CodigoVerificacionHelper` | 1 código por minuto y 5 por hora |
| Por IP, acciones que envían códigos | `[EnableRateLimiting(LimitesPeticiones.EnvioCodigos)]` | 10 peticiones cada 15 min |
| Por IP, acciones donde se escribe un código | `[EnableRateLimiting(LimitesPeticiones.IntentosCodigo)]` | 20 peticiones cada 15 min |
| Por IP, análisis de recetas con IA | `[EnableRateLimiting(LimitesPeticiones.AnalisisIa)]` | 20 peticiones cada 15 min |

Las políticas por IP se definen en `Program.cs`. Al superarlas se responde con un error 429 y un mensaje en texto.

## Estructura

```
ClubRecetasCompartidas/
├── Controllers/   Controladores MVC (Home, Receta, Editor, Usuario, Autentication)
├── Dal/           Contexto y entidades de EF Core (generados con EF Core Power Tools) 
├── Models/        ViewModels
├── Tools/         Utilidades: PasswordHelper, EmailHelper, CodigoVerificacionHelper, LimitesPeticiones,
│                  ModeracionIaHelper y GeminiSettings (IA), RecetaFormulario (formulario de receta)
├── Views/         Vistas Razor (Shared/_FormRecetaPartial y Shared/Modales: formulario de receta)
└── wwwroot/       Archivos estáticos
DAL/               Proyecto de acceso a datos
```

## Problemas conocidos

### "The view 'Index' was not found" en Linux (Fedora Atomic / Silverblue / Bazzite)

En estos sistemas `/home` es un enlace a `/var/home`. Rider puede compilar con las dos rutas mezcladas y MSBuild registraba las vistas solo por su nombre (`/Index.cshtml` en lugar de `/Views/Home/Index.cshtml`). Está resuelto en `ClubRecetasCompartidas.csproj` fijando el `TargetPath` de los `.cshtml`; en Windows o en otros Linux no cambia nada. Si vuelve a aparecer, haz **Build → Rebuild Solution**.

### "libhostpolicy.so ... was not found" al ejecutar

Significa que en `bin/` falta la DLL de la aplicación porque una compilación quedó a medias (por ejemplo, dos compilaciones a la vez desde Rider y la terminal). Vuelve a compilar con **Build → Rebuild Solution** y revisa la ventana **Build** de Rider si da errores.
