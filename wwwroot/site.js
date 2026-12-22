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
  }
  tiles.forEach((tile, i) => tile.addEventListener('click', () => showFrame(i)));
  viewer.querySelectorAll('[data-step]').forEach(b =>
    b.addEventListener('click', () => showFrame(index + Number(b.dataset.step))));
  viewer.querySelector('[data-close]').onclick = () => viewer.close();
  document.addEventListener('keydown', e => {
    if (!viewer.open) return;
    if (e.key === 'ArrowRight') showFrame(index + 1);
    if (e.key === 'ArrowLeft') showFrame(index - 1);
  });
  let start;
  viewer.addEventListener('touchstart', e => start = e.touches[0].clientX, { passive:true });
  viewer.addEventListener('touchend', e => {
    const delta = e.changedTouches[0].clientX - start;
    if (Math.abs(delta) > 60) showFrame(index + (delta < 0 ? 1 : -1));
  });
  const selected = tiles.findIndex(tile => '#' + tile.id === location.hash);
  if (selected >= 0) showFrame(selected);
}

const visit = document.querySelector('[data-visit]');
if (visit) {
  const storage = 'leonida-visited', pins = [...document.querySelectorAll('[data-place]')];
  let places = new Set();
  try { places = new Set(JSON.parse(localStorage.getItem(storage) || '[]')); } catch {}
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
