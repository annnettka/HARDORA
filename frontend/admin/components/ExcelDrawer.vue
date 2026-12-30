<script setup lang="ts">
import { useExcelTransfer } from '../features/importExport/useExcelTransfer'
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'

const emit = defineEmits<{
  (e: 'close'): void
  (e: 'imported'): void
}>()

const { exporting, importing, onlyPc, onlyPeripheral, onlyParts, busy, onDownload, onPickFile, onClose } =
  useExcelTransfer(() => emit('imported'), () => emit('close'))
const dialog = useDialogFocus(() => true, onClose)
</script>

<template>
  <div class="excel-backdrop" @click="onClose">
    <aside class="excel-drawer" ref="dialog" role="dialog" aria-modal="true" aria-label="Excel товарів" tabindex="-1" @click.stop>
      <div class="excel-header">
        <div class="excel-header-text">
          <div class="excel-kicker">Імпорт / експорт</div>
          <h2>Excel товарів</h2>
          <p>Скачування та масове оновлення товарів через таблицю.</p>
        </div>

        <button class="close-btn" aria-label="Закрити" type="button" @click="onClose" :disabled="busy">
          ✕
        </button>
      </div>

      <div class="excel-body">
        <section class="card">
          <h3>Що скачати в Excel</h3>

          <label class="check-row">
            <input type="checkbox" v-model="onlyPc" />
            <span>Тільки ПК</span>
          </label>

          <label class="check-row">
            <input type="checkbox" v-model="onlyPeripheral" />
            <span>Тільки периферія</span>
          </label>

          <label class="check-row">
            <input type="checkbox" v-model="onlyParts" />
            <span>Тільки комплектуючі</span>
          </label>

          <div class="hint">
            Якщо нічого не вибрати — скачаються всі товари.
          </div>

          <button class="main-btn" type="button" @click="onDownload" :disabled="busy">
            {{ exporting ? 'Скачування...' : 'Скачати Excel' }}
          </button>
        </section>

        <section class="card">
          <h3>Імпортувати Excel</h3>

          <label class="upload-box">
            <input
              type="file"
              accept=".xlsx,.xls"
              @change="onPickFile"
              :disabled="busy"
            />
            <span>{{ importing ? 'Імпорт...' : 'Обрати Excel файл' }}</span>
          </label>

          <div class="hint">
            Підтримуються файли Excel формату .xlsx та .xls
          </div>
        </section>
      </div>

      <div class="excel-footer">
        <button class="ghost-btn" type="button" @click="onClose" :disabled="busy">
          Закрити
        </button>
      </div>
    </aside>
  </div>
</template>

<style scoped>
.excel-backdrop {
  position: fixed;
  inset: 0;
  z-index: 3000;
  background: var(--hd-overlay);
  backdrop-filter: none;
  display: flex;
  justify-content: flex-end;
}

.excel-drawer {
  width: min(100%, 560px);
  height: 100vh;
  background:
    linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
  border-left: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  box-shadow: -24px 0 60px rgba(var(--hd-shadow-rgb), 0.090);
  display: flex;
  flex-direction: column;
  color: var(--hd-text);
  font-family: var(--hd-font);
}

.excel-header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 16px;
  padding: 24px 24px 18px;
  border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.excel-header-text {
  min-width: 0;
}

.excel-kicker {
  color: var(--hd-muted);
  font-size: 12px;
  font-weight:650;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  margin-bottom: 8px;
}

.excel-header h2 {
  margin: 0;
  color: var(--hd-text);
  font-size: 28px;
  line-height: 1.1;
  font-weight:650;
}

.excel-header p {
  margin: 10px 0 0;
  color: var(--hd-text);
  font-size: 14px;
  line-height: 1.5;
  font-weight:600;
}

.close-btn {
  width: 40px;
  height: 40px;
  flex: 0 0 40px;
  border-radius: 12px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: rgba(var(--hd-surface-rgb), 0.45);
  color: var(--hd-text);
  font-size: 16px;
  cursor: pointer;
}

.excel-body {
  flex: 1;
  overflow-y: auto;
  padding: 20px 24px;
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.card {
  border-radius: 18px;
  padding: 18px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:
    linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
}

.card h3 {
  margin: 0 0 16px;
  color: var(--hd-text);
  font-size: 17px;
  font-weight:650;
}

.check-row {
  display: flex;
  align-items: center;
  gap: 12px;
  min-height: 44px;
  color: var(--hd-text);
  font-size: 15px;
  font-weight:650;
  cursor: pointer;
}

.check-row input {
  width: 18px;
  height: 18px;
  accent-color: var(--hd-accent);
  cursor: pointer;
}

.hint {
  margin-top: 10px;
  color: var(--hd-muted);
  font-size: 13px;
  line-height: 1.45;
  font-weight:600;
}

.main-btn,
.ghost-btn {
  min-height: 46px;
  border-radius: 12px;
  padding: 0 16px;
  font-size: 14px;
  font-weight:650;
  cursor: pointer;
  transition: transform 0.18s ease, border-color 0.18s ease, opacity 0.18s ease;
}

.main-btn {
  width: 100%;
  margin-top: 16px;
  border: none;
  background: var(--hd-accent);
  color: var(--hd-on-action);
}

.ghost-btn {
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: var(--hd-surface);
  color: var(--hd-text);
}

.main-btn:hover,
.ghost-btn:hover,
.close-btn:hover {
  transform: translateY(-1px);
}

.upload-box {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 56px;
  border-radius: 14px;
  border: 1px dashed rgba(var(--hd-accent-rgb), 0.45);
  background: rgba(var(--hd-accent-rgb), 0.08);
  color: var(--hd-text);
  font-size: 14px;
  font-weight:650;
  text-align: center;
  cursor: pointer;
  padding: 14px 16px;
}

.upload-box input {
  display: none;
}

.excel-footer {
  padding: 16px 24px 22px;
  border-top: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.main-btn:disabled,
.ghost-btn:disabled,
.close-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
  transform: none;
}

.excel-body::-webkit-scrollbar {
  width: 10px;
}

.excel-body::-webkit-scrollbar-thumb {
  background: var(--hd-soft);
  border-radius: 8px;
  border: 2px solid transparent;
  background-clip: padding-box;
}

.excel-body::-webkit-scrollbar-track {
  background: transparent;
}

@media (max-width: 700px) {
  .excel-drawer {
    width: 100%;
  }

  .excel-header {
    padding: 20px 16px 16px;
  }

  .excel-body {
    padding: 16px;
  }

  .excel-footer {
    padding: 14px 16px 18px;
  }

  .excel-header h2 {
    font-size: 24px;
  }
}
</style>