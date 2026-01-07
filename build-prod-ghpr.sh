docker network create app-net

docker image pull ghcr.io/markovsz/auth-mc-prod:latest
docker image pull ghcr.io/markovsz/phrases-mc-prod:latest
docker image pull ghcr.io/markovsz/resources-mc-prod:latest
docker image pull ghcr.io/markovsz/resources-db-initer-prod:latest
docker image pull ghcr.io/markovsz/frontend-prod:latest
docker image pull ghcr.io/markovsz/gateway-prod:latest
docker image pull ghcr.io/markovsz/shared-db-prod:latest

docker-compose \
	-p cognizant_language \
	--env-file ./.env.prod \
	-f docker-compose.yml \
	-f ./Gateway/docker-compose.prod-ghpr.yml \
	-f ./SharedDatabase/docker-compose.prod-ghpr.yml \
	-f ./AuthMicroservice/CognizantLanguage.AuthMicroservice/docker-compose.prod-ghpr.yml \
	-f ./PhrasesMicroservice/CognizantLanguage.PhrasesMicroservice/docker-compose.prod-ghpr.yml \
	-f ./ResourcesMicroservice/CognizantLanguage.ResourcesMicroservice/docker-compose.prod-ghpr.yml \
	-f ./Translator/docker-compose.yml \
	-f ./Frontend/cognizant-language/docker-compose.prod-ghpr.yml build