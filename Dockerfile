# build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Pefi.Portal/Pefi.Portal.csproj Pefi.Portal/
COPY src/Pefi.Services/Pefi.Services.csproj Pefi.Services/
RUN dotnet restore Pefi.Services/Pefi.Services.csproj

COPY src/Pefi.Portal/ Pefi.Portal/
COPY src/Pefi.Services/ Pefi.Services/
RUN dotnet publish Pefi.Services/Pefi.Services.csproj -c Release -o /app

# runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

# install docker cli + compose plugin
RUN apt-get update && \
    apt-get install -y --no-install-recommends ca-certificates curl gnupg && \
    install -m 0755 -d /etc/apt/keyrings && \
    curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc && \
    chmod a+r /etc/apt/keyrings/docker.asc && \
    echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo "$VERSION_CODENAME") stable" > /etc/apt/sources.list.d/docker.list && \
    apt-get update && \
    apt-get install -y --no-install-recommends docker-ce-cli docker-compose-plugin && \
    rm -rf /var/lib/apt/lists/*

USER root

WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
ENV HOME=/root
EXPOSE 8080

ENTRYPOINT ["dotnet", "Pefi.Services.dll"]
