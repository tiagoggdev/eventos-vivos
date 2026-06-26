FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["EventosVivos.API/EventosVivos.API.csproj", "EventosVivos.API/"]
COPY ["EventosVivos.Application/EventosVivos.Application.csproj", "EventosVivos.Application/"]
COPY ["EventosVivos.Domain/EventosVivos.Domain.csproj", "EventosVivos.Domain/"]
COPY ["EventosVivos.Infrastructure/EventosVivos.Infrastructure.csproj", "EventosVivos.Infrastructure/"]
RUN dotnet restore "EventosVivos.API/EventosVivos.API.csproj"

COPY . .
WORKDIR "/src/EventosVivos.API"
RUN dotnet build "EventosVivos.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EventosVivos.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EventosVivos.API.dll"]
