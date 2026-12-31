"""Prove SDK Security/All rejects insecure token randomness and accepts the secure API."""
import os
import pathlib
import subprocess
import tempfile

with tempfile.TemporaryDirectory(prefix='hardora-roslyn-control-', dir=os.environ.get('RUNNER_TEMP')) as folder:
    root = pathlib.Path(folder)
    (root / 'Control.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework>'
                                       '<AnalysisModeSecurity>All</AnalysisModeSecurity></PropertyGroup></Project>')
    (root / 'Control.cs').write_text('using System; public class Control { public string Token() => new Random().Next().ToString(); }')
    result = subprocess.run(['dotnet', 'build', str(root / 'Control.csproj'), '-warnaserror'], capture_output=True, text=True)
    if result.returncode == 0 or 'CA5394' not in result.stdout + result.stderr:
        print(result.stdout + result.stderr)
        raise SystemExit('Roslyn Security/All did not reject insecure token randomness with CA5394.')
    (root / 'Control.cs').write_text('using System; using System.Security.Cryptography; public class Control {'
                                   'public string Token() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)); }')
    safe = subprocess.run(['dotnet', 'build', str(root / 'Control.csproj'), '-t:Rebuild', '-warnaserror'], capture_output=True, text=True)
    if safe.returncode != 0:
        print(safe.stdout + safe.stderr)
        raise SystemExit('Roslyn secure randomness negative control failed.')
    print('Roslyn Security/All controls: CA5394 rejects insecure token randomness; secure API passes.')
