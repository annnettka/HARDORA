// One owner for a replaceable read/session. Cancellation never promises to undo a server write.
export function createRequestGate() {
  let revision = 0
  let active
  let disposed = false
  function capture() {
    const expected = revision
    return { isCurrent: () => !disposed && expected === revision }
  }
  function cancel() {
    revision++
    active?.abort()
    active = undefined
  }
  return {
    capture,
    begin() {
      cancel()
      active = new AbortController()
      return { ...capture(), signal: active.signal }
    },
    cancel,
    dispose() { cancel(); disposed = true },
  }
}
