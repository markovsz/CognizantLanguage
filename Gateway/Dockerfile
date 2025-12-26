FROM nginx:1.29-alpine

EXPOSE 80

WORKDIR /app

COPY ./nginx.conf /etc/nginx/nginx.conf
COPY ./certs/auth_api.crt /usr/local/share/ca-certificates/auth_api.crt
RUN update-ca-certificates

COPY ./certs/fullchain.pem /etc/nginx/ssl/
COPY ./certs/privkey.pem /etc/nginx/ssl/private/ 


RUN chmod 775 /etc/nginx/ssl
RUN chmod 644 /etc/nginx/ssl/fullchain.pem

RUN chown 0:70 /etc/nginx/ssl/private
RUN chmod 710 /etc/nginx/ssl/private
RUN chmod 640 /etc/nginx/ssl/private/privkey.pem

ENTRYPOINT ["nginx", "-g", "daemon off;"]