<script setup>
import { computed, ref } from 'vue'
import ThemeToggle from '../../shared/ui/ThemeToggle.vue'

const props = defineProps({
  current: [String, Object],
  orderStats: {
    type: Object,
    default: () => ({
      all: 0,
      new: 0,
      processing: 0,
      shipped: 0,
      done: 0,
      cancelled: 0
    })
  }
})

const emit = defineEmits(['change', 'logout'])

const ordersOpen = ref(true)
const computersOpen = ref(true)
const peripheralsOpen = ref(false)
const partsOpen = ref(false)

const isOrdersActive = computed(() =>
  String(props.current || '').startsWith('orders')
)

function change(key) {
  emit('change', key)
}
</script>

<template>
  <div class="side-wrap">
    <div class="sidebar-identity"><h2 class="brand">HARDORA <small>Workspace</small></h2><button class="session-exit" type="button" @click="emit('logout')">Вийти</button><ThemeToggle /></div>

    <nav class="nav">
      <!-- Orders -->
      <section class="nav-group">
        <button
          class="group-btn"
          :class="{ active: isOrdersActive }"
          @click="ordersOpen = !ordersOpen"
        >
          <span class="group-left">
            <span class="group-title">Замовлення</span>
            <span class="dot"></span>
          </span>
          <span class="arrow">{{ ordersOpen ? '˄' : '˅' }}</span>
        </button>

        <div v-if="ordersOpen" class="sub-list">
          <button
            class="sub-btn"
            :class="{ active: current === 'orders' || current === 'orders_all' }"
            @click="change('orders_all')"
          >
            <span>Всі замовлення</span>
            <span class="count neutral">{{ orderStats.all }}</span>
          </button>

          <button
            class="sub-btn"
            :class="{ active: current === 'orders_new' }"
            @click="change('orders_new')"
          >
            <span>Нові</span>
            <span class="count green">{{ orderStats.new }}</span>
          </button>

          <button
            class="sub-btn"
            :class="{ active: current === 'orders_processing' }"
            @click="change('orders_processing')"
          >
            <span>В обробці</span>
            <span class="count green">{{ orderStats.processing }}</span>
          </button>

          <button
            class="sub-btn"
            :class="{ active: current === 'orders_shipped' }"
            @click="change('orders_shipped')"
          >
            <span>Доставляються</span>
            <span class="count green">{{ orderStats.shipped }}</span>
          </button>

          <button
            class="sub-btn"
            :class="{ active: current === 'orders_done' }"
            @click="change('orders_done')"
          >
            <span>Успішні</span>
            <span class="count neutral">{{ orderStats.done }}</span>
          </button>

          <button
            class="sub-btn"
            :class="{ active: current === 'orders_cancelled' }"
            @click="change('orders_cancelled')"
          >
            <span>Неуспішні</span>
            <span class="count neutral">{{ orderStats.cancelled }}</span>
          </button>
        </div>
      </section>

      <button
        class="single-btn"
        :class="{ active: current === 'all' }"
        @click="change('all')"
      >
        Всі товари
      </button>

      <!-- Computers -->
      <section class="nav-group">
        <button
          class="group-btn"
          :class="{ active: ['pc_all','pc_game','pc_office','pc_net','pc_mono'].includes(String(current)) }"
          @click="computersOpen = !computersOpen"
        >
          <span class="group-title">Комп’ютери</span>
          <span class="arrow">{{ computersOpen ? '˄' : '˅' }}</span>
        </button>

        <div v-if="computersOpen" class="sub-list">
          <button class="sub-btn" :class="{ active: current === 'pc_all' }" @click="change('pc_all')">Всі комп’ютери</button>
          <button class="sub-btn" :class="{ active: current === 'pc_game' }" @click="change('pc_game')">Ігрові комп’ютери</button>
          <button class="sub-btn" :class="{ active: current === 'pc_office' }" @click="change('pc_office')">Офісні комп’ютери</button>
          <button class="sub-btn" :class="{ active: current === 'pc_net' }" @click="change('pc_net')">Неттопи</button>
          <button class="sub-btn" :class="{ active: current === 'pc_mono' }" @click="change('pc_mono')">Моноблоки</button>
        </div>
      </section>

      <!-- Peripherals -->
      <section class="nav-group">
        <button
          class="group-btn"
          :class="{ active: ['peripherals','monitors','mice','keyboards','kits','headsets','speakers','webcams','network','power_filters','adapters_cables','misc'].includes(String(current)) }"
          @click="peripheralsOpen = !peripheralsOpen"
        >
          <span class="group-title">Периферія</span>
          <span class="arrow">{{ peripheralsOpen ? '˄' : '˅' }}</span>
        </button>

        <div v-if="peripheralsOpen" class="sub-list">
          <button class="sub-btn" :class="{ active: current === 'peripherals' }" @click="change('peripherals')">Вся периферія</button>
          <button class="sub-btn" :class="{ active: current === 'monitors' }" @click="change('monitors')">Монітори</button>
          <button class="sub-btn" :class="{ active: current === 'mice' }" @click="change('mice')">Миші</button>
          <button class="sub-btn" :class="{ active: current === 'keyboards' }" @click="change('keyboards')">Клавіатури</button>
          <button class="sub-btn" :class="{ active: current === 'kits' }" @click="change('kits')">Комплекти</button>
          <button class="sub-btn" :class="{ active: current === 'headsets' }" @click="change('headsets')">Гарнітури</button>
          <button class="sub-btn" :class="{ active: current === 'speakers' }" @click="change('speakers')">Акустика</button>
          <button class="sub-btn" :class="{ active: current === 'webcams' }" @click="change('webcams')">Веб-камери</button>
          <button class="sub-btn" :class="{ active: current === 'network' }" @click="change('network')">Мережеве обладнання</button>
          <button class="sub-btn" :class="{ active: current === 'power_filters' }" @click="change('power_filters')">Фільтри живлення</button>
          <button class="sub-btn" :class="{ active: current === 'adapters_cables' }" @click="change('adapters_cables')">Перехідники та кабелі</button>
          <button class="sub-btn" :class="{ active: current === 'misc' }" @click="change('misc')">Різне</button>
        </div>
      </section>

      <!-- Parts -->
      <section class="nav-group">
        <button
          class="group-btn"
          :class="{ active: ['gpus','cpus','mobos','ram','ssd','hdd','psu','cases','coolers','fans'].includes(String(current)) }"
          @click="partsOpen = !partsOpen"
        >
          <span class="group-title">Комплектуючі</span>
          <span class="arrow">{{ partsOpen ? '˄' : '˅' }}</span>
        </button>

        <div v-if="partsOpen" class="sub-list">
          <button class="sub-btn" :class="{ active: current === 'gpus' }" @click="change('gpus')">Відеокарти</button>
          <button class="sub-btn" :class="{ active: current === 'cpus' }" @click="change('cpus')">Процесори</button>
          <button class="sub-btn" :class="{ active: current === 'mobos' }" @click="change('mobos')">Материнські плати</button>
          <button class="sub-btn" :class="{ active: current === 'ram' }" @click="change('ram')">Оперативна пам'ять</button>
          <button class="sub-btn" :class="{ active: current === 'ssd' }" @click="change('ssd')">SSD накопичувачі</button>
          <button class="sub-btn" :class="{ active: current === 'hdd' }" @click="change('hdd')">Жорсткі диски</button>
          <button class="sub-btn" :class="{ active: current === 'psu' }" @click="change('psu')">Блоки живлення</button>
          <button class="sub-btn" :class="{ active: current === 'cases' }" @click="change('cases')">Корпуси</button>
          <button class="sub-btn" :class="{ active: current === 'coolers' }" @click="change('coolers')">Кулери</button>
          <button class="sub-btn" :class="{ active: current === 'fans' }" @click="change('fans')">Вентилятори</button>
        </div>
      </section>
    </nav>
  </div>
</template>

<style scoped>
.session-exit { align-self: center; padding: 8px 2px; border: 0; background: transparent; color: var(--hd-muted); font: inherit; font-size: 11px; cursor: pointer; }
.session-exit:hover { color: var(--hd-accent); text-decoration: underline; }
.side-wrap {
  padding: 12px 8px 22px;
  font-family: var(--hd-font);
}

.brand {
  margin: 4px 6px 18px;
  font-size: 18px;
  line-height: 1.2;
  font-weight:650;
  color: var(--hd-text);
}

.nav {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.nav-group {
  border: 1px solid rgba(var(--hd-accent-rgb), 0.22);
  border-radius: 18px;
  background: linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
  overflow: hidden;
}

.group-btn,
.single-btn {
  width: 100%;
  min-height: 50px;
  padding: 0 14px;
  border: none;
  background: transparent;
  color: var(--hd-text);
  text-align: left;
  cursor: pointer;
  font-size: 15px;
  font-weight:650;
  display: flex;
  align-items: center;
  justify-content: space-between;
  font-family: var(--hd-font);
}

.group-btn.active,
.single-btn.active {
  color: var(--hd-text);
  box-shadow: inset 0 0 0 1px rgba(var(--hd-accent-rgb), 0.12);
}

.single-btn {
  border-radius: 16px;
  border: 1px solid rgba(var(--hd-accent-rgb), 0.22);
  background: linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
}

.group-left {
  display: inline-flex;
  align-items: center;
  gap: 8px;
}

.group-title {
  font-weight:650;
}

.dot {
  width: 8px;
  height: 8px;
  border-radius: 999px;
  background: var(--hd-warning);
}

.arrow {
  color: var(--hd-text);
  font-size: 13px;
  font-weight:650;
}

.sub-list {
  display: flex;
  flex-direction: column;
  gap: 4px;
  padding: 6px 10px 12px;
}

.sub-btn {
  min-height: 46px;
  padding: 0 10px 0 20px;
  border: none;
  border-left: 3px solid transparent;
  background: transparent;
  color: var(--hd-text);
  cursor: pointer;
  text-align: left;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  border-radius: 14px;
  font-family: var(--hd-font);
  font-size: 14px;
  font-weight:650;
  transition: background .18s ease, border-color .18s ease;
}

.sub-btn:hover {
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.sub-btn.active {
  background: rgba(var(--hd-surface-rgb), 0.45);
  border-left-color: var(--hd-success);
  box-shadow: inset 0 0 0 1px rgba(var(--hd-accent-rgb), 0.12);
}

.count {
  min-width: 42px;
  height: 28px;
  padding: 0 10px;
  border-radius: 999px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 13px;
  font-weight:650;
}

.count.green {
  color: var(--hd-accent);
  background: var(--hd-accent-soft);
}

.count.neutral {
  color: var(--hd-text);
  background: rgba(var(--hd-surface-rgb), 0.45);
}
</style>
