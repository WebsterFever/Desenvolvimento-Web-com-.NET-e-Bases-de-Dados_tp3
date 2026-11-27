# Exercício 2 – Entidade Country e primeira migração

Abra CityBreaks.Web/Exercicio2.CityBreaks.Web.csproj no Visual Studio. Restaure os pacotes e compile. Em Tools > NuGet Package Manager > Package Manager Console, selecione CityBreaks.Web como Default project e execute `Update-Database`. A migration InitialCreate já está incluída; não execute Add-Migration novamente. Execute F5 e confirme a mensagem de consulta à tabela Countries. O arquivo citybreaks.db é local e não é versionado. A migration foi escrita no código, mas ainda precisa ser aplicada e validada localmente.
