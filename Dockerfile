FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["StudyfiedBackend/StudyfiedBackend.csproj", "StudyfiedBackend/"]
RUN dotnet restore "StudyfiedBackend/StudyfiedBackend.csproj"
COPY . .
RUN dotnet publish "StudyfiedBackend/StudyfiedBackend.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
USER app
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StudyfiedBackend.dll"]
