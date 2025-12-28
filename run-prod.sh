docker network create app-net
docker-compose \
	-p cognizant_language \
	--env-file ./.env.prod \
	-f docker-compose.yml \
	-f ./Gateway/docker-compose.prod.yml \
	-f ./SharedDatabase/docker-compose.prod.yml \
	-f ./AuthMicroservice/CognizantLanguage.AuthMicroservice/docker-compose.prod.yml \
	-f ./PhrasesMicroservice/CognizantLanguage.PhrasesMicroservice/docker-compose.prod.yml \
	-f ./ResourcesMicroservice/CognizantLanguage.ResourcesMicroservice/docker-compose.prod.yml \
	-f ./Translator/docker-compose.yml \
	-f ./Frontend/cognizant-language/docker-compose.prod.yml up -d