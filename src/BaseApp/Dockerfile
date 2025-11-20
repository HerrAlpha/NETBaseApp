# Base Image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Install MySQL Client for migration
RUN apt-get update && apt-get install -y default-mysql-client

# Build Image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["mindra/mindra.csproj", "mindra/"]
RUN dotnet restore "mindra/mindra.csproj"
COPY . .
WORKDIR "/src/mindra"
RUN dotnet build "mindra.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish Image
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "mindra.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final Image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Set Environment Variables for MySQL
ENV DB_HOST=mysql
ENV DB_PORT=3306
ENV DB_NAME=mindra
ENV DB_USER=root
ENV DB_PASSWORD=root

# Apply Migrations Before Starting App
CMD dotnet mindra.dll &
RUN sleep 10 && dotnet ef database update
