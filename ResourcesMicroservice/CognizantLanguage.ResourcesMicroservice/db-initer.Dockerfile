FROM ubuntu:22.04

# Install curl and Microsoft package dependencies
RUN apt-get update && apt-get install -y \
    curl \
    apt-transport-https \
    gnupg \
    && curl https://packages.microsoft.com/keys/microsoft.asc | apt-key add - \
    && curl https://packages.microsoft.com/config/ubuntu/22.04/prod.list > /etc/apt/sources.list.d/msprod.list \
    && apt-get update && ACCEPT_EULA=Y apt-get install -y mssql-tools unixodbc-dev

WORKDIR "/src/"

COPY ./Infrastructure/DbConfig/CognizantLanguageDB_Tables.sql ./CognizantLanguageDB_Tables.sql
COPY ./Infrastructure/DbConfig/CognizantLanguageDB_Procedures.sql ./CognizantLanguageDB_Procedures.sql
COPY ./Infrastructure/DbConfig/dbinit.sh ./dbinit.sh

RUN chmod +x ./dbinit.sh

ENTRYPOINT ["/bin/bash", "./dbinit.sh"] 