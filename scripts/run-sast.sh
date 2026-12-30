#!/usr/bin/env bash
set -euo pipefail
image='semgrep/semgrep:1.190.0@sha256:7addb2e70ff1a67e571b3b5ace219c6148b3cb0ba533008a6e1cf5d6ef164402'
output="${RUNNER_TEMP:-/tmp}/hardora-sast"
mkdir -p "$output"
docker pull "$image"
# Download public tools before source mounting. The scanner itself has no network, token or write access to source.
run_scan() {
  docker run --rm --network none --read-only --user "$(id -u):$(id -g)" --cap-drop ALL --security-opt no-new-privileges \
    --tmpfs /tmp:rw,noexec,nosuid,size=256m --entrypoint semgrep \
    -e HOME=/tmp -e SEMGREP_SETTINGS_FILE=/tmp/settings.yml -e SEMGREP_LOG_FILE=/tmp/semgrep.log \
    -e SEMGREP_SEND_METRICS=off -e SEMGREP_ENABLE_VERSION_CHECK=0 \
    -v "$PWD:/src:ro" -v "$output:/out:rw" -w /src "$image" \
    scan --oss-only --metrics off --disable-version-check --disable-nosem --strict --error \
    --no-rewrite-rule-ids --config security/semgrep/rules.yml --json --output "/out/$1.json" "${@:2}"
}
set +e
run_scan controls security/semgrep/tests
control_status=$?
set -e
[[ "$control_status" == 1 ]]
python3 scripts/check-sast-results.py "$output/controls.json" --controls
run_scan application frontend/src frontend/admin frontend/shared scripts
python3 scripts/check-sast-results.py "$output/application.json"
