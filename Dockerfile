#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5145

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# Install EF Core tools
RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

WORKDIR /src
COPY ["App/EPAPI.sln", "App/"]
COPY ["App/EPAPI.csproj", "App/"]
COPY ["IntegrationTests/EPAPI.IntegrationTests.csproj", "IntegrationTests/"]
COPY ["UnitTests/EPAPI.Tests.csproj", "UnitTests/"]
RUN dotnet restore "App/EPAPI.sln"
COPY . .
WORKDIR "/src/App"
RUN dotnet build "EPAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EPAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EPAPI.dll"]
