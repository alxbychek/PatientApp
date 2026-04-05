# Learn about building .NET container images:
# https://github.com/dotnet/dotnet-docker/blob/main/samples/README.md
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:6.0 AS build

# Set working directory name
WORKDIR /src

# Copy project/ file and restore as distinct layers
COPY --link . .



# Install dependencies
RUN dotnet restore PatientApp.sln

# Copy source code
COPY --link . .

# publish the app
RUN dotnet publish PatientApp.Api/PatientApp.Api.csproj -c Release -o /app/publish

# Install SDK 
FROM mcr.microsoft.com/dotnet/sdk:6.0

# Set working directory name
WORKDIR /src

# Copy files
COPY --link --from=build /src .

# Install EF Tool for migrations
RUN dotnet tool install --global dotnet-ef --version 6.0.36

# Update PATH enviroment variable
ENV PATH=$PATH:/root/.dotnet/tools

# Run the bash script
ENTRYPOINT ["./build.sh"]