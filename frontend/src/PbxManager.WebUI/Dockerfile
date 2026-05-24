FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["FreeSwitchPbxManager.sln", "./"]
COPY ["backend/src/PbxManager.Domain/PbxManager.Domain.csproj", "backend/src/PbxManager.Domain/"]
COPY ["backend/src/PbxManager.Application/PbxManager.Application.csproj", "backend/src/PbxManager.Application/"]
COPY ["frontend/src/PbxManager.WebUI/PbxManager.WebUI.csproj", "frontend/src/PbxManager.WebUI/"]
RUN dotnet restore "frontend/src/PbxManager.WebUI/PbxManager.WebUI.csproj"
COPY . .
RUN dotnet publish "frontend/src/PbxManager.WebUI/PbxManager.WebUI.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PbxManager.WebUI.dll"]
