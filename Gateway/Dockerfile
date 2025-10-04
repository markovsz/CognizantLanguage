FROM nginx:latest

EXPOSE 80

WORKDIR /app

COPY ./nginx.conf /etc/nginx/nginx.conf
#COPY ./nginx/ssl /etc/nginx/ssl

ENTRYPOINT ["nginx", "-g", "daemon off;"]