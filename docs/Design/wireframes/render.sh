#!/usr/bin/env bash
# Renders wireframe screens to Design/mocks/wf-<screen>-<surface>.png with headless Chrome.
# Usage (from the repository root): bash docs/Design/wireframes/render.sh [screen ...]
set -euo pipefail
CHROME="/c/Program Files/Google/Chrome/Application/chrome.exe"
ROOT="$(cd "$(dirname "$0")/../.." && pwd -W 2>/dev/null || pwd)"
OUT="$ROOT/Design/mocks"
ALL_SCREENS=(home naming-round cue step-in say-it summary analysis practice-hub settings chat reader roleplay item-card friends
  lumiere-panel walkthrough-1 walkthrough-2 game-find game-match game-sort game-story game-manipulate level-check daily-plan
  reading-shelf xr-hands xr-twins xr-map scn-city scn-services scn-transport onboarding consent
  xr-find-lifesize xr-inspect xr-bank-lifesize xr-move-choice xr-pet ar-place ar-investigate pc-webcam-hands)
SCREENS=("$@"); [ ${#SCREENS[@]} -eq 0 ] && SCREENS=("${ALL_SCREENS[@]}")
DEFAULT="pc tablet-l tablet-p portrait landscape headset"
# Screens shown only on some surfaces, and screens that also get AR views.
declare -A ONLY=( [xr-twins]="phone-ar tablet-ar headset" [xr-pet]="phone-ar tablet-ar headset" [xr-hands]="headset" [pc-webcam-hands]="pc" [ar-place]="phone-ar tablet-ar headset" [ar-investigate]="phone-ar tablet-ar headset" [xr-move-choice]="headset" )
declare -A EXTRA=( [xr-map]="phone-ar tablet-ar" )
# window = screen size + 90 px for the notes strip
declare -A SIZE=( [pc]=1280,890 [tablet-l]=1280,890 [tablet-p]=800,1370 [portrait]=390,934 [landscape]=844,480 [headset]=1280,810 [phone-ar]=390,934 [tablet-ar]=1280,890 )
for s in "${SCREENS[@]}"; do
  surfs="${ONLY[$s]:-$DEFAULT} ${EXTRA[$s]:-}"
  rm -f "$OUT"/wf-"$s"-*.png
  for surf in $surfs; do
    "$CHROME" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 \
      --window-size="${SIZE[$surf]}" --screenshot="$OUT/wf-$s-$surf.png" \
      "file:///$ROOT/Design/wireframes/wireframes.html?screen=$s&surface=$surf" >/dev/null 2>&1
    echo "wf-$s-$surf.png"
  done
done
