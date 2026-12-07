FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY global.json ./
COPY Shared/Shared.csproj Shared/
COPY DataAccess/DataAccess.csproj DataAccess/
COPY Business/Business.csproj Business/
COPY Presentation/Presentation.csproj Presentation/

RUN dotnet restore Presentation/Presentation.csproj

COPY Shared/ Shared/
COPY DataAccess/ DataAccess/
COPY Business/ Business/
COPY Presentation/ Presentation/

RUN dotnet publish Presentation/Presentation.csproj -c Release -o /app/publish /p:UseAppHost=false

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
ENTRYPOINT ["dotnet", "Presentation.dll"]
