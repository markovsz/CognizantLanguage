#!/bin/sh

cp ./certs/fullchain.pem /etc/nginx/ssl/
cp ./certs/privkey.pem /etc/nginx/ssl/private/

chmod 644 /etc/nginx/ssl/fullchain.pem
chmod 640 /etc/nginx/ssl/private/privkey.pem