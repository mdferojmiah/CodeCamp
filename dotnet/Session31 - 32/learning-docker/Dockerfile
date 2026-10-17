# FROM mcr.microsoft.com/dotnet/sdk:10.0

# WORKDIR /app

# COPY . .

# RUN dotnet publish -c release -o /app/publish

# WORKDIR /app/publish

# ENTRYPOINT [ "dotnet", "learning-docker.dll" ]

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /src/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /src/publish .
ENTRYPOINT [ "dotnet", "learning-docker.dll" ]
