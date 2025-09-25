#!/bin/bash
# migrate.sh - Aplica migraciones de EF en Swarm usando la red del stack

# Nombre de la red de tu stack
NETWORK="chatboti8aapi_default"
# Nombre de la imagen del API
IMAGE="chatbot_api"

docker run --rm \
  --network $NETWORK \
  --secret source=DB_PASSWORD,target=DB_PASSWORD \
  $IMAGE \
  bash -c "export PATH=/root/.dotnet/tools:\$PATH && dotnet ef database update --connection \"Server=db;Database=chatboti8a;User=root;Password=\$(cat /run/secrets/DB_PASSWORD)\""
