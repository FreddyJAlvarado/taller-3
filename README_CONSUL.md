# Microservicios con Consul Service Discovery

Proyecto de microservicios con API Gateway (Ocelot) y Service Discovery (Consul).

## 🏗️ Arquitectura

- **Consul**: Service Discovery y registro de servicios
- **API Gateway**: Gateway con Ocelot que descubre servicios vía Consul
- **API Empleado**: Microservicio que se auto-registra en Consul

## 📋 Requisitos

- .NET 10.0 SDK
- Docker Desktop
- PostgreSQL (opcional, para desarrollo local)

## 🚀 Ejecución con Docker (Recomendado)

### 1. Levantar todos los servicios

```powershell
cd "c:\Users\Det-Pc\Desktop\Trabajo\taller 3"
docker-compose up -d --build
```

### 2. Verificar que los servicios están corriendo

```powershell
docker ps
```

Deberías ver 3 contenedores:
- `consul` en puerto 8500
- `ApiEmpleado` en puerto 5002
- `ApiGateway` en puerto 5003

### 3. Acceder a las interfaces

- **Consul UI**: http://localhost:8500
- **API Gateway**: http://localhost:5003
- **API Empleado** (directo): http://localhost:5002

### 4. Ver logs

```powershell
# Logs de todos los servicios
docker-compose logs -f

# Logs de un servicio específico
docker-compose logs -f api-empleado
docker-compose logs -f api-gateway
docker-compose logs -f consul
```

### 5. Detener los servicios

```powershell
docker-compose down
```

## 🔧 Ejecución en Local (Sin Docker)

### 1. Levantar Consul

```powershell
docker run -d -p 8500:8500 --name consul consul
```

### 2. Restaurar dependencias

```powershell
cd ApiEmpleado
dotnet restore

cd ../ApiGateway
dotnet restore
```

### 3. Ejecutar ApiEmpleado (Terminal 1)

```powershell
cd ApiEmpleado
dotnet run
```

### 4. Ejecutar ApiGateway (Terminal 2)

```powershell
cd ApiGateway
dotnet run
```

## 🔍 Verificar Service Discovery

1. Abre la UI de Consul: http://localhost:8500
2. Ve a "Services"
3. Deberías ver `empleado-service` registrado con su health check

## 📡 Endpoints

### Autenticación (API Gateway)

```http
POST http://localhost:5003/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}
```

### Empleados (a través del Gateway)

**Obtener todos los empleados:**
```http
GET http://localhost:5003/api/empleados
Authorization: Bearer {token}
```

**Crear empleado:**
```http
POST http://localhost:5003/api/empleados
Authorization: Bearer {token}
Content-Type: application/json

{
  "nombre": "Juan Pérez",
  "email": "juan@example.com",
  "puesto": "Desarrollador"
}
```

## 🎯 Ventajas de Service Discovery

✅ **No más rutas quemadas**: El Gateway descubre dinámicamente dónde están los servicios  
✅ **Escalabilidad**: Puedes levantar múltiples instancias del mismo servicio  
✅**Load Balancing**: Consul distribuye las peticiones entre instancias  
✅ **Health Checks**: Consul monitorea la salud de los servicios  
✅ **Resiliencia**: Si un servicio cae, Consul lo marca como unhealthy

## 🐛 Troubleshooting

**Problema**: Los servicios no se registran en Consul

```powershell
# Verificar logs
docker-compose logs consul
docker-compose logs api-empleado
```

**Problema**: Gateway no puede conectar con Consul

```powershell
# Verificar la red de Docker
docker network inspect taller3_microservices-network
```

**Problema**: Health check falla

- Verifica que el endpoint `/api/gateway/status` esté disponible
- Revisa los logs del servicio

## 📝 Notas

- En Docker, los servicios usan nombres de contenedor como hostnames
- En local, usan `localhost`
- Las configuraciones se ajustan automáticamente vía variables de entorno
