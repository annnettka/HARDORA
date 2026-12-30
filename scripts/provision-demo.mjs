import { spawnSync } from 'node:child_process'

// Explicit test/demo tooling; never imported by normal API startup or either browser bundle.
export function provisionDemo(assembly, { username, password, env, cwd }) {
  if (!/^Host=127\.0\.0\.1;Port=\d+;Database=(hardora_dev|compzona_live_test);Username=[^;]+(?:;Password=[^;\r\n]+)?$/.test(env.ConnectionStrings__DefaultConnection || '') ||
    !['hardora-demo', 'compzona-live-fixture'].includes(username)) throw new Error('Refusing provisioning outside an isolated demo/test database.')
  const run = (args, input) => spawnSync('dotnet', [assembly, ...args], { env, cwd, input, encoding: 'utf8', windowsHide: true })
  const migrated = run(['--migrate'])
  if (migrated.status !== 0) throw new Error('Disposable migration failed. Review local logs; no production database was selected.')
  const bootstrap = run(['--admin', 'bootstrap', username], password + '\n')
  if (bootstrap.status === 0) return
  if (!bootstrap.stderr?.includes('An administrator already exists')) throw new Error('Explicit demo administrator bootstrap failed.')
  // A fresh random fixture credential replaces only this named synthetic account on repeat runs.
  if (run(['--admin', 'password', username], password + '\n').status !== 0) throw new Error('Synthetic administrator rotation failed.')
}
