#!/bin/sh
# A kiadás letölthető fájljai a release mappába: a jegyzet PDF-je, az adatfájlok és a mintaprojektek egy-egy zipben.
# használat: sh tools/release.sh 0.9.1
# A két zip a legutóbbi commit data és samples mappájából készül (git archive), ezért commit után futtasd.
# A PDF hivatkozásai a v<verzió> címkére mutatnak: a kiadás után élnek.
set -e
cd "$(dirname "$0")/.."
V="$1"
if [ -z "$V" ]; then echo "használat: sh tools/release.sh <verzió, például 0.9.1>"; exit 1; fi
NOTES_REF="v$V" sh tools/build.sh
mkdir -p release
cp maui-notes.pdf "release/DotNetMauiNotes2026ByJZv$V.pdf"
git archive --format=zip -o "release/DotNetMauiFiles2026ByJZv$V.zip" HEAD data
git archive --format=zip -o "release/DotNetMauiSamples2026ByJZv$V.zip" HEAD samples
ls -l release
