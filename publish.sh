#!/usr/bin/env bash
# Fabrique l'application de réception pour Linux et Windows.
# Résultat : un seul exécutable par système, qui fonctionne sans .NET installé sur le poste.
set -euo pipefail

PROJECT="HotelArtichaut.Desktop/HotelArtichaut.Desktop.csproj"
OUTPUT="publish"

for RUNTIME in linux-x64 win-x64; do
  echo "=== Publication pour $RUNTIME ==="
  dotnet publish "$PROJECT" \
    --configuration Release \
    --runtime "$RUNTIME" \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    --output "$OUTPUT/$RUNTIME"
done

# Le script d'installation Linux est livré à côté de l'exécutable Linux
cp install-linux.sh "$OUTPUT/linux-x64/"

echo "Terminé : voir le dossier $OUTPUT/"
