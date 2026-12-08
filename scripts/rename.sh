#!/usr/bin/env bash
# Renomme la solution « Lab » après création d'un repo depuis ce template.
# Usage : ./scripts/rename.sh TaskFlow
set -euo pipefail

NEW="${1:?Usage : ./scripts/rename.sh NouveauNom (ex. TaskFlow)}"
if [[ ! "$NEW" =~ ^[A-Z][A-Za-z0-9]*$ ]]; then
  echo "Le nom doit être en PascalCase, sans espace ni point (ex. TaskFlow)." >&2
  exit 1
fi

cd "$(dirname "$0")/.."
LAYERS='Domain|Application|Infrastructure|Api|UnitTests|ArchitectureTests|IntegrationTests'

# 1. Contenu des fichiers : namespaces, références de projets, Dockerfile, CI.
git ls-files -z -- '*.cs' '*.csproj' '*.slnx' '*.json' '*.yml' '*.http' '*.md' 'Dockerfile' '**/Dockerfile' \
  | xargs -0 perl -pi -e "s/\bLab\.(${LAYERS})\b/${NEW}.\$1/g; s/\bLab\.slnx\b/${NEW}.slnx/g"

# 2. Fichiers et dossiers.
for layer in Domain Application Infrastructure Api UnitTests ArchitectureTests IntegrationTests; do
  for root in src tests; do
    dir="$root/Lab.$layer"
    if [[ -d "$dir" ]]; then
      git mv "$dir/Lab.$layer.csproj" "$dir/$NEW.$layer.csproj"
      [[ -f "$dir/Lab.$layer.http" ]] && git mv "$dir/Lab.$layer.http" "$dir/$NEW.$layer.http"
      git mv "$dir" "$root/$NEW.$layer"
    fi
  done
done
git mv Lab.slnx "$NEW.slnx"

echo "Solution renommée en $NEW. Vérifiez avec : dotnet build $NEW.slnx && dotnet test --solution $NEW.slnx"
