# Downloads Noto Sans TC Regular (SIL OFL 1.1) into Assets/Fonts/
$dst = Join-Path $PSScriptRoot '..\Assets\Fonts'
New-Item -ItemType Directory -Force $dst | Out-Null
Invoke-WebRequest -UseBasicParsing -Uri 'https://github.com/notofonts/noto-cjk/raw/main/Sans/SubsetOTF/TC/NotoSansTC-Regular.otf' -OutFile (Join-Path $dst 'NotoSansTC-Regular.otf')
'OK: Assets/Fonts/NotoSansTC-Regular.otf (licence: Assets/Fonts/OFL.txt)'
