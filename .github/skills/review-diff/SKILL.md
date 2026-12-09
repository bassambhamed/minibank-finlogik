---
name: review-diff
description: Relit le diff de la branche courante par rapport à main avec la check-list de l'équipe MiniBank, sans rien modifier. Commande d'équipe, à n'utiliser que sur appel explicite /review-diff.
argument-hint: <point à examiner en priorité, facultatif>
disable-model-invocation: true
---
Relis, comme un relecteur exigeant, le diff de la branche courante par rapport à `main` (`git diff main...HEAD`), ainsi que les modifications non committées. **Ne modifie aucun fichier.** Si un point à examiner suit la commande, commence par lui.

Check-list de l'équipe :

1. **Périmètre** : chaque changement sert l'issue de la branche ; tout le reste est signalé.
2. **Montants** : `decimal`, arrondi explicite.
3. **API** : minimal API dans `Endpoints/`, logique dans le service applicatif, contrat existant inchangé (aucun champ renommé ni supprimé).
4. **Erreurs** : ProblemDetails, titre en français, code HTTP adapté.
5. **Tests** : chaque comportement ajouté ou corrigé a son test, cas d'erreur compris ; les tests passent.
6. **Paquets** : aucune version dans un `.csproj`.
7. **Sécurité** : aucun secret, jeton ni mot de passe ajouté par le diff.

Réponds par un tableau à quatre colonnes : point, verdict (OK, à corriger, à discuter), fichier et ligne, explication. Termine par une ligne : « Prêt pour /ship » ou « À reprendre », avec la raison.
