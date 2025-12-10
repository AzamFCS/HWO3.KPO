FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.sln ./
COPY Storage.Service/Storage.Service.csproj Storage.Service/
COPY Analysis.Service/Analysis.Service.csproj Analysis.Service/
COPY Gateway.API/Gateway.API.csproj Gateway.API/

RUN dotnet restore

COPY . .
RUN dotnet publish Storage.Service/Storage.Service.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5002
ENTRYPOINT ["dotnet", "Storage.Service.dll"]
