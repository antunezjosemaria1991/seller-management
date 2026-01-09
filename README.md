<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/c8103ca5-57ff-407b-ab46-04bd38d6383b" />


# Seller Management – Technical Challenge

Proyecto desarrollado como parte del **desafío técnico .NET + Blazor**.  
La aplicación permite la gestión de Sellers con operaciones CRUD y carga masiva mediante Excel, utilizando procesamiento asincrónico con un Worker y RabbitMQ.

---

## 🧩 Arquitectura General

La solución está organizada en múltiples proyectos con responsabilidades bien definidas:

- **Sellers.Blazor**
  - Aplicación Blazor Server
  - Interfaz de usuario
  - Consumo de la API REST

- **Sellers.Api**
  - API REST
  - CRUD de Sellers
  - Endpoint para carga masiva de Excel
  - Publicación de mensajes en RabbitMQ

- **Sellers.Worker**
  - Worker Service
  - Consumo de mensajes desde RabbitMQ
  - Persistencia asincrónica en SQL Server

- **Sellers.Domain**
  - Entidades de dominio
  - Reglas de negocio

- **Sellers.Infrastructure**
  - Entity Framework Core
  - SQL Server
  - Migraciones

---

## ⚙️ Tecnologías Utilizadas

- .NET 8
- Blazor Server
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- RabbitMQ
- Docker & Docker Compose

---

## 📌 Funcionalidades Implementadas

### Gestión de Sellers
- Crear Seller
- Editar Seller
- Eliminar Seller (Soft Delete)
- Listado paginado

### Carga Masiva
- Subida de archivo Excel (.xlsx)
- La API publica los registros en RabbitMQ
- El Worker procesa los mensajes de forma asincrónica
- Persistencia idempotente (no duplica sellers por email)

---

## 🖥️ Interfaz de Usuario

Desde la aplicación Blazor se puede:

- Visualizar Sellers
- Crear / editar / eliminar
- Realizar carga masiva vía Excel

---

## 🐳 Ejecución con Docker

El proyecto incluye un archivo `docker-compose.yml` que levanta la infraestructura necesaria:

### Servicios incluidos
- **SQL Server**
- **RabbitMQ (con Management UI)**

---

## ▶️ Requisitos Previos

- Docker Desktop
- .NET 8 SDK

---

## 🚀 Cómo levantar el proyecto con Docker

### 1️⃣ Clonar el repositorio

```bash
git clone https://github.com/antunezjosemaria1991/seller-management.git
cd seller-management
