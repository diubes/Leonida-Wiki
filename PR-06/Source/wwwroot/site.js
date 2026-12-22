const key = 'leonida-bookmarks';
function readSet(name) {
  try {
    const values = JSON.parse(localStorage.getItem(name) || '[]');
    if (Array.isArray(values)) return new Set(values.map(String));
  } catch {}
  return new Set();
}
let saved = readSet(key);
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
    const focus = document.activeElement?.closest('.card');
    const cards = [...page.querySelectorAll('.card')];
    cards.forEach(c => c.hidden = !saved.has(c.dataset.id));
    const remaining = cards.filter(c => !c.hidden);
    page.querySelector('.empty').hidden = remaining.length > 0;
    if (focus?.hidden) {
      const next = cards.slice(cards.indexOf(focus) + 1).find(c => !c.hidden) || remaining.at(-1);
      (next?.querySelector('.save') || page.querySelector('.empty a')).focus();
    }
  }
}
buttons.forEach(b => b.addEventListener('click', () => {
  const id = b.dataset.save;
  if (saved.has(id)) saved.delete(id); else saved.add(id);
  try { localStorage.setItem(key, JSON.stringify([...saved])); } catch {}
  renderSaved();
}));
renderSaved();
// Синхронизируем вкладки и страницы, восстановленные кнопкой «Назад».
function watchSet(name, refresh) {
  addEventListener('storage', e => { if (!e.key || e.key === name) refresh(readSet(name)); });
  addEventListener('pageshow', e => { if (e.persisted) refresh(readSet(name)); });
}
watchSet(key, values => {
  saved = values;
  renderSaved();
});
function focusTarget() {
  const target = document.getElementById(location.hash.slice(1));
  if (target?.matches('#searchbox, .guide-list .card:not([hidden])')) target.focus();
}
focusTarget();
addEventListener('hashchange', focusTarget);
document.querySelectorAll('[data-confirm]').forEach(form => form.addEventListener('submit', e => {
  if (!confirm(form.dataset.confirm)) e.preventDefault();
}));
const product = document.querySelector('#ProductId');
const price = document.querySelector('#UnitPrice');
if (product && price) {
  const update = () => { if(product.selectedOptions.length) price.value = product.selectedOptions[0].dataset.price; };
  if (!Number(price.value)) update();
  product.addEventListener('change', update);
}

// Полноэкранный просмотр с клавиатуры и жестами.
const viewer = document.querySelector('#viewer');
if (viewer) {
  const tiles = [...document.querySelectorAll('.still')];
  let index = 0;
  function showFrame(i) {
    index = (i + tiles.length) % tiles.length;
    const tile = tiles[index], img = viewer.querySelector('#frame-img');
    img.src = tile.querySelector('img').src;
    img.alt = tile.dataset.title;
    viewer.querySelector('#frame-title').textContent = tile.dataset.title;
    viewer.querySelector('#frame-number').textContent = (index + 1) + ' / ' + tiles.length;
    viewer.querySelector('#go-article').href = tile.dataset.url;
    if (!viewer.open) viewer.showModal();
    // Ссылка всегда ведёт к текущему кадру, без лишних шагов в истории.
    if (location.hash !== '#' + tile.id) history.replaceState(history.state, '', '#' + tile.id);
  }
  tiles.forEach((tile, i) => tile.addEventListener('click', () => showFrame(i)));
  viewer.querySelectorAll('[data-step]').forEach(b =>
    b.addEventListener('click', () => showFrame(index + Number(b.dataset.step))));
  viewer.querySelector('[data-close]').onclick = () => viewer.close();
  viewer.addEventListener('close', () => {
    if (viewer.open) return;
    history.replaceState(history.state, '', location.pathname + location.search);
    tiles[index].focus();
  });
  document.addEventListener('keydown', e => {
    if (!viewer.open || e.altKey || e.ctrlKey || e.metaKey) return;
    if (e.key === 'ArrowRight' || e.key === 'ArrowLeft') {
      e.preventDefault();
      showFrame(index + (e.key === 'ArrowRight' ? 1 : -1));
    }
  });
  let start;
  viewer.addEventListener('touchstart', e => {
    start = e.touches.length === 1 ? e.touches[0] : null;
  }, { passive: true });
  viewer.addEventListener('touchend', e => {
    if (!start) return;
    const dx = e.changedTouches[0].clientX - start.clientX;
    const dy = e.changedTouches[0].clientY - start.clientY;
    if (Math.abs(dx) > 60 && Math.abs(dx) > Math.abs(dy)) showFrame(index + (dx < 0 ? 1 : -1));
    start = null;
  });
  function openLinkedFrame() {
    const selected = tiles.findIndex(tile => '#' + tile.id === location.hash);
    if (selected >= 0) showFrame(selected);
  }
  openLinkedFrame();
  addEventListener('hashchange', openLinkedFrame);
  addEventListener('pageshow', () => {
    if (viewer.open && !viewer.contains(document.activeElement)) viewer.querySelector('[data-close]').focus();
  });
}

const visit = document.querySelector('[data-visit]');
if (visit) {
  const storage = 'leonida-visited', pins = [...document.querySelectorAll('[data-place]')];
  let places = readSet(storage);
  watchSet(storage, values => {
    places = values;
    syncPlaces();
  });
  function syncPlaces() {
    const count = pins.filter(pin => places.has(pin.dataset.place)).length;
    pins.forEach(pin => pin.classList.toggle('visited', places.has(pin.dataset.place)));
    const checked = places.has(visit.dataset.visit);
    visit.setAttribute('aria-pressed', String(checked));
    visit.textContent = checked ? '✓ Изучено' : 'Отметить как изученное';
    document.querySelector('#travel-bar').value = count;
    document.querySelector('#visited-total').textContent = count === pins.length ?
      'Все локации изучены!' : 'Изучено локаций: ' + count + ' из ' + pins.length;
  }
  visit.onclick = () => {
    const id = visit.dataset.visit;
    if (places.has(id)) places.delete(id); else places.add(id);
    try { localStorage.setItem(storage, JSON.stringify([...places])); } catch {}
    syncPlaces();
  };
  syncPlaces();
}
document.querySelector('[data-close-alert]')?.addEventListener('click', e =>
  e.currentTarget.closest('.basket-alert').remove());
const bar = document.querySelector('#reading');
if (bar) {
  const updateReading = () => {
    const end = document.querySelector('.detail').getBoundingClientRect().bottom + scrollY - innerHeight;
    bar.style.transform = 'scaleX(' + (end <= 0 ? 1 : Math.min(1,Math.max(0,scrollY/end))) + ')';
  };
  addEventListener('scroll', updateReading, {passive:true});
  addEventListener('resize', updateReading);
  addEventListener('load', updateReading);
  updateReading();
}
