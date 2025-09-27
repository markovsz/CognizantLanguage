# Use the official SQL Server image
FROM mcr.microsoft.com/mssql/server:2022-CU16-ubuntu-22.04 AS sqlserver
ENV ACCEPT_EULA=Y 
ENV SA_PASSWORD=myPassword1!
ENV MSSQL_SA_PASSWORD=myPassword1!

# Add optional environment variable for database name
ENV MSSQL_DBNAME=CognizantLanguage_ResourcesDB

USER root

WORKDIR /var/opt/mssql/

COPY ./Infrastructure/DbConfig/install_deps.sh ./install_deps.sh
RUN chmod +x ./install_deps.sh && ./install_deps.sh