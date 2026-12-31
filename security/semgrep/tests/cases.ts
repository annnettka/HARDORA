declare const source: string
// expect: hardora.dynamic-code
const evaluate = new Function(source)
// expect: hardora.dynamic-dom-html
document.body.outerHTML = source
document.body.textContent = source
