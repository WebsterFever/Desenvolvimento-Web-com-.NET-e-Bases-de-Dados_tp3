# Exercício 8

GetByNameAsync com Include(Country), Include(Properties) e EF.Functions.Collate(Name, "NOCASE"). Links na Index e página CityDetails. Execute `Update-Database -Project Exercicio8.CityBreaks.Web -StartupProject Exercicio8.CityBreaks.Web`. Banco citybreaks-ex8.db. Teste /CityDetails?name=Toronto, /CityDetails?name=toronto e /CityDetails?name=Inexistente (404). NOCASE do SQLite ignora caixa apenas para caracteres ASCII. Nenhuma nova migration necessária.
