# STAGE 1: BUILD
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# COPIA CSPROJS/DEPS
COPY aplic/aplic.csproj aplic/aplic.csproj
COPY infra/infra.csproj infra/infra.csproj
COPY web/web.csproj web/web.csproj
RUN dotnet restore web/web.csproj

# COPIA CODIGO
COPY aplic aplic
COPY infra infra
COPY web web

RUN dotnet publish web/web.csproj -c Release -o /app

# STAGE 2: RUNTIME
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT [ "dotnet", "web.dll" ]