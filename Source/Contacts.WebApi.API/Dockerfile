#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["contacts-backend.sln", "./"]
COPY ["Source/Contacts.Auth.Application/Contacts.Auth.Application.csproj", "Source/Contacts.Auth.Application/"]
COPY ["Source/Contacts.Auth.Data/Contacts.Auth.Data.csproj", "Source/Contacts.Auth.Data/"]
COPY ["Source/Contacts.Auth.Domain/Contacts.Auth.Domain.csproj", "Source/Contacts.Auth.Domain/"]
COPY ["Source/Contacts.Contact.Application/Contacts.Contact.Application.csproj", "Source/Contacts.Contact.Application/"]
COPY ["Source/Contacts.Contact.Data/Contacts.Contact.Data.csproj", "Source/Contacts.Contact.Data/"]
COPY ["Source/Contacts.Contact.Domain/Contacts.Contact.Domain.csproj", "Source/Contacts.Contact.Domain/"]
COPY ["Source/Contacts.Core/Contacts.Core.csproj", "Source/Contacts.Core/"]
COPY ["Source/Contacts.DependencyInjection/Contacts.DependencyInjection.csproj", "Source/Contacts.DependencyInjection/"]
COPY ["Source/Contacts.WebApi.API/Contacts.WebApi.API.csproj", "Source/Contacts.WebApi.API/"]
COPY ["Tests/Contacts.Auth.UnitTests/Contacts.Auth.UnitTests.csproj", "Tests/Contacts.Auth.UnitTests/"]
COPY ["Tests/Contacts.Contact.UnitTests/Contacts.Contact.UnitTests.csproj", "Tests/Contacts.Contact.UnitTests/"]
RUN dotnet restore "./contacts-backend.sln"
COPY . .

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Source/Contacts.WebApi.API/Contacts.WebApi.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Contacts.WebApi.API.dll"]
