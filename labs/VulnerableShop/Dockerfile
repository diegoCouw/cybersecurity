# Bouwcontext is de root van de repo (zie docker-compose.yml), zodat Directory.Packages.props en global.json meekomen.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY labs/VulnerableShop/ labs/VulnerableShop/
RUN dotnet publish labs/VulnerableShop/VulnerableShop.csproj -c Release -o /app --nologo

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_gcServer=0
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "VulnerableShop.dll"]
