import { createApp, h, ref } from 'vue'
import EditorDrawer from '../../admin/components/EditorDrawer.vue'
import PartsDrawer from '../../admin/components/PartsDrawer.vue'
import PeripheralsDrawer from '../../admin/components/PeripheralsDrawer.vue'
import OrderDrawer from '../../admin/components/OrderDrawer.vue'
import '../../admin/styles.css'
import '../../shared/theme.css'

// Test-only Vite entry; production SPAs do not import this module or gain a test route.
const family = new URLSearchParams(location.search).get('family') || 'pc'
const component = { pc: EditorDrawer, part: PartsDrawer, peripheral: PeripheralsDrawer, order: OrderDrawer }[family]
createApp({
  setup() {
    const id = ref('42'), saved = ref(0), open = ref(true)
    return () => h('div', [
      h('nav', { style: 'position:fixed;z-index:2147483647;top:0;left:0;background:white;color:black' }, [
        h('button', { onClick: () => { id.value = '43'; open.value = true } }, 'Switch to 43'),
        h('button', { onClick: () => { open.value = false } }, 'Unmount editor'),
        h('output', { id: 'saved' }, String(saved.value)),
      ]),
      open.value && h(component, { id: id.value, onClose: () => { open.value = false }, onSaved: () => saved.value++ }),
    ])
  },
}).mount('#app')
