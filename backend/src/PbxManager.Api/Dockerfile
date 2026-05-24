FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["FreeSwitchPbxManager.sln", "./"]
COPY ["backend/src/PbxManager.Domain/PbxManager.Domain.csproj", "backend/src/PbxManager.Domain/"]
COPY ["backend/src/PbxManager.Application/PbxManager.Application.csproj", "backend/src/PbxManager.Application/"]
COPY ["backend/src/PbxManager.Persistence/PbxManager.Persistence.csproj", "backend/src/PbxManager.Persistence/"]
COPY ["backend/src/PbxManager.Infrastructure/PbxManager.Infrastructure.csproj", "backend/src/PbxManager.Infrastructure/"]
COPY ["backend/src/PbxManager.Api/PbxManager.Api.csproj", "backend/src/PbxManager.Api/"]
RUN dotnet restore "backend/src/PbxManager.Api/PbxManager.Api.csproj"
COPY . .
RUN dotnet publish "backend/src/PbxManager.Api/PbxManager.Api.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PbxManager.Api.dll"]
