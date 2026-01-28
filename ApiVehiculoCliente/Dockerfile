# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar el archivo de proyecto primero
COPY ApiVehiculoCliente.csproj ./

# Restaurar dependencias
RUN dotnet restore ApiVehiculoCliente.csproj

# Copiar el resto de los archivos
COPY . ./

# Publicar la aplicación
RUN dotnet publish ApiVehiculoCliente.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# Exponer el puerto 8080 (puerto estándar para contenedores)
EXPOSE 8080

# Variables de entorno
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "ApiVehiculoCliente.dll"]
