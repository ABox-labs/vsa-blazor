#!/usr/bin/env bash
# Packs the libraries into artifacts/feed, then runs a small web app that uses only these packages, and reads its page.
# Usage: tests/Packages/check.sh [version]
set -euo pipefail

# Git Bash gives a Windows path with -W. The dotnet command cannot read the /c/ form in a file.
root=$(cd "$(dirname "$0")/../.." && { pwd -W 2>/dev/null || pwd; })
version=${1:-0.0.0-check}
feed="$root/artifacts/feed"
app=$(mktemp -d)
server=
trap '[ -z "$server" ] || kill "$server" 2>/dev/null || true; wait 2>/dev/null || true; rm -rf "$app"' EXIT
fail() { echo "$1" >&2; cat "$app/log.txt" >&2; exit 1; }

rm -rf "$feed"
for project in "$root"/src/*/*.csproj; do
  dotnet pack "$project" -c Release -o "$feed" -p:Version="$version"
done

# The app runs outside the repository, so no build file of the repository applies to it.
# It has its own package folder, so a package from an earlier run is never used.
cp -r "$root"/tests/Packages/{App,Packages.csproj,apphost.json} "$app"
cd "$app"
cat > nuget.config <<XML
<configuration>
  <packageSources>
    <clear />
    <add key="blazor" value="$feed" />
    <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="blazor"><package pattern="ABox.Vsa.Blazor" /></packageSource>
    <packageSource key="nuget"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
XML
export NUGET_PACKAGES="$app/packages"
dotnet build -p:PackageVersionToCheck="$version"

url=http://127.0.0.1:5087
ASPNETCORE_URLS=$url dotnet obj/host/bin/Debug/net10.0/Packages.Host.dll > log.txt 2>&1 &
server=$!
page=$(curl -sSf --retry 30 --retry-delay 1 --retry-all-errors "$url/") || fail "The app gives no page."
[[ "$page" == *"Hello from a presenter"* ]] || fail "The page does not show its presenter: $page"
curl -sSf -o /dev/null "$url/_framework/blazor.web.js" || fail "The app does not have the script of Blazor."
echo "The package works."
