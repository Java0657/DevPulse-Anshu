#!/usr/bin/env bash
# DevPulse — unified production publish (Angular + ASP.NET Core)
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
WEB="$ROOT/src/DevPulse.Web"
API="$ROOT/src/DevPulse.API"
WWWROOT="$API/wwwroot"
ANGULAR_OUT="$WEB/dist/dev-pulse.web/browser"
OUTPUT="${1:-publish}"

echo "==> Building Angular (production)..."
cd "$WEB"
if [ ! -d node_modules ]; then
  npm install
fi
npm run build -- --configuration production

if [ ! -d "$ANGULAR_OUT" ]; then
  echo "Angular build output not found at $ANGULAR_OUT" >&2
  exit 1
fi

echo "==> Copying Angular build to wwwroot..."
rm -rf "$WWWROOT"
mkdir -p "$WWWROOT"
cp -r "$ANGULAR_OUT/"* "$WWWROOT/"

echo "==> Publishing ASP.NET Core API..."
dotnet publish "$API" -c Release -o "$ROOT/$OUTPUT"

echo ""
echo "Publish complete: $ROOT/$OUTPUT"
