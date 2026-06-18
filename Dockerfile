# Stage 1: Build Angular
FROM node:22-alpine AS angular
WORKDIR /app
COPY src/DevPulse.Web/package*.json ./
RUN npm ci
COPY src/DevPulse.Web/ ./
RUN npm run build -- --configuration production

# Stage 2: Build .NET
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS dotnet-build
WORKDIR /src
COPY DevPulse.sln ./
COPY src/DevPulse.Core/DevPulse.Core.csproj src/DevPulse.Core/
COPY src/DevPulse.Infrastructure/DevPulse.Infrastructure.csproj src/DevPulse.Infrastructure/
COPY src/DevPulse.API/DevPulse.API.csproj src/DevPulse.API/
RUN dotnet restore src/DevPulse.API/DevPulse.API.csproj
COPY src/ src/
COPY --from=angular /app/dist/dev-pulse.web/browser ./src/DevPulse.API/wwwroot/
RUN dotnet publish src/DevPulse.API/DevPulse.API.csproj -c Release -o /app/publish

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
COPY --from=dotnet-build /app/publish .
ENTRYPOINT ["dotnet", "DevPulse.API.dll"]
