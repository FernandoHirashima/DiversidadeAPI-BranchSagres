# Estágio 1: Build da Aplicação
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia todo o código-fonte
COPY src/. .
COPY NuGet.config .

# Executa o publish. Este comando vai restaurar, construir e publicar o projeto.
WORKDIR /src/DiversidadeAPI
RUN dotnet publish "DiversidadeAPI.csproj" -c Release -o /app

# Estágio 2: Imagem Final de Execução
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "DiversidadeAPI.dll"]