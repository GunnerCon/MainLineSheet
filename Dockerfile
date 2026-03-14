# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime

# Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY MainLineSheet.csproj .
RUN dotnet restore MainLineSheet.csproj
COPY . .
RUN dotnet publish MainLineSheet.csproj -c Release -o /app

FROM runtime AS final
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MainLineSheet.dll"]
