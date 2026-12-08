# Stage 1: build the React SPA
FROM node:20-alpine AS web
WORKDIR /web
COPY frontend/package.json frontend/package-lock.json* ./
RUN npm install
COPY frontend/ ./
RUN npm run build

# Stage 2: publish the API
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS api
WORKDIR /src
COPY backend/ExpenseTracker.Api/ExpenseTracker.Api.csproj backend/ExpenseTracker.Api/
RUN dotnet restore backend/ExpenseTracker.Api/ExpenseTracker.Api.csproj
COPY backend/ExpenseTracker.Api/ backend/ExpenseTracker.Api/
RUN dotnet publish backend/ExpenseTracker.Api/ExpenseTracker.Api.csproj -c Release -o /out --no-restore

# Stage 3: runtime (SPA served from wwwroot, same origin as the API)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=api /out ./
COPY --from=web /web/dist ./wwwroot
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ExpenseTracker.Api.dll"]
