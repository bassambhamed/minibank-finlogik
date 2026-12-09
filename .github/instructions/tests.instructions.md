---
applyTo: "tests/**"
---
# Tests

- xUnit v3 (`xunit.v3`) sur Microsoft.Testing.Platform ; un projet par service, `tests/MiniBank.<Service>.Tests`, et `tests/MiniBank.EndToEnd.Tests` pour les tests Aspire.Hosting.Testing.
- Nommage : `Sujet_condition_resultat`, en anglais, par exemple `Post_above_the_balance_returns_409`.
- Organisation Arrange, Act, Assert, séparés par une ligne vide ; une seule raison d'échouer par test.
- Annulation : passer `TestContext.Current.CancellationToken` aux appels asynchrones.
- Un test d'API vérifie le code HTTP et, en cas d'erreur, le titre du ProblemDetails.
- Jamais `dotnet new xunit` tel quel : il produit un projet xUnit v2 avec des versions dans le `.csproj`.
