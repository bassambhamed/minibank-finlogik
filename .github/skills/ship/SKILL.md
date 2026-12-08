---
name: ship
description: Livre le travail en cours sur une issue de MiniBank (branche, commit conventionnel, push, pull request liée à l'issue). Commande d'équipe, à n'utiliser que sur appel explicite /ship.
argument-hint: <numéro de l'issue>
disable-model-invocation: true
---
Livre le travail en cours pour l'issue dont le numéro suit la commande. Sans numéro, demande-le et arrête-toi.

1. Montre l'état : branche courante, `git status --short`, fichiers modifiés par rapport à `main`. S'il n'y a rien à livrer, arrête-toi.
2. Si la branche courante est `main`, crée `<type>/<numéro>-<résumé-court>`, avec `feat`, `fix`, `test`, `ci`, `docs` ou `chore`.
3. Lance `dotnet build MiniBank.slnx`, puis `dotnet test --solution MiniBank.slnx`. Si l'un échoue, arrête-toi et montre l'erreur.
4. Propose un message de commit conventionnel en français, à l'impératif : `<type>(<portée>): <résumé>`. Attends mon accord avant de committer.
5. Pousse la branche, puis ouvre la pull request avec `gh pr create`. Corps de la PR, et rien d'autre :

   ```markdown
   ## Quoi
   <ce qui change, en deux ou trois puces>

   ## Pourquoi
   <le besoin de l'issue, en une phrase>

   ## Vérifié comment
   <commandes lancées et résultat, appels d'API ou écrans vérifiés>

   ## Points d'attention
   <ce que le relecteur doit regarder, ou « Aucun »>

   Closes #<numéro>
   ```

6. Donne l'URL de la PR. Ne fusionne jamais, ne pousse jamais sur `main`.
