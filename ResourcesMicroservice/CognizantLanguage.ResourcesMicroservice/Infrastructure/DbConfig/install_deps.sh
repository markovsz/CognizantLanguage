#!/bin/bash

apt-get update \
  && apt-get install -y curl apt-transport-https gnupg ca-certificates \
  && curl https://packages.microsoft.com/keys/microsoft.asc | apt-key add - \
  && curl https://packages.microsoft.com/config/ubuntu/22.04/mssql-server-2022.list \
       | tee /etc/apt/sources.list.d/mssql-server.list \
  && apt-get update \
  && apt-get install -y mssql-server-fts \
  && apt-get clean \
  && rm -rf /var/lib/apt/lists/*