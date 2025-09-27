#!/bin/bash
# Wait until SQL Server is ready
echo "Waiting for SQL Server to start..."
until /opt/mssql-tools/bin/sqlcmd -S resources_sqlserver -U sa -P 'myPassword1!' -Q "SELECT 1"
do
    echo "again..."
    sleep 1
done 

/opt/mssql-tools/bin/sqlcmd -S resources_sqlserver -U sa -P "myPassword1!" -Q "SELECT fulltextserviceproperty('IsFullTextInstalled');"


echo "Running init.sql..."
/opt/mssql-tools/bin/sqlcmd -S resources_sqlserver -U sa -P 'myPassword1!' -i ./CognizantLanguageDB_Tables.sql 
/opt/mssql-tools/bin/sqlcmd -S resources_sqlserver -U sa -P 'myPassword1!' -d CognizantLanguage_ResourcesDB -i ./CognizantLanguageDB_Procedures.sql
echo "Done."