# Build context must be the repository root (the "task" folder).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ApiGateway/ApiGateway.Web/ApiGateway.Web.csproj", "ApiGateway/ApiGateway.Web/"]
RUN dotnet restore "ApiGateway/ApiGateway.Web/ApiGateway.Web.csproj"

COPY ApiGateway/ ApiGateway/
WORKDIR /src/ApiGateway/ApiGateway.Web
RUN dotnet publish "ApiGateway.Web.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiGateway.Web.dll"]
