FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish "Proyecto DSW y DAW Backaend.csproj" -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=10000
ENTRYPOINT ["dotnet", "Proyecto DSW y DAW Backaend.dll"]