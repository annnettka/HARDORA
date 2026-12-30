// Scroll locks are leases: closing one overlay must not release another overlay's lock.
const owners = new WeakMap()
export function lockScrolling(element) {
  let state = owners.get(element)
  if (!state) {
    state = { count: 0, previous: element.style.overflow }
    owners.set(element, state)
    element.style.overflow = 'hidden'
  }
  state.count++
  let released = false
  return () => {
    if (released) return
    released = true
    if (--state.count === 0) { element.style.overflow = state.previous; owners.delete(element) }
  }
}

const styles = new WeakMap()
export function leaseStyle(element, property, value) {
  let leases = styles.get(element)
  if (!leases) { leases = new Map(); styles.set(element, leases) }
  let state = leases.get(property)
  if (!state) { state = { count: 0, previous: element.style[property] }; leases.set(property, state); element.style[property] = value }
  state.count++
  let released = false
  return () => {
    if (released) return
    released = true
    if (--state.count === 0) { element.style[property] = state.previous; leases.delete(property) }
    if (!leases.size) styles.delete(element)
  }
}
