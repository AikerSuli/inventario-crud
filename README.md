# Inventario CRUD

CRUD de productos con inicio de sesión, hecho con Node.js y Express. El proyecto se
trabajó con Git Flow e incluye pruebas automatizadas con Selenium y C#.

## Cómo ejecutar la aplicación

```
npm install
npm start
```

Luego abrir http://localhost:3000

Usuario de prueba: `admin` · Contraseña: `Admin123`

## Pruebas automatizadas (Selenium + C#)

Las pruebas están en la carpeta `pruebas/` (C#, NUnit y Selenium WebDriver) y usan el
patrón Page Object:

```
pruebas/
  Paginas/    Page Objects (LoginPagina, InventarioPagina)
  Pruebas/    Una clase de pruebas por historia de usuario (HU01 a HU05)
  Soporte/    Navegador, servidor, reporte HTML y clase base
reportes/     Reporte HTML de la última ejecución y capturas de pantalla
```

### Historias de usuario y casos de prueba

| Historia | Camino feliz | Prueba negativa | Prueba de límites |
|---|---|---|---|
| HU-01 Inicio de sesión | CP01 Login correcto | CP02 Contraseña incorrecta | CP03 Largo de usuario (3–20) y contraseña (6–20) |
| HU-02 Crear producto | CP04 Producto válido | CP05 Campos vacíos | CP06 Nombre (2–50) y precio (0.01–100000) |
| HU-03 Consultar productos | CP07 Ver lista | CP08 Entrar sin iniciar sesión | CP09 Lista vacía (0 productos) |
| HU-04 Editar producto | CP10 Editar stock | CP11 Nombre vacío | CP12 Stock (0–10000) |
| HU-05 Eliminar producto | CP13 Eliminar con confirmación | CP14 Cancelar eliminación | CP15 Eliminar el primero y el último |

Las historias de usuario, con sus criterios de aceptación y rechazo, están en el tablero de Jira.

### Requisitos

- [.NET SDK 8](https://dotnet.microsoft.com/download) o superior
- [Node.js](https://nodejs.org/) 18 o superior
- Google Chrome

### Cómo ejecutar las pruebas

```
npm install
cd pruebas
dotnet test
```

Las pruebas inician la aplicación automáticamente (puerto 3100) y abren Chrome sin
ventana. Para ver el navegador mientras se ejecutan: `HEADLESS=false dotnet test`.

### Reporte

Al terminar se genera `reportes/reporte.html` con el resultado de cada prueba, agrupado
por historia de usuario, y una captura de pantalla automática de cada escenario en
`reportes/capturas/`.

## Ramas (Git Flow)

- `main`: versión final
- `qa`: pruebas
- `developer`: desarrollo
- `feature/...`: una rama por cada funcionalidad
- `hotfix/...`: correcciones
