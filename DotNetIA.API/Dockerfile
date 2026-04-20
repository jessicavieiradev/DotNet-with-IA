FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app

COPY ["DotNetIA.API/DotNetIA.API.csproj", "DotNetIA.API/"]
RUN dotnet restore "./DotNetIA.API/DotNetIA.API.csproj"

COPY . .

WORKDIR "/app/DotNetIA.API"

EXPOSE 8080

CMD ["dotnet", "run", "--urls", "http://0.0.0.0:8080"]