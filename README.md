# .NET 8 Microservices Demo

Proyecto de ejemplo que demuestra una arquitectura básica de **microservicios** utilizando **ASP.NET Core .NET 8**, contenedores con **Docker**, con **Docker Compose** y **pruebas unitarias con mocking**.

El objetivo del proyecto es mostrar una implementación simple cómo múltiples microservicios pueden comunicarse entre sí dentro de una arquitectura desacoplada.

---

# Arquitectura

El sistema está compuesto por dos microservicios independientes:

- **ProductService**
- **OrderService**

Cada servicio tiene su propio:

- proyecto .NET
- Dockerfile
- lógica de negocio
- endpoints REST

La comunicación entre microservicios se realiza mediante **HttpClient**.
