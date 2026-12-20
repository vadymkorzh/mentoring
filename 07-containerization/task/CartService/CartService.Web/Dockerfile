# Build context must be the repository root (the "task" folder), since this
# service references sibling projects (CartService.* and MessageBus.*).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CartService/CartService.Web/CartService.Web.csproj", "CartService/CartService.Web/"]
COPY ["CartService/CartService.BLL/CartService.BLL.csproj", "CartService/CartService.BLL/"]
COPY ["CartService/CartService.DAL/CartService.DAL.csproj", "CartService/CartService.DAL/"]
COPY ["CartService/CartService.Infrastructure/CartService.Infrastructure.csproj", "CartService/CartService.Infrastructure/"]
COPY ["MessageBus/MessageBus.AzureServiceBus/MessageBus.AzureServiceBus.csproj", "MessageBus/MessageBus.AzureServiceBus/"]
COPY ["MessageBus/MessageBus.Core/MessageBus.Core.csproj", "MessageBus/MessageBus.Core/"]
RUN dotnet restore "CartService/CartService.Web/CartService.Web.csproj"

COPY CartService/ CartService/
COPY MessageBus/ MessageBus/
WORKDIR /src/CartService/CartService.Web
RUN dotnet publish "CartService.Web.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CartService.Web.dll"]
