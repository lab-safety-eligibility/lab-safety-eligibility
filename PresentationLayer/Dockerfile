FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY global.json ./
COPY SharedLibrary/SharedLibrary.csproj SharedLibrary/
COPY DataAccessLayer/DataAccessLayer.csproj DataAccessLayer/
COPY BusinessLayer/BusinessLayer.csproj BusinessLayer/
COPY PresentationLayer/PresentationLayer.csproj PresentationLayer/

RUN dotnet restore PresentationLayer/PresentationLayer.csproj

COPY SharedLibrary/ SharedLibrary/
COPY DataAccessLayer/ DataAccessLayer/
COPY BusinessLayer/ BusinessLayer/
COPY PresentationLayer/ PresentationLayer/

RUN dotnet publish PresentationLayer/PresentationLayer.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && adduser --disabled-password --gecos "" appuser \
    && chown -R appuser /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

USER appuser
ENTRYPOINT ["dotnet", "PresentationLayer.dll"]
