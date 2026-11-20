#!/bin/bash
# Regenerate the native program: original sources (+ allowed patches) -> build/web/*.js -> compiled C# in Assets/Scripts/Gen
set -e; cd "$(dirname "$0")/.."; R=$PWD
python3 tools/web/mkweb.py | tail -1
python3 tools/web/mktestkit.py
rm -rf Assets/Scripts/Gen.tmp; mkdir -p Assets/Scripts/Gen.tmp
(cd tools/jsc && node jsc.js $R/Assets/Scripts/Gen.tmp platform=$R/build/web/platform.js game=$R/build/web/game.js testkit=$R/build/web/testkit.js)
# keep .meta files of unchanged names so Unity does not reimport needlessly
for f in Assets/Scripts/Gen/*.meta; do [ -e "$f" ] && b=$(basename "$f" .meta) && [ -e "Assets/Scripts/Gen.tmp/$b" ] && cp "$f" Assets/Scripts/Gen.tmp/; done 2>/dev/null || true
rm -rf Assets/Scripts/Gen; mv Assets/Scripts/Gen.tmp Assets/Scripts/Gen
ls Assets/Scripts/Gen | grep -v meta | wc -l; du -sh Assets/Scripts/Gen
