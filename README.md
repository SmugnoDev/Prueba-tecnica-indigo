# 📚 Prueba Técnica – Backend Biblioteca (.NET 8)

## 🧩 Descripción General

Este proyecto corresponde al desarrollo de una **API REST en .NET 8 con C#** cuyo objetivo es automatizar el proceso de **préstamo de libros** en una biblioteca, considerando distintos tipos de usuarios y reglas de negocio específicas.

La solución fue diseñada siguiendo **principios de Clean Architecture**, **SOLID** y buenas prácticas de desarrollo backend, priorizando la claridad, mantenibilidad y testabilidad del código.

---

## 🎯 Objetivos del Proyecto

* Desarrollar una API REST para la gestión de préstamos de libros.
* Aplicar reglas de negocio según el tipo de usuario.
* Implementar persistencia usando **base de datos en memoria**.
* Separar correctamente responsabilidades entre capas.
* Incluir **pruebas unitarias** para los escenarios clave.
* Documentar la solución y el modelo de datos.

---

## 🏗️ Arquitectura de la Solución

La solución sigue una arquitectura en capas:

```
Biblioteca
 ┣ 📂 Biblioteca.API            → Exposición de endpoints REST
 ┣ 📂 Biblioteca.Application    → Lógica de negocio
 ┣ 📂 Biblioteca.Domain         → Entidades y dominio
 ┣ 📂 Biblioteca.Infrastructure → Persistencia y repositorios
 ┗ 📂 Biblioteca.Tests          → Pruebas unitarias
```

### 📌 Responsabilidades por Capa

| Capa           | Responsabilidad                  |
| -------------- | -------------------------------- |
| API            | Controladores, DTOs, Swagger     |
| Application    | Casos de uso y reglas de negocio |
| Domain         | Entidades y enums                |
| Infrastructure | EF Core InMemory, repositorios   |
| Tests          | Validación de reglas de negocio  |

---

## ⚙️ Tecnologías Utilizadas

* .NET 8
* ASP.NET Core Web API
* Entity Framework Core 8 (InMemory)
* xUnit
* Moq
* Swagger / OpenAPI

---

## 📌 Funcionalidades Implementadas

### ➕ Crear Préstamo

* **Endpoint:** `POST /api/prestamo`
* **Reglas:**

  * Usuario invitado solo puede tener **un préstamo activo**.
  * Validación de datos de entrada.
* **Respuesta exitosa:**

  ```json
  {
    "id": "GUID",
    "fechaMaximaDevolucion": "YYYY-MM-DD"
  }
  ```

---

### 🔍 Consultar Préstamo

* **Endpoint:** `GET /api/prestamo/{id}`
* **Comportamiento:**

  * Retorna el préstamo si existe.
  * Retorna **404** si no existe.

---

## 📅 Cálculo de Fecha Máxima de Devolución

La fecha de devolución se calcula en **días hábiles (lunes a viernes)**:

| Tipo Usuario | Días |
| ------------ | ---- |
| Afiliado     | 10   |
| Empleado     | 8    |
| Invitado     | 7    |

Los sábados y domingos son excluidos del cálculo.

---

## 🗄️ Persistencia

* Se utiliza **Entity Framework Core InMemory**.
* No se requieren migraciones.
* La información se mantiene durante la ejecución de la aplicación.

---

## 🧪 Pruebas Unitarias

Se implementaron pruebas unitarias para:

* Creación de préstamos por tipo de usuario.
* Validación de usuario invitado con préstamo previo.
* Validaciones de datos de entrada.
* Consulta de préstamos inexistentes.
* Cálculo correcto de fechas.

Frameworks utilizados:

* xUnit
* Moq

---

## 🧩 Modelo Entidad–Relación

El modelo de datos utiliza una única entidad `Prestamo`, acorde al alcance del problema.

![Modelo ER](docs/modelo-er.png)

---

## Diagrama de Base de Datos

Dado que el sistema utiliza una base de datos en memoria y cuenta con una única entidad persistente (`Prestamo`), el diagrama de base de datos coincide con el modelo entidad–relación presentado, no existiendo relaciones adicionales ni estructuras complejas.

---

## ▶️ Ejecución del Proyecto

1. Restaurar dependencias:

   ```bash
   dotnet restore
   ```

2. Ejecutar la API:

   ```bash
   dotnet run --project Biblioteca.API
   ```

3. Acceder a Swagger:

   ```
   http://localhost:{puerto}/swagger
   ```

---

## 🌐 Frontend (Opcional)

El desarrollo de un frontend no fue incluido en esta entrega, dado que el enfoque principal de la prueba técnica es el **backend**, la **arquitectura** y la **lógica de negocio**.

La API puede ser probada y consumida fácilmente a través de **Swagger**, incluido en el proyecto.

---

## 🧠 Decisiones Técnicas Relevantes

* Uso de **Clean Architecture** para desacoplar responsabilidades.
* Implementación de **interfaces** para mejorar testabilidad.
* Separación estricta de la lógica de negocio.
* Uso de enums para evitar valores mágicos.
* Enfoque en claridad y mantenibilidad del código.

---

## 📌 Autor

Prueba técnica desarrollada con fines evaluativos para Indigo Technologies S.A.S.
