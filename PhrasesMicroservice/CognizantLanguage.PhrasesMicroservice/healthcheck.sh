#!/bin/bash

curl --fail --silent --max-time 5 http://phrases_api/health > /dev/null
phrases_ok=$?

if [ $phrases_ok -eq 0 ]; then
	exit 0
else
	exit 1
fi