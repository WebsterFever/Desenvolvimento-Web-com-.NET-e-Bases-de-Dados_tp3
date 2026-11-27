# Exercício 4

Execute `Update-Database -Project Exercicio4.CityBreaks.Web -StartupProject Exercicio4.CityBreaks.Web` no Package Manager Console. Abra citybreaks-ex4.db no SQLite Toolbox e confira Properties e a FK CityId. A migration AddPropertyEntity já está incluída. O SQLite armazena decimal como TEXT por convenção do EF Core; exclusão em cascata segue a convenção do EF Core.
