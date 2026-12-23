#!/usr/bin/env bash
# Renders mocks v2 to docs/Design/mocks-v2/png/. Open lumiere-v2.html without parameters to browse interactively.
# Usage (from the repository root): bash docs/Design/mocks-v2/render.sh
set -euo pipefail
CHROME="/c/Program Files/Google/Chrome/Application/chrome.exe"
HERE="$(cd "$(dirname "$0")" && pwd -W 2>/dev/null || pwd)"
OUT="$HERE/png"; mkdir -p "$OUT"; rm -f "$OUT"/*.png
declare -A SIZE=( [portrait]=390,964 [landscape]=844,520 [tablet]=1280,900 [pc]=1280,900 )
shot() { # file surface query
  "$CHROME" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 --virtual-time-budget=3000 \
    --window-size="${SIZE[$2]}" --screenshot="$OUT/$1" \
    "file:///$HERE/lumiere-v2.html?embed=1&surface=$2&$3" >/dev/null 2>&1
  echo "$1"
}
for screen in naming offer panel listening; do
  for surf in portrait landscape tablet pc; do shot "v2-$screen-$surf.png" "$surf" "screen=$screen"; done
done
for pal in warm sky garden night hc; do shot "v2-naming-portrait-$pal.png" portrait "screen=naming&palette=$pal"; shot "v2-panel-portrait-$pal.png" portrait "screen=panel&palette=$pal"; done
for fx in light solid; do shot "v2-panel-portrait-$fx.png" portrait "screen=panel&effects=$fx"; shot "v2-naming-portrait-$fx.png" portrait "screen=naming&effects=$fx"; done
for d in scene center corner; do shot "v2-dock-landscape-$d.png" landscape "screen=offer&dock=$d"; done
for s in naming panel; do shot "v2-names-$s-portrait.png" portrait "screen=$s&names=1"; shot "v2-names-$s-pc.png" pc "screen=$s&names=1"; done
for f in lexend system; do shot "v2-naming-portrait-font-$f.png" portrait "screen=naming&font=$f"; done
