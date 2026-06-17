FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY GLMS.Api/GLMS.Api.csproj GLMS.Api/
RUN dotnet restore GLMS.Api/GLMS.Api.csproj

COPY GLMS.Api/ GLMS.Api/
RUN dotnet publish GLMS.Api/GLMS.Api.csproj \
    -c Release \
    -o /app \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

COPY --from=build /app ./

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "GLMS.Api.dll"]
