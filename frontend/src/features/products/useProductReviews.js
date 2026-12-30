import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'

export const reviewColumns = width => width <= 760 ? 1 : width <= 1100 ? 2 : 3
export const reviewStars = rating => Array.from({ length: 5 }, (_, index) => index < rating)
export const isLongReview = text => String(text || '').length > 180
export function previewReview(text, expanded = false) {
  const value = String(text || '')
  return expanded || value.length <= 180 ? value : value.slice(0, 180).trim() + '...'
}
const emptyReview = () => ({ name: '', city: '', product: '', rating: 5, text: '', photos: [] })

// Existing static reviews and temporary local acknowledgement; this never submits a review API request.
export function useProductReviews(reviews) {
  const expandedReviews = ref({}), reviewsIndex = ref(0), width = ref(window.innerWidth)
  const reviewFormOpen = ref(false), reviewSent = ref(false), reviewForm = ref(emptyReview())
  let acknowledgement
  const cardsPerView = computed(() => reviewColumns(width.value))
  const reviewPageCount = computed(() => Math.max(1, Math.ceil(reviews.length / cardsPerView.value)))
  const reviewTrackStyle = computed(() => ({ transform: `translateX(-${(100 / cardsPerView.value) * reviewsIndex.value}%)` }))
  const prevReviews = () => { reviewsIndex.value = Math.max(0, reviewsIndex.value - 1) }
  const nextReviews = () => { reviewsIndex.value = Math.min(reviewPageCount.value - 1, reviewsIndex.value + 1) }
  const toggleReview = id => { expandedReviews.value[id] = !expandedReviews.value[id] }
  const reviewPreviewText = item => previewReview(item.text, expandedReviews.value[item.id])
  function revokePhotos() { for (const item of reviewForm.value.photos) URL.revokeObjectURL(item.url) }
  function resetReviewForm() {
    clearTimeout(acknowledgement)
    reviewSent.value = false
    revokePhotos()
    reviewForm.value = emptyReview()
  }
  function onReviewPhotosChange(event) {
    const files = Array.from(event.target.files || []).filter(file => file.type.startsWith('image/'))
    const available = Math.max(0, 4 - reviewForm.value.photos.length)
    for (const file of files.slice(0, available)) reviewForm.value.photos.push({ file, url: URL.createObjectURL(file), name: file.name })
    event.target.value = ''
  }
  function removeReviewPhoto(index) {
    const photo = reviewForm.value.photos[index]
    if (photo) URL.revokeObjectURL(photo.url)
    reviewForm.value.photos.splice(index, 1)
  }
  function submitReview() {
    clearTimeout(acknowledgement)
    reviewSent.value = true
    acknowledgement = setTimeout(() => { reviewFormOpen.value = false; resetReviewForm() }, 1800)
  }
  const resize = () => { width.value = window.innerWidth }
  watch(cardsPerView, () => { reviewsIndex.value = Math.min(reviewsIndex.value, reviewPageCount.value - 1) })
  onMounted(() => window.addEventListener('resize', resize))
  onBeforeUnmount(() => { window.removeEventListener('resize', resize); clearTimeout(acknowledgement); revokePhotos() })
  return {
    reviews, expandedReviews, reviewsIndex, reviewPageCount, reviewTrackStyle, reviewFormOpen, reviewSent, reviewForm,
    onReviewPhotosChange, removeReviewPhoto, resetReviewForm, reviewStars, isLongReview, toggleReview, reviewPreviewText, prevReviews, nextReviews, submitReview
  }
}
