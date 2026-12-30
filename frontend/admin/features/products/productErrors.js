export function isVersionConflict(error) {
  if ([412, 428].includes(error?.status)) return true
  return error?.status === 409 && (!error.data?.code || ['stale_version', 'legacy_stale_version', 'version_required'].includes(error.data.code))
}
