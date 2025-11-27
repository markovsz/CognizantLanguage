FROM node:20-alpine
WORKDIR /app
EXPOSE 80

COPY package*.json .
RUN npm ci
RUN npm install entities@2.2.0

COPY . .

CMD ["/app/node_modules/.bin/ng", "serve", "--host", "0.0.0.0", "--port", "80"]
