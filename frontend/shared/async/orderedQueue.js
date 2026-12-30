// One owner serializes cart reads and writes; a rejected operation cannot poison later work.
export function createOrderedQueue() {
  let tail = Promise.resolve()
  function enqueue(action) {
    const result = tail.then(action)
    tail = result.catch(() => { })
    return result
  }
  return { enqueue, whenIdle: () => tail }
}
