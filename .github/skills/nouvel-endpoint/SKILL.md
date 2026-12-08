---
name: nouvel-endpoint
description: Ajoute un endpoint minimal API à un service de MiniBank, avec ses tests d'intégration, selon les conventions de l'équipe. Commande d'équipe, à n'utiliser que sur appel explicite /nouvel-endpoint.
argument-hint: <service> <méthode et route> <ce que renvoie l'endpoint>
disable-model-invocation: true
---
Ajoute l'endpoint décrit après la commande : le service, la méthode et la route, ce qu'il renvoie. S'il manque l'un des trois, demande-le et arrête-toi.

1. Lis le dossier `Endpoints/` et le service applicatif du service visé ; suis leurs conventions.
2. Propose un plan avant d'écrire : route, codes HTTP et corps de réponse de chaque cas, fichiers touchés, tests. Attends mon accord.
3. Mets la logique dans le service applicatif ; l'endpoint ne fait que traduire le résultat en réponse HTTP.
4. Chaque erreur répond en ProblemDetails, avec un titre court en français.
5. Vérifie dans `src/MiniBank.Gateway/appsettings.json` que le Gateway expose déjà la route ; ne modifie sa configuration que si c'est nécessaire, et dis-le.
6. Ajoute des tests d'intégration `WebApplicationFactory` : le cas nominal et chaque cas d'erreur, avec des doublures des services appelés. Pars des gabarits de `.github/skills/integration-tests/modeles/` ; ne mesure pas la couverture, sauf si je la demande.
7. Lance `dotnet build MiniBank.slnx` et les tests du service. Montre le résultat, puis rappelle-moi de lancer /review-diff.
