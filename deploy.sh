#!/bin/bash
dotnet publish -c Release
scp -r bin/Release/net9.0/publish/* root@161.35.14.17:~/BlazorBlitz/
ssh root@161.35.14.17 "~/BlazorBlitz/start.sh ; exit"
