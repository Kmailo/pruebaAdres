# pruebaAdres
desarrollo de prueba técnica por Cristian Sosa

# Sistema de Gestión de Adquisiciones - ADRES

Este proyecto es una solución de gestión de adquisiciones compuesta por un backend desarrollado en ASP.NET Core (.NET 8) y un frontend en Html, CSS y javascript. Ambos servicios se despliegan fácilmente usando Docker Compose.
Ambos proyectos cuentan con arquitecturas bien definidas: el backend cuenta con una arquitectura hexagonal basada en Domain Driven Design y el Frontend en Model View Controller. 

## Estructura del Proyecto

- **GestorAdquisicionesBack**: Backend .NET Core (API RESTful): DDD
- **GestorAdquisicionesFront**: Frontend Html, CSS y javascript: MVC

## Requisitos Previos
- Instalar Docker
- [Docker](https://www.docker.com/get-started) (v20+ recomendado)
- [Docker Compose](https://docs.docker.com/compose/) (v1.29+ o integrado en Docker Desktop)

## Despliegue Rápido

1. **Clona el repositorio:**
   ```bash
   git clone <URL_DEL_REPOSITORIO>
   cd <CARPETA_DEL_REPOSITORIO>
   docker compose up --build
2. **Verfica los contendores:**
   ```bash
    docker compose ps
3. **Detener el servicio:**
   ```bash
   docker compose down

