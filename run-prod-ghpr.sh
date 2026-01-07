docker network create app-net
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
	-f ./Frontend/cognizant-language/docker-compose.prod-ghpr.yml up -d