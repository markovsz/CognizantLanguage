#!/bin/bash

curl --fail --silent --max-time 5 http://resources_api/health > /dev/null
resources_ok=$?

if [ $resources_ok -eq 0 ]; then
	exit 0
else
	exit 1
fi