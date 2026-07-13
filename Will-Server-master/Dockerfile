FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

# Set Timezone
ENV TZ="Africa/Johannesburg"

# Patch Container with Updates
RUN apt-get -y update

# Install QuestPDF dependency for Linux
RUN apt-get -y install libfontconfig1

USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WillApp.Server/WillApp.Server.csproj", "WillApp.Server/"]
RUN dotnet restore "./WillApp.Server/./WillApp.Server.csproj"
COPY . .
WORKDIR "/src/WillApp.Server"
RUN dotnet build "./WillApp.Server.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./WillApp.Server.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Copy all MailTemplates files into container /app folder
RUN mkdir MailTemplates
COPY WillApp.Server/MailTemplates MailTemplates/

ENTRYPOINT ["dotnet", "WillApp.Server.dll"]