// Synthetic positive controls. This file is never part of the application scan or executed.
// expect: hardora.dynamic-code
eval(untrustedInput)
// expect: hardora.dynamic-code
new Function(untrustedInput)
// expect: hardora.dynamic-dom-html
element.innerHTML = untrustedInput
// expect: hardora.dynamic-dom-html
element.insertAdjacentHTML('beforeend', untrustedInput)
// expect: hardora.shell-command-string
exec(untrustedInput)
// expect: hardora.spawn-shell
spawn('tool', [untrustedInput], { shell: true })
// expect: hardora.tls-verification-disabled
process.env.NODE_TLS_REJECT_UNAUTHORIZED = '0'
// expect: hardora.wildcard-postmessage
otherWindow.postMessage(privateData, '*')

// Negative controls must not produce findings.
element.innerHTML = ''
element.textContent = untrustedInput
execFile('tool', [untrustedInput])
spawn('tool', [untrustedInput], { shell: false })
otherWindow.postMessage(privateData, 'https://hardora.example')
const label = 'eval(untrustedInput)'
