# === Build ===
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY FrutasApi.csproj .
RUN dotnet restore FrutasApi.csproj
COPY . .
RUN dotnet publish FrutasApi.csproj -c Release -o /out

# === Runtime ===
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "FrutasApi.dll"]
