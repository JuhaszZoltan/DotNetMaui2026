#!/bin/sh
# A kiadás letölthető fájljai a release mappába: a jegyzet PDF-je és a feladatok adatfájljai egy zipben.
# használat: sh tools/release.sh 0.9.0
# A zip a legutóbbi commit data mappájából készül (git archive), ezért commit után futtasd.
set -e
cd "$(dirname "$0")/.."
V="$1"
if [ -z "$V" ]; then echo "használat: sh tools/release.sh <verzió, például 0.9.0>"; exit 1; fi
sh tools/build.sh
mkdir -p release
cp maui-notes.pdf "release/DotNetMauiNotes2026ByJZv$V.pdf"
git archive --format=zip -o "release/DotNetMauiFiles2026ByJZv$V.zip" HEAD data
ls -l release
