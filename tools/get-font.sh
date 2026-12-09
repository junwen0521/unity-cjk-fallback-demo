#!/usr/bin/env sh
# Downloads Noto Sans TC Regular (SIL OFL 1.1) into Assets/Fonts/
set -e
cd "$(dirname "$0")/.."
mkdir -p Assets/Fonts
curl -fL -o Assets/Fonts/NotoSansTC-Regular.otf https://github.com/notofonts/noto-cjk/raw/main/Sans/SubsetOTF/TC/NotoSansTC-Regular.otf
echo "OK: Assets/Fonts/NotoSansTC-Regular.otf (licence: Assets/Fonts/OFL.txt)"
