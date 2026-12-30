import test from 'node:test'
import assert from 'node:assert/strict'
import { brand, publicSiteUrl } from '../../shared/brand.js'
import { publicContact } from '../../src/config/publicContact.js'

test('public portfolio identity has one HARDORA name and a reserved demonstration origin', () => {
  assert.equal(brand.name, 'HARDORA')
  assert.equal(new URL(publicSiteUrl).hostname, 'hardora.example')
})
test('public contacts use consistent demonstration email and social destinations', () => {
  assert.equal(publicContact.emailHref, 'mailto:' + publicContact.email)
  assert.equal(publicContact.phoneHref, 'tel:' + publicContact.phone)
  assert.match(publicContact.phone, /^\+380\d{9}$/)
  assert.equal(publicContact.email.split('@')[1], 'hardora.example')
  for (const href of [publicContact.telegramHref, publicContact.instagramHref]) assert.equal(new URL(href).hostname, 'hardora.example')
  assert.match(publicContact.demoNotice, /портфоліо/)
})
