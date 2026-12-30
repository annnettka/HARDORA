// Demonstration values supplied for the portfolio; these are not operational support channels.
const phone = '+380977777777'
const email = 'hello@hardora.example'

export const publicContact = Object.freeze({
  phone,
  email,
  phoneHref: "tel:" + phone,
  emailHref: "mailto:" + email,
  telegram: '@hardora_support',
  telegramHref: 'https://hardora.example/social/telegram',
  instagram: 'hardora.store',
  instagramHref: 'https://hardora.example/social/instagram',
  demoNotice: 'Демонстраційні контакти для портфоліо. Не використовуються для звернень.',
})
