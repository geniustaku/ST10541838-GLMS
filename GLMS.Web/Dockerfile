FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY GLMS.Web/GLMS.Web.csproj GLMS.Web/
RUN dotnet restore GLMS.Web/GLMS.Web.csproj

COPY GLMS.Web/ GLMS.Web/
RUN dotnet publish GLMS.Web/GLMS.Web.csproj \
    -c Release \
    -o /app \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

COPY --from=build /app ./

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "GLMS.Web.dll"]
