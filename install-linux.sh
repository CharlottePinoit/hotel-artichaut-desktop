#!/usr/bin/env bash
# Installe l'application de réception pour l'utilisateur courant, sans droits administrateur.
# Usage : ./install-linux.sh [adresse de l'API]
# Exemple : ./install-linux.sh https://api.hotel-artichaut.fr/
set -euo pipefail

APP_NAME="HotelArtichaut.Desktop"
SOURCE_DIR="$(cd "$(dirname "$0")" && pwd)"
INSTALL_DIR="$HOME/.local/share/artichaut-reception"
MENU_ENTRY="$HOME/.local/share/applications/artichaut-reception.desktop"
API_URL="${1:-http://localhost:8081/}"

# Défensif : on vérifie que l'exécutable est bien là avant de toucher au système
if [ ! -f "$SOURCE_DIR/$APP_NAME" ]; then
  echo "Erreur : $APP_NAME introuvable à côté de ce script." >&2
  exit 1
fi

# 1. Copier l'application dans le dossier de l'utilisateur
mkdir -p "$INSTALL_DIR" "$(dirname "$MENU_ENTRY")"
cp "$SOURCE_DIR/$APP_NAME" "$INSTALL_DIR/"
chmod +x "$INSTALL_DIR/$APP_NAME"

# 2. Ajouter une entrée au menu des applications, avec l'adresse de l'API de l'hôtel
cat > "$MENU_ENTRY" <<DESKTOP
[Desktop Entry]
Type=Application
Name=L'artichaut – Réception
Exec=env ARTICHAUT_API_URL=$API_URL $INSTALL_DIR/$APP_NAME
Terminal=false
Categories=Office;
DESKTOP

echo "Installé. Cherchez « L'artichaut » dans le menu des applications (API : $API_URL)."
