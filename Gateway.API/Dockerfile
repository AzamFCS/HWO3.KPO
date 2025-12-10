FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.sln ./
COPY Gateway.API/Gateway.API.csproj Gateway.API/
COPY Storage.Service/Storage.Service.csproj Storage.Service/
COPY Analysis.Service/Analysis.Service.csproj Analysis.Service/

RUN dotnet restore

COPY . .
RUN dotnet publish Gateway.API/Gateway.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5001
EXPOSE 5001

ENTRYPOINT ["dotnet", "Gateway.API.dll"]
