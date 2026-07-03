const spineColors = ['#8b2e2e', '#2e5c8b', '#2e8b5c', '#7a3d8b', '#8b6e2e', '#2e7a8b', '#8b4a2e', '#3d8b2e'];
const catColors = { 'Roman': '#8b2e2e', 'Bilim': '#2e5c8b', 'Tarih': '#7a5c2e', 'Felsefe': '#5c2e7a', 'Teknik': '#2e5c4a' };

let selectedId = null;

function buildHeroShelf() {
    const s = document.getElementById('heroShelf');
    if (!s) return;
    books.forEach((b, i) => {
        const w = 20 + (b.title.length % 3) * 4;
        const h = 75 + (i % 4) * 12; // Kitap boylarını metinlerin sığması için biraz uzattık
        
        // Çok uzun başlıkları cilt üzerinde kesip sonuna üç nokta koyuyoruz
        const displayTitle = b.title.length > 15 ? b.title.substring(0, 12) + '...' : b.title;
        
        s.innerHTML += `<div class="spine" style="background:${spineColors[i % spineColors.length]};width:${w}px;height:${h}px" title="${b.title}"><span>${displayTitle}</span></div>`;
    });
}

function renderBooks(list) {
    document.getElementById('booksGrid').innerHTML = list.length === 0
        ? `<div class="empty-msg" style="grid-column:1/-1">Aradığınız kitap bulunamadı.</div>`
        : list.map(b => `
    <div class="book-card">
      <div class="book-spine-top" style="background:${catColors[b.cat] || '#3d2010'}">
        <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="rgba(255,255,255,0.5)" stroke-width="1.5"><path d="M4 19.5A2.5 2.5 0 016.5 17H20"/><path d="M6.5 2H20v20H6.5A2.5 2.5 0 014 19.5v-15A2.5 2.5 0 016.5 2z"/></svg>
        <div class="book-pages"></div>
      </div>
      <div class="book-info">
        <div class="book-title">${b.title}</div>
        <div class="book-author">${b.author}</div>
        <div class="book-foot">
          <span class="badge-s ${b.stok > 0 ? 'var' : 'yok'}">${b.stok > 0 ? b.stok + ' adet' : 'Tükendi'}</span>
          <button class="btn-al" ${b.stok === 0 ? 'disabled' : ''} onclick="openModal(${b.id})">${b.stok === 0 ? 'Yok' : 'Ödünç Al'}</button>
        </div>
      </div>
    </div>`).join('');
}

function filterBooks() {
    const q = document.getElementById('searchInput').value.toLowerCase();
    const cat = document.getElementById('catFilter').value;
    renderBooks(books.filter(b => (b.title.toLowerCase().includes(q) || b.author.toLowerCase().includes(q)) && (cat === '' || b.cat === cat)));
}

function openModal(id) {
    selectedId = id;
    const b = books.find(x => x.id === id);
    document.getElementById('modalBookTitle').textContent = b.title + ' — ' + b.author;
    document.getElementById('bookIdInput').value = id;
    document.getElementById('days').value = 15;
    document.getElementById('modalWrap').classList.add('open');
}

function closeModal() {
    document.getElementById('modalWrap').classList.remove('open');
    selectedId = null;
}

buildHeroShelf();
renderBooks(books);