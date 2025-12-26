docker network create app-net
docker-compose \
	-p cognizant_language \
	--env-file ./.env \
	-f docker-compose.yml \
	-f ./Gateway/docker-compose.yml \
	-f ./SharedDatabase/docker-compose.yml \
	-f ./AuthMicroservice/CognizantLanguage.AuthMicroservice/docker-compose.yml \
	-f ./PhrasesMicroservice/CognizantLanguage.PhrasesMicroservice/docker-compose.yml \
	-f ./ResourcesMicroservice/CognizantLanguage.ResourcesMicroservice/docker-compose.yml \
	-f ./Translator/docker-compose.yml \
	-f ./Frontend/cognizant-language/docker-compose.yml build