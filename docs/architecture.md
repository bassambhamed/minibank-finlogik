# Architecture de MiniBank

Cette documentation décrit les projets, composants et échanges observables dans le code de la solution. Les éléments dépendant de l'environnement ou non établis par le code sont signalés comme **à confirmer**.

## Projets et responsabilités

| Projet | Responsabilité vérifiée |
|---|---|
| `MiniBank.AppHost` | Point d'entrée d'orchestration Aspire. Déclare les applications `accounts`, `fxrates`, `transfers`, `web-legacy` et `gateway`, leurs références de services et l'ordre d'attente de Gateway sur Transfers. |
| `MiniBank.ServiceDefaults` | Bibliothèque partagée appelée par les applications ASP.NET Core. Configure la découverte de services, la résilience HTTP standard, les health checks et l'instrumentation OpenTelemetry ; l'export OTLP est activé si `OTEL_EXPORTER_OTLP_ENDPOINT` est renseigné. |
| `MiniBank.Gateway` | Point d'entrée HTTP applicatif. Utilise YARP pour router les API et transmettre les autres chemins à l'application web statique. |
| `MiniBank.Web.Legacy` | Sert les fichiers frontend statiques de `wwwroot` au moyen des middlewares de fichiers par défaut et de fichiers statiques. |
| `MiniBank.Accounts` | Expose les API de clients et de comptes. Contient le modèle de compte, les mouvements, les données déterministes d'initialisation et leur stockage en mémoire. |
| `MiniBank.Transfers` | Expose l'API des virements et orchestre les règles métier, les appels aux services Accounts et FxRates, l'historique en mémoire et les métriques propres aux virements. |
| `MiniBank.FxRates` | Expose les API de devises et de taux, ainsi qu'une API d'administration du mode chaos. `SimulatedFxProvider` produit les taux et simule latence et échecs. |

Les six projets exécutables ciblent ASP.NET Core ou Aspire ; `MiniBank.ServiceDefaults` est une bibliothèque partagée, pas un service HTTP autonome. Les cinq applications ASP.NET Core appellent `AddServiceDefaults`.

## Points d'entrée et composants principaux

- **Orchestration** : `MiniBank.AppHost/AppHost.cs` construit et lance l'application distribuée en déclarant les projets et les références Aspire.
- **Services HTTP** : `Program.cs` est le point d'entrée de chacun de `Accounts`, `Transfers`, `FxRates`, `Gateway` et `Web.Legacy`. Les trois services métier enregistrent leurs services et stockages, puis associent leurs groupes de routes.
- **Gateway** : `MiniBank.Gateway/Program.cs` charge la configuration `ReverseProxy`, ajoute la résolution de destinations par découverte de services et mappe le proxy YARP.
- **Frontend** : `MiniBank.Web.Legacy/wwwroot/index.html` charge AngularJS, ses modules route et sanitize, jQuery, les scripts MiniBank et les ressources Bootstrap. `wwwroot/js/app.js` déclare les vues ; `wwwroot/js/services.js` centralise les appels HTTP `/api/...`.
- **Accounts** : `InMemoryAccountStore` conserve clients et comptes ; `CustomerEndpoints` et `AccountEndpoints` exposent leurs opérations HTTP.
- **Transfers** : `TransferEndpoints` reçoit les requêtes. `TransferService` applique les contrôles métier et coordonne `IAccountsClient`, `IFxRatesClient`, `InMemoryTransferStore` et `TransfersMetrics`.
- **FxRates** : `FxEndpoints` expose les taux servis par `SimulatedFxProvider`. `ChaosSettings` permet de modifier la latence ajoutée et le taux d'échec simulés.
- **Composants communs** : `MiniBank.ServiceDefaults/Extensions.cs` configure les clients HTTP, la découverte, la résilience et les signaux de télémétrie communs.

## Flux principaux

### Navigation et routage

1. Le navigateur demande le frontend au Gateway.
2. La route YARP générique `{**rest}` transmet les chemins ne correspondant pas aux routes API vers `web-legacy`, qui sert `wwwroot`.
3. Le frontend appelle les API sous `/api/...` via `BankApi` dans `services.js`.
4. Gateway route les requêtes `GET /api/customers/...` et `GET /api/accounts/...` vers Accounts ; `/api/transfers/...` vers Transfers ; et `GET /api/fx/...` vers FxRates. La méthode HTTP est restreinte par la configuration pour les routes Accounts et FxRates, mais pas pour la route Transfers.

Les opérations Accounts `POST /api/accounts/{id}/debit` et `POST /api/accounts/{id}/credit` sont utilisées par Transfers mais ne correspondent pas aux méthodes permises dans la route Accounts de Gateway.

### Création d'un virement

1. `TransferEndpoints` transmet la requête à `TransferService`.
2. Transfers vérifie le montant et les comptes, qu'il récupère via `AccountsClient`.
3. Transfers consulte son historique en mémoire pour contrôler le plafond journalier.
4. Si les devises diffèrent, `FxRatesClient` demande une cotation à FxRates ; Transfers calcule alors le montant crédité. Si elles sont identiques, aucun appel de change n'est nécessaire.
5. Transfers demande à Accounts de débiter le compte source (montant et frais), puis de créditer le compte cible.
6. Après ces opérations, Transfers conserve le virement et sa cotation éventuelle dans `InMemoryTransferStore`, enregistre ses métriques et renvoie le résultat HTTP.

### Taux de change

FxRates calcule les taux à partir d'une table de références en mémoire, avec EUR comme base, construit une réponse JSON, puis la désérialise avec Newtonsoft.Json. Les paramètres nom, URL et clé présents dans la configuration ne démontrent pas un appel externe : le code de `SimulatedFxProvider` ne réalise pas de requête HTTP à cette URL et les taux utilisés sont simulés localement.

## Dépendances et technologies repérées

- **Plateforme** : SDK .NET `10.0.100` (avec `latestFeature` comme politique de roll-forward) et cible `net10.0`.
- **Services web** : ASP.NET Core et minimal APIs ; stockage applicatif en mémoire dans Accounts et Transfers.
- **Orchestration** : `Aspire.AppHost.Sdk` version `13.6.5`.
- **Proxy et découverte** : YARP (`Yarp.ReverseProxy` version `2.3.0`), `Microsoft.Extensions.ServiceDiscovery` et `Microsoft.Extensions.ServiceDiscovery.Yarp` (versions centralisées `10.11.1`).
- **Résilience HTTP** : `Microsoft.Extensions.Http.Resilience` (`10.11.1`) pour les clients HTTP ; Transfers configure aussi une politique de nouvelle tentative et un timeout pour FxRates.
- **Télémétrie** : OpenTelemetry pour logs, traces et métriques, avec exporteur OTLP disponible et activé seulement si la variable d'environnement correspondante est définie. Les packages OpenTelemetry sont centralisés en version `1.21.0`.
- **Sérialisation** : Newtonsoft.Json (`12.0.3`) est référencé par FxRates pour le payload simulé du fournisseur. Les échanges HTTP des clients Transfers utilisent également les helpers JSON de .NET.
- **Frontend statique** : AngularJS `1.8.3` et Bootstrap `3.4.1` sont identifiables dans les ressources embarquées ; jQuery est aussi fourni dans `wwwroot/lib`.

## Diagramme

```mermaid
flowchart LR
    Browser["Navigateur"] --> Gateway["Gateway<br/>YARP"]
    Gateway -->|"/api/customers, /api/accounts (GET)"| Accounts["Accounts<br/>API et données en mémoire"]
    Gateway -->|"/api/transfers"| Transfers["Transfers<br/>règles métier et historique en mémoire"]
    Gateway -->|"/api/fx (GET)"| FxRates["FxRates<br/>API de taux"]
    Gateway -->|"autres chemins"| Web["Web.Legacy<br/>frontend statique"]
    Transfers -->|"comptes, débit, crédit"| Accounts
    Transfers -->|"cotation si devises différentes"| FxRates
    FxRates --> Provider["SimulatedFxProvider<br/>taux simulés"]

    AppHost["AppHost<br/>orchestration Aspire"] -. "déclare / référence" .-> Gateway
    AppHost -.-> Web
    AppHost -.-> Accounts
    AppHost -.-> Transfers
    AppHost -.-> FxRates

    Defaults["ServiceDefaults<br/>découverte, résilience, télémétrie"] -. "référence partagée" .-> Gateway
    Defaults -.-> Web
    Defaults -.-> Accounts
    Defaults -.-> Transfers
    Defaults -.-> FxRates
```

## Éléments à confirmer

- Le comportement exact de la résolution d'adresses, des protocoles et des ports dépend de l'exécution Aspire et de sa configuration ; le code consulté déclare les références de services sans fixer ici toutes les valeurs effectives.
- Le lancement et les capacités exactes du dashboard Aspire sont fournis par l'outillage Aspire ; ils ne sont pas implémentés comme projet applicatif dans les sources examinées.
- La version de jQuery n'est pas établie par les fichiers frontend examinés.
- La présence des paramètres de fournisseur externe dans la configuration FxRates ne permet pas de confirmer l'existence, la disponibilité ou l'utilisation d'un fournisseur distant ; l'implémentation actuelle observée est simulée.