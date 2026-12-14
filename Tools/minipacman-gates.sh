#!/usr/bin/env bash
# Mini Pacman gate ladder: red before green, one Collector day at a time.
# Close the project in the Unity Editor first (batch mode needs the lock).
#   bash Tools/minipacman-gates.sh                 # the whole ladder
#   STAGES="s5" bash Tools/minipacman-gates.sh     # one stage
# Expected: s0 0/7 (no scene yet), s1 2/7 (starter only), s2 3/7 (Mon),
# s3 4/7 (Tue), s4 5/7 (Wed), s5 7/7 (Thu). build2 must make 0.
#   STAGES="swap" bash Tools/minipacman-gates.sh   # sprite swap check (not in the default ladder)
# swap: Thursday's Collector with the Player's sprite swapped to Winter/pellet.png
# and the Ghost's to Winter/goal.png, saved in the scene. Expected 7/7; the scene
# is put back afterwards and checked against git (commit the scene first): it
# prints "!! swap FAILED" if the scene, or anything else in the demo folder,
# differs from before the run.
# Logs, test XML and the s5 screenshots go to $MP_OUT (default $TMPDIR/minipacman).
set -u
WT=$(cd "$(dirname "$0")/.." && pwd)
VER=$(awk '/m_EditorVersion:/{print $2}' "$WT/ProjectSettings/ProjectVersion.txt")
U=/Applications/Unity/Hub/Editor/$VER/Unity.app/Contents/MacOS/Unity
S=${MP_OUT:-${TMPDIR:-/tmp}/minipacman}
mkdir -p "$S"
R=$WT/Assets/Demos/MiniPacman/Recipes~
cd "$WT" || exit 9
STAGES=${STAGES:-"s0 build s1 s2 s3 s4 s5 export"}

counts() { grep -o '<test-run [^>]*' "$1" | grep -o ' \(total\|passed\|failed\)="[0-9]*"' | tr -d '\n'; echo; grep -o '<test-case [^>]*result="Failed"' "$1" | grep -o 'name="[^"]*"' | sed 's/^/   FAILED /'; }

runtests() { # label
  rm -f "$S/$1.xml"
  "$U" -batchmode -projectPath "$WT" -runTests -testPlatform EditMode -assemblyNames MiniPacman.Tests \
    -testResults "$S/$1.xml" -logFile "$S/$1.log"
  echo "== $1 exit=$? errorCS=$(grep -c 'error CS' "$S/$1.log")"
  [ -f "$S/$1.xml" ] && counts "$S/$1.xml" || echo "   no XML"
}

install() { # day folder or none
  rm -f Assets/Scripts/Collector.cs Assets/Scripts/Collector.cs.meta
  [ "$1" != none ] && cp "$R/$1/Collector.cs" Assets/Scripts/Collector.cs
  echo "== Collector: $1"
}

for st in $STAGES; do case $st in
  s0) install none; runtests s0 ;;
  reset) # delete what the builder makes; run before build for clean made counts
    rm -rf Assets/Demos/MiniPacman/Prefabs Assets/Demos/MiniPacman/Prefabs.meta Assets/Demos/MiniPacman/Tiles Assets/Demos/MiniPacman/Tiles.meta \
      Assets/Demos/MiniPacman/MiniPacman.unity Assets/Demos/MiniPacman/MiniPacman.unity.meta \
      Assets/Demos/MiniPacman/NoFriction.physicsMaterial2D Assets/Demos/MiniPacman/NoFriction.physicsMaterial2D.meta
    echo "== reset"
    ;;
  build)
    "$U" -batchmode -quit -projectPath "$WT" -executeMethod MiniPacmanBuilder.Run -logFile "$S/build1.log"
    echo "== build1 exit=$? errorCS=$(grep -c 'error CS' "$S/build1.log")"
    for v in made skipped missing; do echo "   $v $(grep -c "^MiniPacmanBuilder: $v " "$S/build1.log")"; done
    "$U" -batchmode -quit -projectPath "$WT" -executeMethod MiniPacmanBuilder.Run -logFile "$S/build2.log"
    echo "== build2 exit=$?"
    for v in made skipped missing; do echo "   $v $(grep -c "^MiniPacmanBuilder: $v " "$S/build2.log")"; done
    ;;
  s1) install none; runtests s1 ;;
  s2) install 1-Mon; runtests s2 ;;
  s3) install 2-Tue; runtests s3 ;;
  s4) install 3-Wed; runtests s4 ;;
  s5) install 4-Thu; MINIPACMAN_SHOTS="$S/shots" runtests s5; ls "$S/shots" ;;
  swap)
    install 4-Thu
    SCN=Assets/Demos/MiniPacman/MiniPacman.unity
    git diff --quiet -- "$SCN" || echo "!! swap: $SCN differs from git before the run; commit it first"
    before=$(git status --porcelain -- Assets/Demos/MiniPacman)
    cp "$SCN" "$S/scene-before-swap.unity"
    MINIPACMAN_SWAP=1 MINIPACMAN_SHOTS="$S/swapshots" runtests swap
    grep '^MiniPacmanTests: swapped' "$S/swap.log" || echo "!! swap FAILED: sprites NOT swapped"
    cp "$S/scene-before-swap.unity" "$SCN"
    install none
    after=$(git status --porcelain -- Assets/Demos/MiniPacman)
    if git diff --quiet -- "$SCN" && [ "$before" = "$after" ]; then
      echo "   scene put back: matches git, nothing else in the demo folder changed"
    else
      echo "!! swap FAILED: put-back check. git status before, then after:"
      echo "${before:-   (clean)}"; echo "${after:-   (clean)}"
    fi
    ;;
  export)
    install none
    "$U" -batchmode -quit -projectPath "$WT" -executeMethod MiniPacmanBuilder.Export -logFile "$S/export.log"
    echo "== export exit=$?"; grep '^MiniPacmanBuilder: ' "$S/export.log"; ls -la Exports/ 2>/dev/null
    ;;
esac; done
git checkout -- .vscode/settings.json 2>/dev/null # Unity's IDE package rewrites it
echo "== status"; git status --short
