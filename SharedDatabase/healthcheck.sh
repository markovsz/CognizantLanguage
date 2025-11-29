#!/bin/bash

curl --fail --silent --max-time 5 http://translator/health > /dev/null
translator_ok=$?


if [ $translator_ok -eq 0 ]; then
	exit 0
else
	exit 1
fi