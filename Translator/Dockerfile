FROM libretranslate/libretranslate:latest
EXPOSE 5000

COPY ./healthcheck.sh .
RUN chmod +x ./healthcheck.sh

RUN apt update && apt install -y curl