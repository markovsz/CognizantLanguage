#!/bin/bash

curl --fail --silent --max-time 5 https://auth_api/.well-known/openid-configuration > /dev/null
auth_ok=$?

if [ $auth_ok -eq 0 ]; then
	exit 0
else
	exit 1
fi