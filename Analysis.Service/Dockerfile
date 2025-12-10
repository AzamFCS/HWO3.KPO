FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.sln ./
COPY Analysis.Service/Analysis.Service.csproj Analysis.Service/
COPY Storage.Service/Storage.Service.csproj Storage.Service/
COPY Gateway.API/Gateway.API.csproj Gateway.API/

RUN dotnet restore

COPY . .
RUN dotnet publish Analysis.Service/Analysis.Service.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5003
ENTRYPOINT ["dotnet", "Analysis.Service.dll"]
