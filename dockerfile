# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# Copy csproj and restore
COPY ["AungTaKhonPOSAPI.csproj", "./"]
RUN dotnet restore "AungTaKhonPOSAPI.csproj"

# Copy everything and build
COPY . .
RUN dotnet build "AungTaKhonPOSAPI.csproj" -c Release -o /app/build

# Publish Stage
FROM build AS publish
RUN dotnet publish "AungTaKhonPOSAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS final
WORKDIR /app
EXPOSE 8080

# PostgreSQL legacy timestamp behavior compatibility
ENV DOTNET_Npgsql_EnableLegacyTimestampBehavior=true

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AungTaKhonPOSAPI.dll"]