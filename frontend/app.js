const FRONTEND_VERSION = '1.0.0';
const API_BASE = '/api';

const TEAM_COLORS = {
    'Трактор': '#c8102e',
    'Автомобилист': '#002d72',
    'Динамо': '#003087',
    'Авангард': '#d4a017',
    'Металлург': '#00843d',
    'Локомотив': '#cc0000',
    'НХЛ': '#000000',
    'Другое': '#555555',
};

document.getElementById('fe-version').textContent = `Фронт: v${FRONTEND_VERSION}`;

async function loadCheers() {
    try {
        const res = await fetch(`${API_BASE}/cheers`);
        const data = await res.json();
        document.getElementById('be-version').textContent = `Бэк: v${data.version}`;
        document.getElementById('instance-id').textContent = `Instance: ${data.instance_id}`;
        renderCheers(data.items);
    } catch (e) {
        document.getElementById('cheers-list').innerHTML = '<p class="error">Не удалось загрузить кричалки.</p>';
    }
}

function renderCheers(items) {
    const list = document.getElementById('cheers-list');
    if (!items || items.length === 0) {
        list.innerHTML = '<p class="empty">Пока нет кричалок</p>';
        return;
    }
    list.innerHTML = items.map(item => {
        const color = TEAM_COLORS[item.team] || '#555';
        const date = new Date(item.created_at).toLocaleString('ru-RU', {dateStyle: 'short', timeStyle: 'short'});
        return `
      <div class="cheer-card" style="border-left-color: ${color}">
        <div class="cheer-header">
          <span class="cheer-name">${esc(item.name)}</span>
          <span class="cheer-team" style="background:${color}">${esc(item.team)}</span>
          <span class="cheer-date">${date}</span>
        </div>
        <p class="cheer-message">${esc(item.message)}</p>
      </div>`;
    }).join('');
}

function esc(str) {
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

document.getElementById('cheer-form').addEventListener('submit', async (e) => {
    e.preventDefault();
    const btn = e.target.querySelector('button');
    const status = document.getElementById('form-status');
    const body = {
        name: document.getElementById('name').value,
        team: document.getElementById('team').value,
        message: document.getElementById('message').value,
    };

    btn.disabled = true;
    status.textContent = '';

    try {
        const res = await fetch(`${API_BASE}/cheers`, {
            method: 'POST',
            headers: {'Content-Type': 'application/json'},
            body: JSON.stringify(body),
        });
        if (!res.ok) throw new Error(await res.text());
        const data = await res.json();
        document.getElementById('be-version').textContent = `Бэк: v${data.version}`;
        document.getElementById('instance-id').textContent = `Instance: ${data.instance_id}`;

        status.className = 'success';
        status.textContent = 'Шайба забита';
        e.target.reset();
        await loadCheers();
    } catch (err) {
        status.className = 'error';
        status.textContent = 'Ошибка: ' + err.message;
    } finally {
        btn.disabled = false;
    }
});

loadCheers();
