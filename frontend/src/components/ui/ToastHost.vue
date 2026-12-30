<script setup>
import { useToast } from '@/composables/useToast'
import { onScopeDispose } from 'vue'

const toast = useToast()
onScopeDispose(toast.clear)
</script>

<template>
  <div class="toast-host" aria-live="polite" aria-atomic="true">
    <transition-group name="toast">
      <div
        v-for="item in toast.toasts"
        :key="item.id"
        class="toast-card"
        :class="`is-${item.type}`"
      >
        <div class="toast-glow"></div>

        <div class="toast-icon">
          <span v-if="item.type === 'success'">✓</span>
          <span v-else-if="item.type === 'warning'">!</span>
          <span v-else-if="item.type === 'error'">×</span>
          <span v-else>i</span>
        </div>

        <div class="toast-content">
          <div class="toast-title">{{ item.title }}</div>
          <div v-if="item.message" class="toast-message">{{ item.message }}</div>
        </div>

        <button class="toast-close" aria-label="Закрити повідомлення" @click="toast.remove(item.id)">✕</button>
      </div>
    </transition-group>
  </div>
</template>

<style scoped>
.toast-host{
  position:fixed;
  top:92px;
  right:18px;
  z-index:1400;
  display:flex;
  flex-direction:column;
  gap:12px;
  width:min(430px, calc(100vw - 24px));
  pointer-events:none;
}

.toast-card{
  pointer-events:auto;
  position:relative;
  display:grid;
  grid-template-columns:52px minmax(0,1fr) 34px;
  align-items:center;
  gap:12px;
  min-height:82px;
  padding:14px 14px 14px 12px;
  border-radius:22px;
  overflow:hidden;

  background:
    linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  box-shadow:
    0 20px 40px rgba(var(--hd-shadow-rgb), 0.090),
    0 1px 0 rgba(var(--hd-shadow-rgb), 0.011) inset,
    0 0 0 1px rgba(var(--hd-shadow-rgb), 0.006) inset;

  backdrop-filter: none;
  -webkit-backdrop-filter: none;
}

.toast-card::before{
  content:"";
  position:absolute;
  inset:0 auto 0 0;
  width:4px;
  border-radius:22px 0 0 22px;
  opacity:.95;
}

.toast-glow{
  position:absolute;
  inset:auto -40px -50px auto;
  width:180px;
  height:120px;
  border-radius:999px;
  filter:blur(34px);
  opacity:.16;
  pointer-events:none;
}

.toast-card.is-success::before{
  background:linear-gradient(180deg, rgba(var(--hd-warning-rgb), 0.055), rgba(var(--hd-warning-rgb), 0.055));
}
.toast-card.is-warning::before{
  background:linear-gradient(180deg, rgba(var(--hd-warning-rgb), 0.055), rgba(var(--hd-warning-rgb), 0.055));
}
.toast-card.is-error::before{
  background:linear-gradient(180deg, rgba(var(--hd-danger-rgb), 0.055), rgba(var(--hd-danger-rgb), 0.055));
}
.toast-card.is-info::before{
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
}

.toast-card.is-success .toast-glow{
  background:radial-gradient(circle, rgba(var(--hd-warning-rgb), 0.055) 0%, rgba(var(--hd-warning-rgb), 0) 70%);
}
.toast-card.is-warning .toast-glow{
  background:radial-gradient(circle, rgba(var(--hd-warning-rgb), 0.055) 0%, rgba(var(--hd-warning-rgb), 0) 70%);
}
.toast-card.is-error .toast-glow{
  background:radial-gradient(circle, rgba(var(--hd-danger-rgb), 0.055) 0%, rgba(var(--hd-danger-rgb), 0) 70%);
}
.toast-card.is-info .toast-glow{
  background:radial-gradient(circle, rgba(var(--hd-accent-rgb), 0.055) 0%, rgba(var(--hd-accent-rgb), 0) 70%);
}

.toast-icon{
  position:relative;
  z-index:1;
  width:42px;
  height:42px;
  border-radius:999px;
  display:grid;
  place-items:center;
  font-size:18px;
  font-weight:650;
  color:var(--hd-text);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:rgba(var(--hd-surface-rgb), 0.45);
  box-shadow:
    0 6px 16px rgba(var(--hd-shadow-rgb), 0.050),
    0 1px 0 rgba(var(--hd-shadow-rgb), 0.014) inset;
}

.toast-card.is-success .toast-icon{
  color:var(--hd-text);
  background:linear-gradient(180deg, rgba(var(--hd-warning-rgb), 0.055), rgba(var(--hd-warning-rgb), 0.055));
  border-color:rgba(var(--hd-warning-rgb), 0.35);
}
.toast-card.is-warning .toast-icon{
  color:var(--hd-text);
  background:linear-gradient(180deg, rgba(var(--hd-warning-rgb), 0.055), rgba(var(--hd-warning-rgb), 0.055));
  border-color:rgba(var(--hd-warning-rgb), 0.32);
}
.toast-card.is-error .toast-icon{
  background:linear-gradient(180deg, rgba(var(--hd-danger-rgb), 0.055), rgba(var(--hd-danger-rgb), 0.055));
  border-color:rgba(var(--hd-danger-rgb), 0.34);
}
.toast-card.is-info .toast-icon{
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  border-color:rgba(var(--hd-accent-rgb), 0.38);
}

.toast-content{
  position:relative;
  z-index:1;
  min-width:0;
}

.toast-title{
  color:var(--hd-text);
  font-size:16px;
  font-weight:850;
  line-height:1.24;
  letter-spacing:-0.01em;
  word-break:break-word;
}

.toast-message{
  margin-top:5px;
  color:var(--hd-text);
  font-size:13px;
  line-height:1.45;
  word-break:break-word;
}

.toast-close{
  position:relative;
  z-index:1;
  width:30px;
  height:30px;
  border:none;
  border-radius:10px;
  background:transparent;
  color:var(--hd-muted);
  cursor:pointer;
  font-size:13px;
  transition:.18s ease;
}

.toast-close:hover{
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
}

.toast-enter-active,
.toast-leave-active{
  transition:
    transform .24s ease,
    opacity .24s ease,
    filter .24s ease;
}

.toast-enter-from{
  opacity:0;
  transform:translateX(24px) scale(.985);
  filter:blur(4px);
}

.toast-leave-to{
  opacity:0;
  transform:translateX(18px) scale(.985);
  filter:blur(3px);
}

.toast-move{
  transition:transform .24s ease;
}

@media (max-width: 760px){
  .toast-host{
    top:78px;
    right:12px;
    left:12px;
    width:auto;
    gap:10px;
  }

  .toast-card{
    grid-template-columns:46px minmax(0,1fr) 30px;
    min-height:76px;
    padding:12px 12px 12px 10px;
    border-radius:20px;
  }

  .toast-card::before{
    border-radius:20px 0 0 20px;
  }

  .toast-icon{
    width:38px;
    height:38px;
    font-size:17px;
  }

  .toast-title{
    font-size:15px;
    line-height:1.25;
  }

  .toast-message{
    font-size:12.5px;
    line-height:1.4;
  }

  .toast-close{
    width:28px;
    height:28px;
    font-size:12px;
  }
}

@media (max-width: 480px){
  .toast-host{
    top:72px;
    right:10px;
    left:10px;
    gap:9px;
  }

  .toast-card{
    grid-template-columns:42px minmax(0,1fr) 28px;
    gap:10px;
    min-height:70px;
    padding:10px 10px 10px 9px;
    border-radius:18px;
  }

  .toast-card::before{
    width:3px;
    border-radius:18px 0 0 18px;
  }

  .toast-icon{
    width:34px;
    height:34px;
    font-size:15px;
  }

  .toast-title{
    font-size:14px;
  }

  .toast-message{
    margin-top:4px;
    font-size:12px;
  }

  .toast-close{
    width:26px;
    height:26px;
    border-radius:8px;
  }

  .toast-glow{
    width:130px;
    height:90px;
    filter:blur(28px);
  }
}
</style>
