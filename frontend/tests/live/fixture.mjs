export const apiOrigin = 'http://127.0.0.1:5259'
export const storefront = 'http://127.0.0.1:4184'
export const admin = 'http://127.0.0.1:4183/manage-editor-portal-isr/'
export const username = 'compzona-live-fixture'

export function fixtureConnection() {
  const value = process.env.COMPZONA_LIVE_POSTGRES
  const pattern = /^Host=127\.0\.0\.1;Port=(\d{1,5});Database=compzona_live_test;Username=[a-zA-Z0-9_]+(?:;Password=[^;\r\n]+)?$/
  const port = Number(value?.match(pattern)?.[1])
  if (!port || port > 65535) {
    throw new Error('Set COMPZONA_LIVE_POSTGRES to an isolated loopback database named compzona_live_test.')
  }
  return value
}
