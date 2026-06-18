# ── Build ──
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ItemsApi.csproj", "./"]
RUN dotnet restore "ItemsApi.csproj"

COPY . .
RUN dotnet publish "ItemsApi.csproj" -c Release -o /app/publish --no-restore

# ── Runtime ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Run as non-root user
RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser
USER appuser

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "ItemsApi.dll"]
