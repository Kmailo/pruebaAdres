FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["GestorAdquisiciones.Api/GestorAdquisiciones.Api.csproj", "GestorAdquisiciones.Api/"]
COPY ["GestorAdquisiciones.Infrastructure/GestorAdquisiciones.Infrastructure.csproj", "GestorAdquisiciones.Infrastructure/"]
COPY ["GestorAdquisiciones.Domain/GestorAdquisiciones.Domain.csproj", "GestorAdquisiciones.Domain/"]
COPY ["GestorAdquisiciones.Application/GestorAdquisiciones.Application.csproj", "GestorAdquisiciones.Application/"]
RUN dotnet restore --force "GestorAdquisiciones.Api/GestorAdquisiciones.Api.csproj"
COPY . .
WORKDIR "/src/GestorAdquisiciones.Api"
RUN dotnet build "GestorAdquisiciones.Api.csproj" -c Release -o /app/build
FROM build AS publish
RUN dotnet publish "GestorAdquisiciones.Api.csproj" -c Release -o /app/publish
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GestorAdquisiciones.Api.dll"]