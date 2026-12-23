FROM node:22-alpine AS web
WORKDIR /src/web
COPY web/package.json web/package-lock.json ./
RUN npm ci
COPY web/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
WORKDIR /src
COPY src/DealPipeline.Api/DealPipeline.Api.csproj src/DealPipeline.Api/
RUN dotnet restore src/DealPipeline.Api
COPY src/ src/
COPY data/ data/
COPY --from=web /src/src/DealPipeline.Api/wwwroot src/DealPipeline.Api/wwwroot
RUN dotnet publish src/DealPipeline.Api -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=api /app ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "DealPipeline.Api.dll"]
