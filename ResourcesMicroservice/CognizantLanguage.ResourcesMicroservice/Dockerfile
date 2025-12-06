FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["ResourcesApi/ResourcesApi.csproj", "ResourcesApi/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
RUN dotnet restore "ResourcesApi/ResourcesApi.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet build "ResourcesApi/ResourcesApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ResourcesApi/ResourcesApi.csproj" -c Release -o /app/publish /p:UseAppHost=false
WORKDIR "/src/"
ENV PATH="${PATH}:/root/.dotnet/tools"

FROM base AS final
WORKDIR /app

RUN apt update && apt install -y curl

COPY ./healthcheck.sh .
RUN chmod +x ./healthcheck.sh

COPY ["./certs/localhost.crt", "/usr/local/share/ca-certificates/localhost.crt"]
RUN update-ca-certificates


COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ResourcesApi.dll"]