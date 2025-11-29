FROM nginx:1.29-alpine

EXPOSE 80

WORKDIR /app

COPY ./nginx.conf /etc/nginx/nginx.conf
COPY ./certs/auth_api.crt /usr/local/share/ca-certificates/auth_api.crt
RUN update-ca-certificates

COPY ./certs/localhost.crt /etc/nginx/ssl/cert.pem
COPY ./certs/localhost.key /etc/nginx/ssl/private/cert.key

RUN chmod 775 /etc/nginx/ssl
RUN chmod 644 /etc/nginx/ssl/*.pem

RUN chmod 710 /etc/nginx/ssl/private
RUN chmod 640 /etc/nginx/ssl/private/*.key

ENTRYPOINT ["nginx", "-g", "daemon off;"]