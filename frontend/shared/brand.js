// Public portfolio identity only. Internal API names and browser-storage keys stay compatible.
export const brand = Object.freeze({ name: 'HARDORA', siteUrl: 'https://hardora.example' })
export const publicSiteUrl = String(import.meta.env?.VITE_PUBLIC_SITE_URL || brand.siteUrl).replace(/\/+$/, '')
