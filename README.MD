# Hilvana API

Backend de **Hilvana**, una tienda en línea de ropa para mujer. La API REST conecta el frontend en React con PostgreSQL y gestiona cuentas, catálogo, direcciones, carrito y pedidos.

- [Tienda publicada en Vercel](https://online-store-mu-hazel.vercel.app/)
- [Repositorio del frontend](https://github.com/Elizabeth-2213/online-store)
- [Consultar el catálogo de la API en Render](https://online-store-backend-d88r.onrender.com/api/productos)

## Tecnologías

- ASP.NET Core Web API con .NET 10 y C#
- Entity Framework Core, Npgsql y PostgreSQL
- JWT Bearer con roles `Cliente` y `Administrador`
- Swagger UI y Postman para documentar y probar la API

## Organización del código

| Carpeta | Responsabilidad |
| --- | --- |
| `Controllers` | Reciben las solicitudes HTTP y devuelven las respuestas. |
| `Services` | Aplican validaciones y reglas de negocio. |
| `Repositories` | Consultan y guardan datos en PostgreSQL mediante EF Core. |
| `Models` y `DTOs` | Definen las entidades y los datos que recibe o devuelve la API. |
| `Data` y `Migrations` | Configuran las relaciones y registran los cambios de la base de datos. |

## Ejecutar en local

**Requisitos** · Git, SDK de .NET 10, PostgreSQL y la herramienta `dotnet-ef` de la serie 10.

Clona el repositorio y abre su carpeta en PowerShell.

```powershell
git clone https://github.com/Elizabeth-2213/online-store-backend.git
cd online-store-backend
dotnet restore
```

En pgAdmin o `psql`, crea una base de datos en tu servidor PostgreSQL local.

```sql
CREATE DATABASE hilvana_local;
```

En la terminal del backend, pega este bloque. Ajusta el puerto o el usuario si tu instalación usa valores distintos. La contraseña se solicita con entrada oculta.

```powershell
$clavePg = Read-Host 'Contraseña de PostgreSQL local' -AsSecureString
$conexionPg = [System.Data.Common.DbConnectionStringBuilder]::new()
$conexionPg['Host'] = 'localhost'
$conexionPg['Port'] = 5432
$conexionPg['Database'] = 'hilvana_local'
$conexionPg['Username'] = 'postgres'
$conexionPg['Password'] = [pscredential]::new('postgres', $clavePg).GetNetworkCredential().Password
$env:ConnectionStrings__PostgreSqlConnection = $conexionPg.ConnectionString

$bytesJwt = New-Object byte[] 32
$generador = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$generador.GetBytes($bytesJwt)
$generador.Dispose()
$env:Jwt__Key = [Convert]::ToBase64String($bytesJwt)

$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Cors__Origins__0 = 'http://localhost:5173'

dotnet ef database update --context PostgreSqlDbContext
dotnet run --no-launch-profile --urls http://localhost:5097
```

Abre [Swagger UI](http://localhost:5097/swagger/index.html). Para probar rutas protegidas, inicia sesión en `/api/auth/login`, copia el token y pégalo en **Authorize**.

## Rutas principales

- **Cuenta** · Registro e inicio de sesión en `/api/auth`. Consulta y edición del perfil en `GET` y `PUT /api/auth/perfil`.
- **Catálogo** · Consulta pública en `/api/categorias` y `/api/productos`. Los productos se pueden filtrar con `categoriaId` y `buscar`. Solo el administrador puede crear, editar o desactivar productos y categorías.
- **Direcciones y carrito** · Los clientes gestionan sus propias direcciones en `/api/direcciones` y su carrito persistente en `/api/carrito`.
- **Pedidos** · `POST /api/pedidos` confirma la compra. `GET /api/pedidos` consulta el historial propio y `PUT /api/pedidos/{id}/cancelar` cancela un pedido pendiente.
- **Administración** · `/api/admin/pedidos` permite consultar pedidos y cambiar su estado. `/api/admin/resumen` muestra pedidos, ventas y productos con stock bajo.

El checkout calcula el subtotal, el envío y el total en el servidor. Cobra **$99 MXN** de envío cuando el subtotal es menor a **$999 MXN**. Al confirmar la compra, el backend valida el stock, guarda el pedido, descuenta las existencias y vacía el carrito en una sola transacción.

## Pruebas con Postman

Importa [`Hilvana.postman_collection.json`](./Hilvana.postman_collection.json) y configura un entorno con `base_url`, `correo_cliente`, `clave_cliente`, `correo_admin` y `clave_admin`. Para trabajar en local, usa `http://localhost:5097` como URL base.

La colección incluye casos de correo duplicado, solicitudes sin token, acceso a un pedido ajeno y checkout con stock insuficiente. La prueba de stock compara los productos, el carrito y los pedidos antes y después del rechazo.

Las contraseñas, los tokens y la cadena de conexión se configuran fuera del repositorio. En Render, el backend lee sus credenciales desde las variables de entorno del servicio.