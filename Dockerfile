FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiar todo el proyecto
COPY . ./

# Restaurar paquetes y publicar
RUN dotnet restore Prueba.csproj
RUN dotnet publish Prueba.csproj -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

EXPOSE 80
ENTRYPOINT ["dotnet", "Prueba.dll"]