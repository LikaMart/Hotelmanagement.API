FROM dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . . 
RUN dotnet publish -c Release -o /app


FROM dotnet/sdk:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=10000
USER $APP_UID
ENTRYPOINT ["dotnet", "Hotelmanagement.API.dll"]

