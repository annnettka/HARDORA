import { computed, ref, watch } from 'vue'
import { effectivePrice, hasDiscount as discounted } from '../../../shared/productPricing.js'
import { catalogMedia } from '../../../shared/catalogProduct.js'
import { manufacturerText } from './cardDisplay.js'

export function useCardPresentation(getProduct, resolveImage, fallback, peripheral = false) {
  const failed = ref(false)
  const manufacturerValue = computed(() => manufacturerText(getProduct(), peripheral))
  const priceNow = computed(() => effectivePrice(getProduct()))
  const hasDiscount = computed(() => discounted(getProduct()))
  const imageSrc = computed(() => failed.value ? fallback : resolveImage(catalogMedia(getProduct()).main) || fallback)
  watch(() => [getProduct()?.id, catalogMedia(getProduct()).main], () => { failed.value = false })
  return { manufacturerValue, priceNow, hasDiscount, imageSrc, onImageError: () => { failed.value = true } }
}
