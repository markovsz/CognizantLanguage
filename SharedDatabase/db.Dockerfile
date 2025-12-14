ARG DB_PASSWORD

# Use the official SQL Server image
FROM mcr.microsoft.com/mssql/server:2022-CU16-ubuntu-22.04 AS sqlserver
ENV ACCEPT_EULA=Y 
ENV SA_PASSWORD=${DB_PASSWORD}
ENV MSSQL_SA_PASSWORD=${DB_PASSWORD}

USER root

COPY ./install_deps.sh ./install_deps.sh
RUN chmod +x ./install_deps.sh && ./install_deps.sh