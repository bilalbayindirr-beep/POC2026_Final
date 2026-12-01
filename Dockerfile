FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG OPENIDDICT_CERT_PASSPHRASE=57f95206-f2c6-48e3-99c6-5d39c1d03214

WORKDIR /src

# Install Node.js 20, Yarn, and ABP CLI for restoring MVC client libraries (wwwroot/libs)
RUN apt-get update && apt-get install -y --no-install-recommends curl ca-certificates gnupg \
    && mkdir -p /etc/apt/keyrings \
    && curl -fsSL https://deb.nodesource.com/gpgkey/nodesource-repo.gpg.key | gpg --dearmor -o /etc/apt/keyrings/nodesource.gpg \
    && echo "deb [signed-by=/etc/apt/keyrings/nodesource.gpg] https://deb.nodesource.com/node_20.x nodistro main" > /etc/apt/sources.list.d/nodesource.list \
    && apt-get update && apt-get install -y --no-install-recommends nodejs \
    && npm install -g yarn \
    && rm -rf /var/lib/apt/lists/*

ENV PATH="${PATH}:/root/.dotnet/tools"
RUN dotnet tool install -g Volo.Abp.Studio.Cli --version 4.0.0 || dotnet tool install -g Volo.Abp.Cli

# Copy project and props files first to optimize Docker layer caching
COPY POC2026.slnx common.props NuGet.Config ./
COPY modules/bbay/common.props modules/bbay/
COPY POC2026/POC2026.csproj POC2026/
COPY modules/bbay/src/BBAY.Domain.Shared/BBAY.Domain.Shared.csproj modules/bbay/src/BBAY.Domain.Shared/
COPY modules/bbay/src/BBAY.Domain/BBAY.Domain.csproj modules/bbay/src/BBAY.Domain/
COPY modules/bbay/src/BBAY.Application.Contracts/BBAY.Application.Contracts.csproj modules/bbay/src/BBAY.Application.Contracts/
COPY modules/bbay/src/BBAY.Application/BBAY.Application.csproj modules/bbay/src/BBAY.Application/
COPY modules/bbay/src/BBAY.EntityFrameworkCore/BBAY.EntityFrameworkCore.csproj modules/bbay/src/BBAY.EntityFrameworkCore/
COPY modules/bbay/src/BBAY.HttpApi/BBAY.HttpApi.csproj modules/bbay/src/BBAY.HttpApi/
COPY modules/bbay/src/BBAY.HttpApi.Client/BBAY.HttpApi.Client.csproj modules/bbay/src/BBAY.HttpApi.Client/
COPY modules/bbay/src/BBAY.Web/BBAY.Web.csproj modules/bbay/src/BBAY.Web/

RUN dotnet restore POC2026/POC2026.csproj

# Copy remaining source files
COPY . .

# Restore ABP MVC client-side libraries into POC2026/wwwroot/libs
RUN cd /src/POC2026 && abp install-libs

# Ensure OpenIddict signing/encryption certificate exists for Production runtime
RUN if [ ! -f /src/POC2026/openiddict.pfx ]; then \
        dotnet dev-certs https -ep /src/POC2026/openiddict.pfx -p "${OPENIDDICT_CERT_PASSPHRASE}"; \
    fi

RUN dotnet publish /src/POC2026/POC2026.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /app/Logs \
    && chown -R $APP_UID:$APP_UID /app

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish ./

USER $APP_UID
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "POC2026.dll"]
