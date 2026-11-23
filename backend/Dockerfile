FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ProctoringApp.API.csproj ./
RUN dotnet restore "ProctoringApp.API.csproj"

COPY . ./
RUN dotnet publish "ProctoringApp.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./
RUN mkdir -p /app/wwwroot/avatars /app/wwwroot/snapshots /app/wwwroot/audio_evidence /app/wwwroot/uploads/questions

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

ENTRYPOINT ["sh", "-c", "exec dotnet ProctoringApp.API.dll --urls http://0.0.0.0:${PORT:-10000}"]
