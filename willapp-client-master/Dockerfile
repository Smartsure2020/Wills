FROM node:lts AS base-builder

WORKDIR /tmp

# Install dotnet 8
RUN wget https://packages.microsoft.com/config/debian/12/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
RUN dpkg -i packages-microsoft-prod.deb
RUN rm packages-microsoft-prod.deb

RUN apt-get update -y
RUN apt-get upgrade -y
RUN apt-get install -y dotnet-sdk-8.0

FROM nginx:1.25-alpine AS base

WORKDIR /usr/share/nginx/html

COPY ./docker/nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80

#FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
FROM base-builder AS build
ARG BUILD_CONFIGURATION=Release

# Restore Project
WORKDIR /src
COPY ["WillApp.Client/WillApp.Client.csproj", "WillApp.Client/"]
RUN dotnet restore "./WillApp.Client/./WillApp.Client.csproj"
COPY . .

# Navigate to restored project
WORKDIR /src/WillApp.Client

# Publish Project
RUN dotnet publish "./WillApp.Client.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final

WORKDIR /usr/share/nginx/html
COPY --from=build /app/publish/wwwroot .