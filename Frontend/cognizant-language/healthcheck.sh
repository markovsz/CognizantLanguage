#!/bin/bash

curl --fail --silent --max-time 5 http://frontend/health > /dev/null
frontend_ok=$?


if [ $frontend_ok -eq 0 ]; then
	exit 0
else
	exit 1
fi