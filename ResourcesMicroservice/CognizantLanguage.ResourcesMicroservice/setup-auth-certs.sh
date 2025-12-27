#!/bin/sh

cp ./certs/localhost.crt /usr/local/share/ca-certificates/localhost.crt
update-ca-certificates