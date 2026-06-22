# Mini Core Logística - .NET + Vue.js

Proyecto académico para calcular el costo total de envíos por repartidor dentro de un rango de fechas.

## Tecnologías

- Backend: ASP.NET Core Web API (.NET 8)
- Frontend: Vue.js 3 + Vite
- Datos: seed data en memoria

## Funcionalidad

La aplicación permite ingresar fecha inicio y fecha fin.  
El backend filtra los envíos en ese rango y calcula el costo por repartidor.

Fórmula:

```text
Costo del envío = peso_kg × tarifa_por_kg
Costo total del repartidor = suma de todos sus envíos en el período
```

## Estructura MVC adaptada

Aunque el proyecto usa Vue como vista separada, se mantiene la separación del patrón:

- Model: clases `Repartidor`, `Envio`, `Zona`
- Controller: `LogisticaController`
- View: frontend Vue `App.vue`
- Service: `LogisticaService`, donde está el Mini Core

## Ejecutar backend

```bash
cd MiniCoreLogistica.Server
dotnet restore
dotnet run
```

Backend:

```text
https://localhost:7007
```

Si abre en otro puerto, copiar esa URL.

## Ejecutar frontend

```bash
cd minicorelogistica.client
npm install
npm run dev
```

Si el backend usa otro puerto, cambiar `.env.local`:

```text
VITE_API_URL=https://localhost:7007
```

## Rango sugerido para grabar

```text
01/05/2025 - 31/05/2025
```

## Deploy

- Backend: Render usando Dockerfile dentro de `MiniCoreLogistica.Server`
- Frontend: Vercel usando root directory `minicorelogistica.client`
- Variable en Vercel:

```text
VITE_API_URL=https://tu-backend-render.onrender.com
```

## Documentación oficial

ASP.NET Core Web API:  
https://learn.microsoft.com/aspnet/core/web-api/

Vue.js:  
https://vuejs.org/guide/introduction.html

Vite:  
https://vite.dev/guide/

## Video

Pendiente agregar link de Loom o YouTube.

## Contacto

Correo institucional UDLA: alumno.apellido@udla.edu.ec  
Correo alternativo: pendiente
