#!/usr/bin/env bash

dotnet dev-certs https
dotnet dev-certs https --trust
dotnet run --project PatientApp.Api/PatientApp.Api.csproj --urls "https://0.0.0.0:7015;http://0.0.0.0:7016" --no-launch-profile
