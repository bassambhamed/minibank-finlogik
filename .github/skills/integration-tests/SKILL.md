---
name: integration-tests
description: Écrit des tests d'intégration WebApplicationFactory pour un service de MiniBank (Transfers en priorité), avec des doublures des services appelés, puis mesure la couverture de lignes et la compare au seuil de 70 %. À utiliser pour tester un endpoint, couvrir un refus métier ou un cas d'erreur d'API, traiter une issue de tests, ou faire monter la couverture.
---
# Tests d'intégration de MiniBank

Un test d'intégration démarre le service dans le processus du test avec `WebApplicationFactory`, remplace Accounts et FxRates par des doublures, puis l'appelle en HTTP. C'est le seul niveau de test qui fait monter la couverture des services.

## Démarche

1. Lis l'endpoint et le service applicatif visés ; liste leurs branches : succès, chaque refus, chaque code HTTP.
2. Si `tests/MiniBank.Transfers.Tests/Support/` n'existe pas, crée-le à partir des gabarits de [modeles/](modeles/) : `TransfersApiFactory.cs`, `FakeAccountsClient.cs`, `FakeFxRatesClient.cs`. Ajoute au projet de test le paquet `Microsoft.AspNetCore.Mvc.Testing`, version dans `Directory.Packages.props`, et annonce-le dans le plan.
3. Écris un test par branche visée, sur le modèle de [modeles/ExempleDeTest.cs](modeles/ExempleDeTest.cs) :
   - une fabrique par test, car le magasin de virements est en mémoire et le plafond journalier en dépend ;
   - les comptes et les taux déclarés dans les doublures ;
   - le code HTTP **et** le titre du ProblemDetails vérifiés.
4. Lance `dotnet test --project tests/MiniBank.Transfers.Tests` : tous les tests doivent passer.
5. **Couverture**, seulement quand la tâche la demande (issue de tests, seuil, couverture à faire monter) :
   - lance [scripts/coverage.sh](scripts/coverage.sh) ;
   - lis `coverage-report/SummaryGithub.md` et complète les branches non couvertes jusqu'au seuil ;
   - le script a besoin du paquet `Microsoft.Testing.Extensions.CodeCoverage` dans le projet de test et de l'outil local `reportgenerator` (manifeste `dotnet-tools.json`). S'il en manque un, propose de l'ajouter et attends mon accord.
6. Montre le résultat : tests ajoutés et, si elle a été mesurée, la couverture avant et après.

## Règles

- Jamais d'appel au vrai Accounts ou au vrai FxRates dans un test d'intégration ; jamais de `Thread.Sleep`.
- Un test d'historique a besoin de l'historique de démonstration : `new TransfersApiFactory(seedTransfers: 2_000)`.
- Ne modifie pas le code de production pour faire passer un test. Si un test révèle un comportement contraire à l'issue ou au code, arrête-toi et signale-le.
- Pour un endpoint ou un correctif, teste ce qui change, et rien d'autre : le seuil ne justifie pas de sortir du périmètre de la tâche.
- Les tests de bout en bout (Aspire.Hosting.Testing) vont dans `tests/MiniBank.EndToEnd.Tests` : ils vérifient le système, pas la couverture.
