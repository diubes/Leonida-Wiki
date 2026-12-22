const key = 'leonida-bookmarks';
let saved = new Set();
try { saved = new Set(JSON.parse(localStorage.getItem(key) || '[]')); } catch {}
const buttons = document.querySelectorAll('[data-save]');
function renderSaved() {
  buttons.forEach(b => {
    const on = saved.has(b.dataset.save);
    b.setAttribute('aria-pressed', String(on));
    b.title = on ? 'Удалить из закладок' : 'В закладки';
    const label = b.querySelector('span');
    if (label) label.textContent = on ? 'В закладках' : 'В закладки';
  });
  const page = document.querySelector('[data-saved=yes]');
  if (page) {
    page.querySelectorAll('.card').forEach(c => c.hidden = !saved.has(c.dataset.id));
    page.querySelector('.empty').hidden = !!page.querySelector('.card:not([hidden])');
  }
}
buttons.forEach(b => b.addEventListener('click', () => {
  const id = b.dataset.save;
  if (saved.has(id)) saved.delete(id); else saved.add(id);
  try { localStorage.setItem(key, JSON.stringify([...saved])); } catch {}
  renderSaved();
}));
renderSaved();
if (location.hash === '#searchbox') document.getElementById('searchbox')?.focus();
document.querySelectorAll('[data-confirm]').forEach(form => form.addEventListener('submit', e => {
  if (!confirm(form.dataset.confirm)) e.preventDefault();
}));
