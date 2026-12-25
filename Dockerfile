FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS publish
WORKDIR /src
COPY ["ElkollegeAdmissionsBot.csproj", "./"]
RUN dotnet restore "ElkollegeAdmissionsBot.csproj"
COPY . .
RUN dotnet publish "./ElkollegeAdmissionsBot.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ElkollegeAdmissionsBot.dll"]
