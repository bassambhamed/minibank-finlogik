#!/usr/bin/env bash
# Tests de MiniBank.Transfers avec couverture de lignes, rapport ReportGenerator et seuil.
# Usage : bash .github/skills/integration-tests/scripts/coverage.sh [seuil]   (0.70 par défaut)
# Code de retour : 0 si la couverture atteint le seuil, 1 sinon.
set -euo pipefail

seuil=${1:-0.70}
cd "$(dirname "$0")/../../../.."
rm -rf TestResults coverage-report

dotnet test --project tests/MiniBank.Transfers.Tests \
  --coverage --coverage-output-format cobertura --coverage-output transfers.cobertura.xml

dotnet tool restore > /dev/null
dotnet reportgenerator -reports:TestResults/transfers.cobertura.xml -targetdir:coverage-report \
  "-reporttypes:Html;MarkdownSummaryGithub" -assemblyfilters:+MiniBank.Transfers > /dev/null

taux=$(grep -o '<package line-rate="[0-9.]*"[^>]*name="MiniBank.Transfers"' TestResults/transfers.cobertura.xml \
  | sed -E 's/.*line-rate="([0-9.]*)".*/\1/')

echo "Couverture de lignes de MiniBank.Transfers : $taux (seuil $seuil)"
echo "Détail par classe : coverage-report/SummaryGithub.md ; rapport complet : coverage-report/index.html"
awk -v t="$taux" -v s="$seuil" 'BEGIN { exit !(t >= s) }' || { echo "Couverture sous le seuil." >&2; exit 1; }
