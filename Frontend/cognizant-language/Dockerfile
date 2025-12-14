ARG CONF_STAGE;

FROM node:20-alpine as base
WORKDIR /app
EXPOSE 80

COPY package*.json .
RUN npm ci
RUN npm install entities@2.2.0

COPY . .

RUN apk add curl

COPY ./healthcheck.sh .
RUN chmod +x ./healthcheck.sh

FROM base as development
CMD ["/app/node_modules/.bin/ng", "serve", "--host", "0.0.0.0", "--port", "80", "--configuration", "development"] 

FROM base as production
CMD ["/app/node_modules/.bin/ng", "serve", "--host", "0.0.0.0", "--port", "80", "--configuration", "production"] 
