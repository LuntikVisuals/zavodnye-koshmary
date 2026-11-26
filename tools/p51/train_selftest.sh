#!/bin/sh
# Self-test of the training pipeline on BOT matches (no humans needed): record → train → (optional) balance check.
# usage: tools/p51/train_selftest.sh [rounds] [checkRounds]
cd "$(dirname "$0")/../.." || exit 1
N=${1:-10}; CH=${2:-0}; T=$(mktemp -d)
ROLE=s SEED=7 node tools/p51/sim.js tools/p51/rec_test.js "$N" "$T/s.json" || exit 1
ROLE=k SEED=7 node tools/p51/sim.js tools/p51/rec_test.js "$N" "$T/k.json" || exit 1
node tools/p51/train.js "$T/s.json" "$T/k.json" --min 5 --out "$T/out" $( [ "$CH" -gt 0 ] && echo --check "$CH" ) || exit 1
echo "self-test output: $T/out"
