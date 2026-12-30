<script setup>
import { computed, nextTick, ref, watch, onScopeDispose } from 'vue'
import { useSiteChat } from '@/composables/useSiteChat'
import { useToast } from '@/composables/useToast'

const chat = useSiteChat()
const toast = useToast()
let active = true
onScopeDispose(() => { active = false })

const scroller = ref(null)

const hasMessages = computed(() => chat.messages.value.length > 0)

function formatTime(value) {
  try {
    return new Date(value).toLocaleTimeString('uk-UA', {
      hour: '2-digit',
      minute: '2-digit',
    })
  } catch {
    return ''
  }
}

async function onStartChat() {
  const result = await chat.saveProfile()
  if (!active) return

  if (!result.ok) {
    if (result.reason === 'validation') {
      toast.warning('Заповніть форму', "Вкажіть ім'я та номер телефону.")
      return
    }

    toast.error('Не вдалося відкрити чат', 'Спробуйте ще раз.')
    return
  }

  toast.success('Чат відкрито', 'Можете надсилати повідомлення.')
  await scrollToBottom()
}

async function onSend() {
  const result = await chat.sendDraftMessage()
  if (!active) return

  if (!result.ok) {
    if (result.reason === 'empty') return

    if (result.reason === 'profile') {
      toast.warning('Заповніть форму', "Спершу вкажіть ім'я та номер телефону.")
      return
    }

    toast.error('Не вдалося надіслати повідомлення', 'Спробуйте ще раз.')
    return
  }

  await scrollToBottom()
}

async function scrollToBottom() {
  await nextTick()
  if (!scroller.value) return
  scroller.value.scrollTop = scroller.value.scrollHeight
}

watch(
  () => chat.state.open,
  async (val) => {
    if (val) {
      await chat.boot()
      await scrollToBottom()
    }
  },
  { immediate: true }
)

watch(
  () => chat.state.messages.length,
  async () => {
    await scrollToBottom()
  }
)
</script>

<template>
  <div class="site-chat-root">
    <transition name="chat-panel">
      <section
        v-if="chat.isOpen.value"
        class="chat-panel"
      >
        <div class="chat-header">
          <div class="chat-title-wrap">
            <div class="chat-badge">online</div>
            <div>
              <div class="chat-title">HARDORA на зв'язку</div>
              <div class="chat-subtitle">Напишіть нам у чат</div>
            </div>
          </div>

          <button class="icon-btn" aria-label="Згорнути чат" @click="chat.closeChat()">—</button>
        </div>

        <div class="chat-body" ref="scroller">
          <template v-if="!chat.hasProfile.value">
            <div class="welcome-box">
              <div class="welcome-title">Вітаємо у чаті HARDORA</div>
              <div class="welcome-text">
                Залиште ваше ім'я та номер телефону, щоб розпочати діалог.
              </div>
            </div>

            <div class="profile-form">
              <label class="field">
                <span class="field-label">Ім’я</span>
                <input
                  v-model="chat.state.form.name"
                  type="text"
                  class="field-input"
                  placeholder="Ваше ім’я"
                />
              </label>

              <label class="field">
                <span class="field-label">Номер телефону</span>
                <input
                  v-model="chat.state.form.phone"
                  type="tel"
                  class="field-input"
                  placeholder="+380..."
                />
              </label>

              <button
                class="primary-btn"
                :disabled="chat.state.submittingProfile"
                @click="onStartChat"
              >
                {{ chat.state.submittingProfile ? 'Завантаження...' : 'Почати чат' }}
              </button>
            </div>
          </template>

          <template v-else>
            <div class="chat-user-meta">
              <div class="meta-line"><span>Ім’я:</span> {{ chat.state.user.name }}</div>
              <div class="meta-line"><span>Телефон:</span> {{ chat.state.user.phone }}</div>
            </div>

            <div class="messages">
              <div
                v-for="msg in chat.messages.value"
                :key="msg.id"
                class="message-row"
                :class="msg.role === 'user' ? 'is-user' : 'is-agent'"
              >
                <div class="message-bubble">
                  <div class="message-text">{{ msg.text }}</div>
                  <div class="message-time">{{ formatTime(msg.createdAt) }}</div>
                </div>
              </div>

              <div v-if="!hasMessages" class="empty-chat">
                Напишіть перше повідомлення 👋
              </div>
            </div>
          </template>
        </div>

        <div v-if="chat.hasProfile.value" class="chat-footer">
          <textarea
            v-model="chat.state.draft"
            class="chat-textarea"
            rows="1"
            placeholder="Напишіть повідомлення..."
            @keydown.enter.prevent="onSend"
          ></textarea>

          <button
            class="send-btn"
            :disabled="chat.state.sendingMessage"
            @click="onSend"
          >
            {{ chat.state.sendingMessage ? '...' : 'Надіслати' }}
          </button>
        </div>
      </section>
    </transition>

    <button
      class="chat-fab"
      @click="chat.toggleChat()"
      :aria-label="chat.isOpen.value ? 'Закрити чат' : 'Відкрити чат'"
    >
      <span class="chat-fab-dot"></span>
      <svg viewBox="0 0 24 24" class="chat-fab-icon" aria-hidden="true">
        <path
          d="M6 5h12a2 2 0 0 1 2 2v8a2 2 0 0 1-2 2h-7l-4.5 3v-3H6a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2Z"
          fill="currentColor"
        />
      </svg>
    </button>
  </div>
</template>

<style scoped>
.site-chat-root{
  position:fixed;
  right:18px;
  bottom:18px;
  z-index:1350;
}

.chat-fab{
  position:relative;
  width:64px;
  height:64px;
  border:none;
  border-radius:999px;
  cursor:pointer;
  background:
    radial-gradient(circle at 30% 30%, rgba(var(--hd-accent-rgb), 0.055) 0%, rgba(var(--hd-accent-rgb), 0.055) 45%, rgba(var(--hd-accent-rgb), 0.055) 100%);
  box-shadow:
    0 18px 38px rgba(var(--hd-accent-rgb), 0.12),
    0 0 0 1px rgba(var(--hd-shadow-rgb), 0.022) inset;
  color:var(--hd-text);
  display:grid;
  place-items:center;
  transition:transform .18s ease, box-shadow .18s ease;
}

.chat-fab:hover{
  transform:translateY(-2px) scale(1.02);
  box-shadow:
    0 24px 44px rgba(var(--hd-accent-rgb), 0.12),
    0 0 0 1px rgba(var(--hd-shadow-rgb), 0.028) inset;
}

.chat-fab-icon{
  width:28px;
  height:28px;
}

.chat-fab-dot{
  position:absolute;
  top:8px;
  right:8px;
  width:10px;
  height:10px;
  border-radius:999px;
  background:var(--hd-warning);
  box-shadow:0 0 0 4px rgba(var(--hd-warning-rgb), 0.12);
}

.chat-panel{
  position:absolute;
  right:0;
  bottom:78px;
  width:min(390px, calc(100vw - 24px));
  height:620px;
  display:flex;
  flex-direction:column;
  border-radius:24px;
  overflow:hidden;
  background:linear-gradient(180deg, var(--hd-surface) 0%, var(--hd-surface) 100%);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  box-shadow:
    0 30px 60px rgba(var(--hd-shadow-rgb), 0.090),
    0 0 0 1px rgba(var(--hd-shadow-rgb), 0.008) inset;
}

.chat-header{
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:12px;
  padding:16px 16px 14px;
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055) 0%, rgba(var(--hd-accent-rgb), 0.055) 100%);
  color:var(--hd-text);
}

.chat-title-wrap{
  display:flex;
  align-items:center;
  gap:12px;
  min-width:0;
}

.chat-badge{
  padding:6px 10px;
  border-radius:999px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  font-size:11px;
  line-height:1;
  text-transform:uppercase;
  font-weight:650;
  letter-spacing:.08em;
}

.chat-title{
  font-size:18px;
  font-weight:650;
  line-height:1.15;
}

.chat-subtitle{
  margin-top:3px;
  font-size:12px;
  color:var(--hd-text);
}

.icon-btn{
  width:34px;
  height:34px;
  border:none;
  border-radius:10px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  cursor:pointer;
  font-size:18px;
  transition:.18s ease;
}

.icon-btn:hover{
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.chat-body{
  flex:1;
  overflow:auto;
  padding:16px;
  background:
    radial-gradient(circle at top right, rgba(var(--hd-accent-rgb), 0.055), transparent 30%),
    radial-gradient(circle at bottom left, rgba(var(--hd-warning-rgb), 0.055), transparent 30%),
    var(--hd-surface);
}

.welcome-box{
  padding:16px;
  border-radius:18px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.welcome-title{
  color:var(--hd-text);
  font-size:17px;
  font-weight:650;
}

.welcome-text{
  margin-top:8px;
  color:var(--hd-text);
  font-size:14px;
  line-height:1.45;
}

.profile-form{
  margin-top:16px;
  display:grid;
  gap:14px;
}

.field{
  display:grid;
  gap:8px;
}

.field-label{
  color:var(--hd-text);
  font-size:14px;
  font-weight:600;
}

.field-input{
  width:100%;
  height:46px;
  border-radius:14px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:var(--hd-surface);
  color:var(--hd-text);
  padding:0 14px;
  outline:none;
  transition:.18s ease;
}

.field-input:focus{
  border-color:rgba(var(--hd-accent-rgb), 0.55);
  box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
}

.primary-btn{
  height:48px;
  border:none;
  border-radius:16px;
  cursor:pointer;
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055) 0%, rgba(var(--hd-accent-rgb), 0.055) 100%);
  color:var(--hd-text);
  font-size:15px;
  font-weight:650;
  transition:.18s ease;
}

.primary-btn:hover{
  transform:translateY(-1px);
  filter:brightness(1.05);
}

.primary-btn:disabled{
  opacity:.6;
  cursor:default;
  transform:none;
}

.chat-user-meta{
  display:grid;
  gap:6px;
  margin-bottom:16px;
  padding:12px 14px;
  border-radius:16px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.meta-line{
  color:var(--hd-text);
  font-size:13px;
}

.meta-line span{
  color:var(--hd-muted);
  font-weight:600;
}

.messages{
  display:flex;
  flex-direction:column;
  gap:12px;
}

.message-row{
  display:flex;
}

.message-row.is-user{
  justify-content:flex-end;
}

.message-row.is-agent{
  justify-content:flex-start;
}

.message-bubble{
  max-width:84%;
  padding:12px 14px;
  border-radius:18px;
  box-shadow:0 8px 18px rgba(var(--hd-shadow-rgb), 0.045);
}

.is-user .message-bubble{
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055) 0%, rgba(var(--hd-accent-rgb), 0.055) 100%);
  color:var(--hd-text);
  border-bottom-right-radius:6px;
}

.is-agent .message-bubble{
  background:var(--hd-surface);
  color:var(--hd-text);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-bottom-left-radius:6px;
}

.message-text{
  font-size:14px;
  line-height:1.45;
  white-space:pre-wrap;
  word-break:break-word;
}

.message-time{
  margin-top:6px;
  font-size:11px;
  opacity:.72;
  text-align:right;
}

.empty-chat{
  text-align:center;
  color:var(--hd-muted);
  font-size:14px;
  padding:24px 8px 8px;
}

.chat-footer{
  display:grid;
  grid-template-columns:1fr auto;
  gap:10px;
  padding:14px;
  border-top:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:var(--hd-surface);
}

.chat-textarea{
  min-height:46px;
  max-height:110px;
  resize:none;
  border-radius:14px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:var(--hd-surface);
  color:var(--hd-text);
  padding:12px 14px;
  outline:none;
  font:inherit;
  transition:.18s ease;
}

.chat-textarea:focus{
  border-color:rgba(var(--hd-accent-rgb), 0.55);
  box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
}

.send-btn{
  height:46px;
  padding:0 16px;
  border:none;
  border-radius:14px;
  cursor:pointer;
  background:var(--hd-warning);
  color:var(--hd-text);
  font-weight:650;
  transition:.18s ease;
}

.send-btn:hover{
  transform:translateY(-1px);
  filter:brightness(1.04);
}

.send-btn:disabled{
  opacity:.6;
  cursor:default;
  transform:none;
}

.chat-panel-enter-active,
.chat-panel-leave-active{
  transition:all .22s ease;
}

.chat-panel-enter-from,
.chat-panel-leave-to{
  opacity:0;
  transform:translateY(14px) scale(.98);
}

@media (max-width: 640px){
  .site-chat-root{
    right:12px;
    bottom:12px;
  }

  .chat-panel{
    width:min(100vw - 24px, 390px);
    height:min(72vh, 620px);
    bottom:74px;
  }

  .chat-fab{
    width:58px;
    height:58px;
  }
}
</style>
