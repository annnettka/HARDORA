import { onMounted, onUpdated, useId } from 'vue'

// Existing subtype templates have sibling labels. Associate their native controls without
// wrapping/reflowing the established editor layout; rerun when a subtype/load changes.
export function useFieldLabels(root) {
  const prefix = useId()
  function associate() {
    root.value?.querySelectorAll('.field').forEach((field, index) => {
      const label = field.querySelector(':scope > label')
      const control = field.querySelector('input:not([type="hidden"]),select,textarea')
      if (!label || !control || label.contains(control) || control.closest('.field') !== field) return
      control.id ||= `${prefix}-field-${index}`
      label.htmlFor = control.id
    })
  }
  onMounted(associate)
  onUpdated(associate)
}
