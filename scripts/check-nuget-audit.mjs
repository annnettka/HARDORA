import { readFileSync } from 'node:fs'
const report = JSON.parse(readFileSync(process.argv[2], 'utf8'))
const vulnerable = report.projects.flatMap(project => project.frameworks || []).flatMap(framework => [...(framework.topLevelPackages || []), ...(framework.transitivePackages || [])]).filter(pkg => pkg.vulnerabilities?.length)
console.log(`NuGet vulnerable package entries: ${vulnerable.length}`)
if (vulnerable.length) process.exitCode = 1
