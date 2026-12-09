#!/usr/bin/env python3
"""Collect the unique non-ASCII characters used in your localization files so you can build a *static*
TextMeshPro font atlas that contains only what the game really needs.

Usage:  python3 extract_chars.py strings.json strings.csv ... > characters.txt
Then in Unity: Window > TextMeshPro > Font Asset Creator > Character Set: "Characters from File" > characters.txt
Reads any UTF-8 text file; prints one line with every unique character (plus basic ASCII).
"""
import sys, string

chars = set(string.printable.strip())
for path in sys.argv[1:]:
    with open(path, encoding="utf-8") as f:
        for ch in f.read():
            if ch.isprintable() and ch not in "\r\n\t":
                chars.add(ch)
sys.stdout.write("".join(sorted(chars)) + "\n")
sys.stderr.write(f"{len(chars)} unique characters\n")
