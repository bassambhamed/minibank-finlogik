---
applyTo: "src/MiniBank.Web*/**"
---
# Frontend

- `src/MiniBank.Web.Legacy` : AngularJS 1.8, servi en fichiers statiques par le service web ; ni framework, ni étape de build JavaScript ajoutés.
- Les appels d'API passent par des chemins relatifs `/api/...`, servis par le Gateway.
- Textes de l'interface en français ; chaque montant est affiché avec sa devise.
- Ne pas modifier les contrats d'API pour arranger l'affichage : adapter la vue.
