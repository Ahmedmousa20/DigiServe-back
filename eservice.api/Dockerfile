# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER root
RUN apt-get update && apt-get install -y --no-install-recommends \
    fontconfig \
    libfreetype6 \
    libjpeg62-turbo \
    libpng16-16 \
    libx11-6 \
    libxcb1 \
    libxext6 \
    libxrender1 \
    xfonts-75dpi \
    xfonts-base \
    && rm -rf /var/lib/apt/lists/*
USER $APP_UID
WORKDIR /app
EXPOSE 7000


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["eservice.api/eservice.Webapi.csproj", "eservice.api/"]
COPY ["eservice.application/eservice.application.csproj", "eservice.application/"]
COPY ["eservice.core/eservice.core.csproj", "eservice.core/"]
COPY ["eservice.cronjobs/eservice.cronjobs.csproj", "eservice.cronjobs/"]
COPY ["eservice.flowable/eservice.flowable.csproj", "eservice.flowable/"]
COPY ["eservice.infrastructure/eservice.infrastructure.csproj", "eservice.infrastructure/"]
COPY ["eservice.integration/eservice.integration.csproj", "eservice.integration/"]
RUN dotnet restore "./eservice.api/eservice.Webapi.csproj"
COPY . .
WORKDIR "/src/eservice.api"
RUN dotnet build "./eservice.Webapi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./eservice.Webapi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "eservice.Webapi.dll"]
