# Mini Core Logística - .NET + Vue.js

Proyecto académico desarrollado con **ASP.NET Core Web API (.NET 8)** y **Vue.js 3** para calcular el costo total de envíos por repartidor dentro de un rango de fechas.

## Descripción

La aplicación permite ingresar una fecha de inicio y una fecha fin. Con ese rango, el backend filtra los envíos realizados y calcula el costo total generado por cada repartidor.

El cálculo se realiza usando el peso del envío y la tarifa por kilogramo de la zona de entrega.

## Tecnologías utilizadas

* ASP.NET Core Web API (.NET 8)
* Vue.js 3
* Vite
* Axios
* Render
* Vercel
* GitHub

## Funcionalidad principal

La aplicación permite:

* Filtrar envíos por rango de fechas.
* Calcular el costo total por repartidor.
* Mostrar la cantidad de envíos.
* Mostrar el total de kilogramos enviados.
* Mostrar zona o zonas de entrega.
* Mostrar la tarifa aplicada.
* Mostrar el costo total.

## Fórmula del cálculo

```text
Costo del envío = peso_kg × tarifa_por_kg

Costo total del repartidor = suma de todos sus envíos en el período
```

## Estructura MVC adaptada

Aunque el proyecto utiliza Vue.js como frontend separado, se mantiene una estructura basada en MVC porque la solución separa responsabilidades:

* **Model:** `Repartidor`, `Envio`, `Zona`
* **Controller:** `LogisticaController`
* **View:** `App.vue`
* **Service:** `LogisticaService`

El controlador recibe las fechas, el servicio realiza el cálculo y la vista muestra los resultados.

## Estructura del proyecto

```text
MiniCore_Logistica_DotNet_Vue
│
├── MiniCoreLogistica.Server
│   ├── Controllers
│   ├── Dtos
│   ├── Models
│   ├── Services
│   ├── Program.cs
│   └── Dockerfile
│
└── minicorelogistica.client
    ├── src
    │   ├── App.vue
    │   ├── main.js
    │   └── style.css
    └── package.json
```

## Ejecutar backend localmente

Entrar a la carpeta del backend:

```bash
cd MiniCoreLogistica.Server
```

Restaurar dependencias:

```bash
dotnet restore
```

Ejecutar el proyecto:

```bash
dotnet run
```

Backend local:

```text
http://localhost:5087
```

Swagger local:

```text
http://localhost:5087/swagger
```

## Ejecutar frontend localmente

Entrar a la carpeta del frontend:

```bash
cd minicorelogistica.client
```

Instalar dependencias:

```bash
npm install
```

Ejecutar Vue:

```bash
npm run dev
```

Frontend local:

```text
http://localhost:5173
```

Si Vite abre en otro puerto, se usa el enlace que aparezca en la consola.

## Variable de entorno del frontend

En local, el archivo `.env.local` debe apuntar al backend local:

```text
VITE_API_URL=http://localhost:5087
```

En Vercel, la variable debe apuntar al backend publicado en Render:

```text
VITE_API_URL=https://minicore-logistica-dotnet-vue.onrender.com
```

## Rango sugerido para probar

```text
Fecha Inicio: 01/05/2025
Fecha Fin: 31/05/2025
```

## Repositorio GitHub

```text
https://github.com/DANIEL450223/MiniCore_Logistica_DotNet_Vue_EmilEncalada.git
```

## Proyecto deployado

Frontend Vercel:

```text
https://mini-core-logistica-dot-net-vue-emi.vercel.app/
```

Backend Render:

```text
https://minicore-logistica-dotnet-vue.onrender.com
```

Swagger del backend:

```text
https://minicore-logistica-dotnet-vue.onrender.com/swagger
```

## Documentación oficial

ASP.NET Core Web API:

```text
https://learn.microsoft.com/aspnet/core/web-api/
```

Vue.js:

```text
https://vuejs.org/guide/introduction.html
```

Vite:

```text
https://vite.dev/guide/
```

## Videos o tutoriales de referencia

Tutorial oficial de ASP.NET Core Web API:

```text
https://learn.microsoft.com/aspnet/core/tutorials/first-web-api
```

Guía oficial de Vue.js:

```text
https://vuejs.org/guide/introduction.html
```

Guía oficial de Vite:

```text
https://vite.dev/guide/
```

## Video explicativo

Pendiente agregar link de Loom o YouTube.

```text
https://youtu.be/US027XR4RAE
```

## Contacto

Correo institucional UDLA:

```text
emil.encalada@udla.edu.ec
```

Correo alternativo:

```text
danielencalada9@gmail.com
```

## Autor

Emil Daniel Encalada Carrion
