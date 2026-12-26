# Build context must be the repository root (the "task" folder), since this
# service references sibling projects (CatalogService.* and MessageBus.*).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CatalogService/CatalogService.Web/CatalogService.Web.csproj", "CatalogService/CatalogService.Web/"]
COPY ["CatalogService/CatalogService.BLL/CatalogService.BLL.csproj", "CatalogService/CatalogService.BLL/"]
COPY ["CatalogService/CatalogService.DAL/CatalogService.DAL.csproj", "CatalogService/CatalogService.DAL/"]
COPY ["CatalogService/CatalogService.Infrastructure/CatalogService.Infrastructure.csproj", "CatalogService/CatalogService.Infrastructure/"]
COPY ["MessageBus/MessageBus.AzureServiceBus/MessageBus.AzureServiceBus.csproj", "MessageBus/MessageBus.AzureServiceBus/"]
COPY ["MessageBus/MessageBus.Core/MessageBus.Core.csproj", "MessageBus/MessageBus.Core/"]
RUN dotnet restore "CatalogService/CatalogService.Web/CatalogService.Web.csproj"

COPY CatalogService/ CatalogService/
COPY MessageBus/ MessageBus/
WORKDIR /src/CatalogService/CatalogService.Web
RUN dotnet publish "CatalogService.Web.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CatalogService.Web.dll"]
