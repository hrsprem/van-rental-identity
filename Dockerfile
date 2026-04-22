# Stage 1: Build and Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy all project files to restore dependencies and leverage Docker layer caching
COPY ["IdentityService.API/IdentityService.API.csproj", "IdentityService.API/"]
COPY ["IdentityService.Application/IdentityService.Application.csproj", "IdentityService.Application/"]
COPY ["IdentityService.Domain/IdentityService.Domain.csproj", "IdentityService.Domain/"]
COPY ["IdentityService.Infrastructure/IdentityService.Infrastructure.csproj", "IdentityService.Infrastructure/"]

# Restore dependencies for the API
RUN dotnet restore "IdentityService.API/IdentityService.API.csproj"

# Copy the remaining source code for the entire solution
COPY . .

# Build the main API project
WORKDIR "/src/IdentityService.API"
RUN dotnet build "IdentityService.API.csproj" -c Release -o /app/build

# Publish the application
RUN dotnet publish "IdentityService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Final Production Image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app

EXPOSE 8080

# Enterprise security: Create a non-root user
RUN addgroup -S appgroup && adduser -S appuser -G appgroup
USER appuser

# Copy the published output from the build stage
COPY --from=build /app/publish .

# Define the entry point targeting your API's DLL
ENTRYPOINT ["dotnet", "IdentityService.API.dll"]