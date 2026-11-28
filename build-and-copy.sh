#!/usr/bin/env bash
# Builds Photino.NET and copies the library into the configured projects.
#
# Create build-and-copy.config.json (git-ignored) from build-and-copy.config.example.json:
#
#   {
#     "configuration": "Release",
#     "framework": "net11.0",
#     "libsDirectory": "Libs",
#     "targets": [
#       { "name": "MyApp", "path": "../MyApp/MyApp" }
#     ]
#   }
#
# Each target gets <target>/<libsDirectory>/Photino.NET.dll. A target that takes the library from a
# project reference needs no copy; this is for the apps that ship it as a binary.
#
# Usage: ./build-and-copy.sh [config]
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
config="${1:-$root/build-and-copy.config.json}"

[[ -f "$config" ]] || {
    echo "Config not found: $config. Copy build-and-copy.config.example.json to build-and-copy.config.json and edit it." >&2
    exit 1
}

# The config is read with python3 when it is there, and with node otherwise; neither is needed for
# the build itself.
if command -v python3 >/dev/null 2>&1; then
    read_config() {
        python3 - "$1" <<'PY'
import json, sys

# Windows Python writes CRLF, which turns the last field into "Libs\r" and makes the copy create a
# directory with an invisible character in its name.
sys.stdout.reconfigure(newline="\n")

config = json.load(open(sys.argv[1], encoding="utf-8"))
fallback = config.get("libsDirectory") or "Libs"
for target in config.get("targets") or []:
    name = target.get("name") or target["path"]
    libs = target.get("libsDirectory") or fallback
    print("\t".join([name, target["path"], libs]))
PY
    }
elif command -v node >/dev/null 2>&1; then
    read_config() {
        node -e '
const fs = require("fs");
const config = JSON.parse(fs.readFileSync(process.argv[1], "utf8"));
const fallback = config.libsDirectory || "Libs";
for (const target of config.targets || []) {
  const name = target.name || target.path;
  const libs = target.libsDirectory || fallback;
  process.stdout.write([name, target.path, libs].join("\t") + "\n");
}
' "$1"
    }
else
    echo "python3 or node is required to read $config" >&2
    exit 1
fi

read_value() {
    local value

    if command -v python3 >/dev/null 2>&1; then
        value="$(python3 -c 'import json,sys; print(json.load(open(sys.argv[1], encoding="utf-8")).get(sys.argv[2]) or "")' "$1" "$2")"
    else
        value="$(node -e 'const c=JSON.parse(require("fs").readFileSync(process.argv[1],"utf8")); process.stdout.write(c[process.argv[2]] || "")' "$1" "$2")"
    fi

    # Windows Python writes CRLF; every value goes to dotnet as a path or a configuration name.
    printf '%s' "${value%$'\r'}"
}

configuration="$(read_value "$config" configuration)"
framework="$(read_value "$config" framework)"
[[ -n "$configuration" ]] || configuration="Release"
[[ -n "$framework" ]] || framework="net11.0"

project="$root/Photino.NET/Photino.NET.csproj"
[[ -f "$project" ]] || { echo "Project not found: $project" >&2; exit 1; }

echo "Building Photino.NET ($configuration, $framework)..."
dotnet build "$project" -c "$configuration" -f "$framework" --nologo

source="$root/Photino.NET/bin/$configuration/$framework/Photino.NET.dll"
[[ -f "$source" ]] || { echo "Library not found: $source" >&2; exit 1; }

# cmp is not installed in every bash (Git Bash and MSYS2, for one), so the comparison is a hash:
# sha256sum, then the macOS shasum, then POSIX cksum.
file_hash() {
    if command -v sha256sum >/dev/null 2>&1; then sha256sum < "$1"
    elif command -v shasum >/dev/null 2>&1; then shasum -a 256 < "$1"
    else cksum < "$1"
    fi
}

while IFS=$'\t' read -r name path libs; do
    [[ -n "$name" ]] || continue

    # The last field is the one a CRLF writer can leave a CR on.
    libs="${libs%$'\r'}"

    # A target path in the config is relative to this repository, not to wherever the script was
    # started from.
    if [[ "$path" = /* ]]; then target="$path"; else target="$root/$path"; fi

    if [[ ! -d "$target" ]]; then
        echo "Skipping $name: $target does not exist" >&2
        continue
    fi

    directory="$target/$libs"
    mkdir -p "$directory"

    if [[ -f "$directory/Photino.NET.dll" ]] && [[ "$(file_hash "$source")" = "$(file_hash "$directory/Photino.NET.dll")" ]]; then
        echo "Up to date: $directory/Photino.NET.dll"
        continue
    fi

    cp -f "$source" "$directory/Photino.NET.dll"
    echo "Copied to $directory/Photino.NET.dll"
done < <(read_config "$config")

echo "Done."
