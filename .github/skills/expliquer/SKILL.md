---
name: expliquer
description: Explique un code de MiniBank (classe, méthode ou fichier), avec ses cas particuliers et les fichiers qui le justifient, sans rien modifier. Commande d'équipe, à n'utiliser que sur appel explicite /expliquer.
argument-hint: <classe, méthode ou fichier à expliquer>
disable-model-invocation: true
---
Explique le code désigné après la commande : une classe, une méthode ou un fichier de MiniBank. Sans cible, demande-la et arrête-toi.

1. Lis le code visé, puis ce qu'il appelle directement.
2. Explique ce qu'il fait, ses cas particuliers et ses valeurs limites.
3. Pour chaque affirmation, cite le fichier et le membre qui la justifient.
4. Si le code ne permet pas de répondre, dis-le au lieu de supposer.

**Ne modifie aucun fichier.**
