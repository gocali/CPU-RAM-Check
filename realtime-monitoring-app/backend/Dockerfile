FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/Program.cs", "src/"]
COPY ["src/Controllers/MetricsController.cs", "src/Controllers/"]
COPY ["src/Services/MqttService.cs", "src/Services/"]
COPY ["src/WebSocket/MetricsWebSocketHandler.cs", "src/WebSocket/"]
RUN dotnet restore "src/Program.cs"

COPY . .
WORKDIR "/src/."
RUN dotnet build "Program.cs" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Program.cs" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Program.dll"]