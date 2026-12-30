# Build context must be the repository root (the "task" folder).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["IdentityServer/IdentityServer.Web/IdentityServer.Web.csproj", "IdentityServer/IdentityServer.Web/"]
RUN dotnet restore "IdentityServer/IdentityServer.Web/IdentityServer.Web.csproj"

COPY IdentityServer/ IdentityServer/
WORKDIR /src/IdentityServer/IdentityServer.Web
RUN dotnet publish "IdentityServer.Web.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "IdentityServer.Web.dll"]
