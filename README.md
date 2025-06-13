# Webcast Feature Toggle Demo

Esta es una aplicación ASP.NET Core MVC sencilla para demostrar el uso de Feature Toggles con Azure App Configuration.

## Características
- **WelcomeMessage**: Muestra un mensaje de bienvenida especial si el toggle está activado.
- **ExtraButton**: Muestra un botón o sección adicional si el toggle está activado.

## Cómo usar
1. Configura Azure App Configuration y define los toggles `WelcomeMessage` y `ExtraButton`.
2. Conecta la aplicación a tu instancia de Azure App Configuration.
3. Ejecuta la aplicación y prueba los toggles desde Azure.

## Ejecución

```powershell
dotnet run
```

Luego abre el navegador en https://localhost:5001 o http://localhost:5000

---

Demo para webcast Avanade.
