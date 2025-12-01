#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Como temos feeds privados, precisamos instalar o provider de credenciais do Azure Artifacts
RUN curl -L https://raw.githubusercontent.com/Microsoft/artifacts-credprovider/master/helpers/installcredprovider.sh  | sh

COPY ["Omint.Lcp.csproj", "."]

# Como temos feeds privados, precisamos configurar o VSS_NUGET_EXTERNAL_FEED_ENDPOINTS
ARG FEED_ACCESSTOKEN
ENV VSS_NUGET_EXTERNAL_FEED_ENDPOINTS="{\"endpointCredentials\": [{\"endpoint\":\"https://omintbr.pkgs.visualstudio.com/c814097a-0123-4042-9e12-d884b2d3c16a/_packaging/Omint_Fontes_Feed/nuget/v3/index.json\", \"username\":\"docker\", \"password\":\"${FEED_ACCESSTOKEN}\"}]}"

# Para testes, podemos imprimir o valor da variável de ambiente. Remover após testes
RUN echo "VSS_NUGET_EXTERNAL_FEED_ENDPOINTS=$VSS_NUGET_EXTERNAL_FEED_ENDPOINTS"

# Para testes, podemos imprimir o valor da variável de ambiente. Remover após testes
RUN echo "FEED_ACCESSTOKEN=$FEED_ACCESSTOKEN"

RUN dotnet restore "./Omint.Lcp.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/."
RUN dotnet build "Omint.Lcp.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Omint.Lcp.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Omint.Lcp.dll"]