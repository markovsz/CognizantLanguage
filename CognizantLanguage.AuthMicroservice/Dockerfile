FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["AuthApi/AuthApi.csproj", "AuthApi/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
RUN dotnet restore "AuthApi/AuthApi.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet build "AuthApi/AuthApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AuthApi/AuthApi.csproj" -c Release -o /app/publish /p:UseAppHost=false
WORKDIR "/src/"

FROM base AS final
WORKDIR /app

COPY ./healthcheck.sh .
RUN chmod +x ./healthcheck.sh

RUN apt update && apt install -y curl

COPY ["./certs/localhost.pfx", "/https/localhost.pfx"]
COPY ["./certs/localhost.crt", "/usr/local/share/ca-certificates/localhost.crt"]
RUN update-ca-certificates

COPY ./entrypoint.sh .
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AuthApi.dll"]