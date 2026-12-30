#!/usr/bin/env bash
# Install outside writable release directories, owned by root. SSH forced-command entrypoint.
# Requires narrowly scoped sudo rules for this service only; see the deployment runbook.
set -euo pipefail
read -r environment revision extra <<< "${SSH_ORIGINAL_COMMAND:-}"
[[ "$environment" =~ ^(staging|production)$ && "$revision" =~ ^[a-f0-9]{40}$ && -z "${extra:-}" ]] || exit 64
base=/srv/hardora
release="$base/releases/$revision"
[[ ! -e "$release" ]] || { echo 'Release is immutable and already exists.' >&2; exit 65; }
mkdir -p "$base/incoming" "$base/releases"
archive=$(mktemp "$base/incoming/release.XXXXXX.tgz")
trap 'rm -f "$archive"' EXIT
head -c 536870913 > "$archive"
[[ "$(stat -c %s "$archive")" -le 536870912 ]] || exit 68
# Install this validator root-owned beside this script; it checks all metadata before extraction.
python3 /usr/local/lib/hardora/validate-release.py "$archive" "$revision"
mkdir "$release"
tar --no-same-owner -xzf "$archive" -C "$release"
(cd "$release" && sha256sum --check SHA256SUMS)
[[ "$(cat "$release/REVISION")" == "$revision" ]] || exit 66
# Operator must have rehearsed/backed up/applied migrations in a separate approved step.
# Secrets are provided by the trusted operator's environment, never in the archive.
set -a
source /etc/hardora/runtime.env
set +a
dotnet "$release/api/CompZona.Api.dll" --check-migrations
mkdir -p "$release/api/wwwroot"
ln -s /var/lib/hardora/uploads "$release/api/wwwroot/uploads"
previous=$(readlink "$base/current" || true)
ln -s "$release" "$base/current.next"
mv -Tf "$base/current.next" "$base/current"
sudo -n systemctl restart hardora-api
if ! curl --fail --silent --show-error --retry 10 --retry-connrefused --retry-delay 2 http://127.0.0.1:5249/health >/dev/null; then
  echo "Health check failed. Previous release: $previous. Operator recovery required; no schema downgrade was attempted." >&2
  exit 67
fi
echo "Activated $revision in $environment. Perform public HTTPS and authenticated smoke tests."
