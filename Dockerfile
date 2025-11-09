FROM nginx:1.29-alpine

EXPOSE 80

WORKDIR /app

COPY ./nginx.conf /etc/nginx/nginx.conf
COPY ./certs/localhost.crt /usr/local/share/ca-certificates/localhost.crt
COPY ./certs/auth_api.crt /usr/local/share/ca-certificates/auth_api.crt
RUN update-ca-certificates

ENTRYPOINT ["nginx", "-g", "daemon off;"]