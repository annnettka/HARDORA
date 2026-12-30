# Phase 5.3 — reproducible visuals and practical SAST

Status: implementation and hosted investigation in progress. No hosted success is claimed in this draft. The Phase 5.2 branch remains unmerged; this feature branch builds on that reviewed work without importing any original CompZona history. HARDORA remains private.

## Confirmed baseline

Phase 5.2 strict Windows comparisons completed twice with 7 passed, 37 failed and no skipped cases. All 37 failed pairs have equal image dimensions. Windows Server 2022/Edge 159.0.4402.55 differs from the local build 26300/Edge 159.0.4402.78; all four inspected Segoe/Arial font hashes differ. Source/styles and frozen images were unchanged. Stable pixel differences and environment drift are established; a single causal font/browser setting was not isolated. Initial artifacts remain private and unchanged.

## Canonical target selected by the owner

The owner explicitly selected the reproducible Linux/Chromium target for Phase 5.3. The existing Windows expectations remain historical references. New expectations will use a separate `hardora-canonical-v1` namespace and be reviewed side by side before inclusion.

The official Playwright 1.58.2 Noble image is pinned to `sha256:6446946a1d9fd62d9ae501312a2d76a43ee688542b21622056a372959b65d63d`, Linux/amd64. Chromium is 145.0.7632.6/revision 1208, matched to the existing lockfile; no browser/dependency upgrade is hidden in this change. Fontconfig discovers only unmodified Noto Sans and Noto Sans Symbols 2, downloaded from an exact Google Fonts commit, with original OFL 1.1 notices and file hashes in `frontend/tests/visual/environment.json`. No proprietary Windows font is redistributed or application styling changed.

The same 44 scenarios keep strict zero-pixel expectations. Comparison cannot update images. Explicit manual recording is labeled capture, not verification. Controls include DPR 1, scale 1, fixed desktop/mobile viewports, sRGB, existing fixed clock/locale/timezone, reduced motion, font readiness, image readiness, asset failures and animation state. Per-case diagnostics record actual browser/font use and metrics. New expectations, review evidence and hosted comparison outcomes are pending this investigation.

## Bounded security analysis

Semgrep CE 1.190.0 is pinned by digest `sha256:7addb2e70ff1a67e571b3b5ace219c6148b3cb0ba533008a6e1cf5d6ef164402`. Seven original local policies check dynamic code execution, dynamic DOM HTML injection, shell-command execution, spawn shell mode, disabled TLS validation, wildcard postMessage and Vue raw HTML directives. Positive/negative fixtures exercise actual JavaScript, TypeScript and Vue handling. The application scan covers frontend source/admin/shared modules and Node scripts, and fails on findings, parser errors or missing expected source paths. It is a small syntactic security policy set, not complete vulnerability/dataflow analysis or proof of absence of XSS/injection.

The scanner downloads public tool bytes before mounting source, then runs with `--network none`, read-only source/root filesystem, dropped capabilities, no application token, explicit OSS mode, metrics off, version checking off and inline suppressions disabled. Local rules only; no registry rules, login, remote source upload or paid Code Security integration. Reports remain private artifacts. Scanner/control failures are not downgraded or ignored.

Current CE no longer supports native Vue parsing. The existing locked Vue compiler parses every SFC; script blocks are staged as JS/TS with original line numbers, while raw templates remain targets for the directive policy. Malformed/external/unsupported script blocks fail preparation. Template JavaScript expressions and cross-function/component taint are outside this small policy set. One non-emitted declaration, `frontend/src/global.d.ts`, uses an import type CE cannot parse; it remains unchanged, is explicitly inventoried/validated with TypeScript, and belongs to the required frontend type gate, not runtime SAST coverage. Every staged runtime target must appear in the scanner report, and any remaining parser error still fails.

The backend adds SDK Roslyn `AnalysisModeSecurity=All` with warnings as errors and insecure/secure token-randomness controls (CA5394). Existing normal analyzer builds, backend tests, dependency audits, Gitleaks current/full history, workflow/shell validation, media/provenance/hygiene and archive tests remain. Formatting/maintainability checks remain separate from security claims. Roslyn checks compiled application code and supported .NET API patterns; this does not establish cross-service business/auth correctness or full modern C# taint coverage. An exploratory unsafe-XML fixture did not produce CA3075 on this SDK even with Security/All enabled; XML detection is not claimed. The final controls use a confirmed supported diagnostic without disabling any security rule.

Native private CodeQL remains blocked on the personal Free repository. Its honest failed capability gate and owner entitlement instructions are unchanged. This bounded free SAST provides an independent engineering gate; it does not make CodeQL operational or claim equivalent coverage.

## Verification and release status

Final exact-commit hosted outcomes, image review, actual scanner findings/coverage and changed-file inventory will replace this draft after execution. Package requires backend, frontend, security, SAST and canonical visual success. Existing delivery still accepts only successful push-to-main verification, and no delivery workflow is executed.

Remaining public-release decisions include source/media ownership and distribution approval, historical credential rotation, repository protection/reporting, review/merge approval and real staging/TLS/proxy/backup/restore verification. No paid feature, visibility change, automatic merge, production deployment or production data change is authorized by this work.
