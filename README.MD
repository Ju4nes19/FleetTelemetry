# Fleet Telemetry

## Descripción

Fleet Telemetry es una solución de monitoreo de flotas GPS desarrollada como prueba técnica.

La aplicación permite recibir coordenadas GPS enviadas por vehículos, almacenarlas en una base de datos SQLite y consultar el estado actual de cada vehículo mediante una interfaz web desarrollada en Angular.

---

## Tecnologías utilizadas

### Backend

* ASP.NET Core Web API
* Entity Framework Core
* SQLite
* Swagger / OpenAPI

### Frontend

* Angular
* TypeScript
* HTML
* CSS

---

## Arquitectura

El backend está organizado siguiendo una separación por responsabilidades:

### Controllers

Exponen los endpoints REST y gestionan las solicitudes HTTP.

### Services

Contienen la lógica de negocio, incluyendo el cálculo de estados de los vehículos.

### Models

Representan las entidades persistidas en la base de datos.

### DTOs

Controlan la información enviada y recibida por la API.

### Data

Configura el acceso a datos mediante Entity Framework Core.

---

## Endpoints disponibles

### POST /gps

Recibe una coordenada GPS enviada por un vehículo.

### GET /vehicles

Obtiene todos los vehículos registrados junto con su estado actual.

### GET /vehicles/{vehicleId}

Obtiene la información de un vehículo específico.

### DELETE /vehicles/{vehicleId}

Elimina un vehículo del sistema.

---

## Estados de los vehículos

El sistema calcula automáticamente el estado de cada vehículo:

### En movimiento

Cuando continúa recibiendo coordenadas con cambios de ubicación.

### Detenido

Cuando permanece en la misma ubicación durante más de un minuto.

### Sin señal

Cuando no se reciben coordenadas durante más de dos minutos.

---

## Base de datos

Se utilizó SQLite como motor de base de datos para garantizar persistencia de la información.

La administración del esquema se realizó mediante Entity Framework Core y migraciones.

---

## Ejecución del Backend

```bash
cd FleetTelemetry.Api
dotnet restore
dotnet run
```

La API estará disponible mediante Swagger.

---

## Ejecución del Frontend

```bash
cd fleet-telemetry-ui
npm install
ng serve
```

La aplicación estará disponible en:

```text
http://localhost:4200
```

---

## Uso de Inteligencia Artificial

Durante el desarrollo se utilizaron herramientas de inteligencia artificial como apoyo para resolver dudas técnicas, generar estructuras iniciales y acelerar tareas repetitivas.

Todas las implementaciones fueron revisadas, adaptadas y validadas manualmente antes de incorporarse a la solución final.

---

## Video demostración

Grabación de la solución:
(https://teams.microsoft.com/l/meetingrecap?driveId=b%21CTKe2wmfqkisVRIEy8KAsIoSQyEN75VNpRsCVKBMFJM35q7AIeKYRLGPqwKvkhZh&driveItemId=012C3YKVCMBYKBKJ3CJZBZAD44P2I4E6GN&sitePath=https%3A%2F%2Fpoligran-my.sharepoint.com%2F%3Av%3A%2Fg%2Fpersonal%2Fjesserrano_poligran_edu_co%2FIQBMDhQVJ2JOQ5APnH6RwnjNAfNgiP_i1ZnqXasSp9amQmI&fileUrl=https%3A%2F%2Fpoligran-my.sharepoint.com%2Fpersonal%2Fjesserrano_poligran_edu_co%2FDocuments%2FGrabaciones%2FReuni%C3%B3n+con+JUAN+ESTEBAN+SERRANO+SIERRA-20260621_211007-Grabaci%C3%B3n+de+la+reuni%C3%B3n.mp4%3Fweb%3D1&threadId=19%3Ameeting_NGFkMmQwMTctM2RkNi00M2E3LTliNzMtNGIwYzkwZTRjZGZi%40thread.v2&organizerId=4c086ecc-f14d-43b0-8deb-5c6c065fd1b0&tenantId=dd505be5-ec69-47f5-92df-caa55febf5fa&callId=70ef29f6-7711-47af-bc34-2958fd8195c0&threadType=Meeting&meetingType=MeetNow&subType=RecapSharingLink_RecapCore)

---

## Autor

Juan Esteban Serrano Sierra

Prueba Técnica Full Stack Developer
