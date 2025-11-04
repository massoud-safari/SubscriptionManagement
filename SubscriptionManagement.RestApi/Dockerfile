FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SubscriptionManagement.RestApi/SubscriptionManagement.RestApi.csproj", "SubscriptionManagement.RestApi/"]
RUN dotnet restore "SubscriptionManagement.RestApi/SubscriptionManagement.RestApi.csproj"
COPY . .
WORKDIR "/src/SubscriptionManagement.RestApi"
RUN dotnet build "./SubscriptionManagement.RestApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./SubscriptionManagement.RestApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SubscriptionManagement.RestApi.dll"]
