FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/Bookstore.Domain/Bookstore.Domain.csproj src/Bookstore.Domain/
COPY src/Bookstore.Application/Bookstore.Application.csproj src/Bookstore.Application/
COPY src/Bookstore.Infrastructure/Bookstore.Infrastructure.csproj src/Bookstore.Infrastructure/
COPY src/Bookstore.Api/Bookstore.Api.csproj src/Bookstore.Api/

RUN dotnet restore src/Bookstore.Api/Bookstore.Api.csproj

COPY src/ src/
RUN dotnet publish src/Bookstore.Api/Bookstore.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Bookstore.Api.dll"]
