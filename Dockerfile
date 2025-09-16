FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app
COPY . .
WORKDIR /app/src/DickBot.Web
RUN dotnet publish -c Release -o /app/publish
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=build /app/src/DickBot.Web/appsettings*.json .
ENTRYPOINT ["dotnet", "DickBot.Web.dll"]