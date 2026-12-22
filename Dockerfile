# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY grow-log.csproj ./
RUN dotnet restore grow-log.csproj
COPY . .

FROM build AS publish
RUN dotnet publish grow-log.csproj -c Release -o /out /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
WORKDIR /app
COPY --from=publish /out .
RUN mkdir -p data/photos && chown -R $APP_UID data
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "grow-log.dll"]
