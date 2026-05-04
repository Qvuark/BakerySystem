FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY src/ ./
RUN dotnet publish Bakery.Api/Bakery.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p wwwroot/images/products
ENTRYPOINT ["dotnet", "Bakery.Api.dll"]
