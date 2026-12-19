FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Build from the repository root so project references resolve consistently.
COPY . .
RUN dotnet restore src/SCG.UI.Web/SCG.UI.Web.csproj
RUN dotnet publish src/SCG.UI.Web/SCG.UI.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Railway must set ASPNETCORE_URLS to bind to its injected PORT.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "SCG.UI.Web.dll"]