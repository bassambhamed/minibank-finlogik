---
name: github-actions-dotnet
description: Écrit ou modifie un workflow GitHub Actions pour MiniBank (.NET 10, Aspire) selon les conventions de l'équipe - actions épinglées par SHA, permissions minimales, cache NuGet, couverture avec seuil bloquant, résumé de job. À utiliser pour créer ou corriger une CI, ajouter une étape ou un job, ou relire un fichier de .github/workflows.
---
# CI GitHub Actions de MiniBank

## Conventions de l'équipe

1. **Actions épinglées par SHA** : SHA complet du commit, version en commentaire. N'invente jamais un SHA. Reprends ceux du tableau ci-dessous ; pour une autre action, lis-le avec `gh api repos/<propriétaire>/<action>/commits/<tag> --jq .sha` et montre la commande.

   | Action | Version | SHA |
   |---|---|---|
   | `actions/checkout` | v7.0.1 | `3d3c42e5aac5ba805825da76410c181273ba90b1` |
   | `actions/setup-dotnet` | v6.1.0 | `0f4a354dd5547a28c70b7853dbd95d5b67886e73` |
   | `actions/cache` | v6.1.0 | `55cc8345863c7cc4c66a329aec7e433d2d1c52a9` |
   | `actions/upload-artifact` | v7.0.2 | `cf430e030ddbb5b0abf93d22962f4752f3646cd9` |
2. **Permissions minimales** : `permissions: contents: read` en tête du fichier. Un droit de plus seulement dans le job qui en a besoin, et justifié dans le plan.
3. **Cache NuGet** : `actions/cache` sur `~/.nuget/packages`, clé construite sur l'OS, `global.json`, `Directory.Packages.props`, les `.csproj` et `dotnet-tools.json`. Pas de fichier de verrouillage NuGet : l'AppHost tire des paquets propres à la plateforme, et un verrou produit sur un poste macOS ou Windows échoue sur un runner Linux.
4. **Couverture** : tests de `tests/MiniBank.Transfers.Tests` avec `--coverage` au format Cobertura, rapport ReportGenerator (outil local, `dotnet tool restore`), résumé ajouté à `$GITHUB_STEP_SUMMARY`, rapport HTML en artefact, puis seuil par `scripts/seuil-couverture.sh`, à 70 %, en **dernière** étape.
5. **Jamais** de `continue-on-error` sur un test ou sur le seuil, jamais de `pull_request_target`, jamais de secret en clair.
6. **Nom de job stable** : `build-test`. C'est le check que le ruleset de `main` exige ; le renommer bloque toutes les PR.

## Démarche

1. Pars du squelette [modeles/ci.yml](modeles/ci.yml) et ajoute, après le build, les étapes que demande la tâche.
2. Avant d'écrire, montre le fichier complet et explique chaque `uses`, chaque droit et chaque commande.
3. Lance dans le terminal les commandes `run` qui peuvent l'être localement, dans l'ordre du workflow, et montre le résultat.
4. Si `scripts/seuil-couverture.sh` n'existe pas, crée-le : il lit le `line-rate` du paquet `MiniBank.Transfers` dans le rapport Cobertura et sort en erreur sous le seuil.
5. Ne pousse pas et ne crée pas de ruleset : propose la PR, l'humain décide.
