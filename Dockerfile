# ЭТАП 1: Сборка (SDK)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем только файл проекта для кэширования слоев
COPY ["StockSentinel.Api/StockSentinel.Api.csproj", "StockSentinel.Api/"]
RUN dotnet restore "StockSentinel.Api/StockSentinel.Api.csproj"

# Копируем всё остальное и собираем
COPY . .
WORKDIR "/src/StockSentinel.Api"
RUN dotnet build "StockSentinel.Api.csproj" -c Release -o /app/build

# ЭТАП 2: Публикация
FROM build AS publish
RUN dotnet publish "StockSentinel.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ЭТАП 3: Финальный образ (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StockSentinel.Api.dll"]