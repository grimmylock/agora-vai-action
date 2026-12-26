# run.sh <name> <client port>: one simulated session. Host listens on 7777; 7778 goes through lag.py.
C="$HOME/coop-sim"; HERE="$(cd "$(dirname "$0")" && pwd)"
rm -f $C/comm/*
one() { ( cd $C/$1 && COOP_DIR="$(cygpath -m "$C")/comm" COOP_ROLE=$2 COOP_PORT=$3 AUTOCHECK_PHASES=coop AUTOCHECK_ONLY=none powershell -ExecutionPolicy Bypass -File Tools/autocheck/run.ps1 ); }
one h host 7777 > $C/$1.host.txt 2>&1 & hp=$!
one c client $2 > $C/$1.client.txt 2>&1
wait $hp
mkdir -p $C/out/$1
for r in h c; do d=$(ls -d $C/$r/Tools/autocheck/_out/2* | tail -1); cp -r $d $C/out/$1/$r; cp $C/$r/Tools/autocheck/_out/unity.log $C/out/$1/$r.unity.log; done
cp $C/comm/*.log $C/out/$1/
grep -h "error CS" $C/out/$1/*.unity.log | head -5
grep -a "Console errors" $C/out/$1/{h,c}/report.md
cat $C/out/$1/client.log 2>/dev/null
