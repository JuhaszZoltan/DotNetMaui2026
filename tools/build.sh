#!/bin/sh
# A jegyzet PDF-jének elkészítése.
# használat: sh tools/build.sh
set -e
cd "$(dirname "$0")/.."
sh tools/pdf/build_collection.sh maui-notes.md \
  ".NET MAUI: WinFormsból mobilra" "Jegyzet és feladatgyűjtemény mobilalkalmazás-fejlesztéshez" ".NET MAUI: WinFormsból mobilra"
echo "kész: maui-notes.pdf"
