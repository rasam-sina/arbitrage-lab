const el = id => document.getElementById(id);
let request = 0;

async function query(path, body, render) {
  const id = ++request;
  try {
    const response = await fetch(path, body === null ? {} : {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    const data = await response.json().catch(() => null);
    if (id !== request) return;
    if (!response.ok) throw new Error(data?.error ?? 'Check the input values.');
    el('error').textContent = '';
    render(data);
  } catch (error) {
    if (id === request) el('error').textContent = error.message;
  }
}

const asks = [[100, 4], [100.2, 6], [100.4, 8], [100.8, 10], [101, 12]];
const bids = [[101.4, 5], [101, 5], [100.8, 8], [100.2, 9], [100, 11]];

function draw(side, levels) {
  for (const [price, units] of levels) {
    const row = document.createElement('div');
    row.className = 'row level';
    row.style.setProperty('--size', units / 12 * 100 + '%');
    row.textContent = price.toFixed(2);
    const qty = document.createElement('span');
    qty.textContent = units + ' u';
    row.append(qty);
    el(side).append(row);
  }
  return levels.map(([price, units]) => ({ price, units }));
}
const book = { asks: draw('asks', asks), bids: draw('bids', bids) };
function refresh() {
  el('rate').textContent = el('fee').value + ' bps';
  const input = {
    ...book, cash: el('cash').valueAsNumber, inventory: el('units').valueAsNumber,
    feeBps: el('fee').valueAsNumber
  };
  query('/quote', input, result => {
    el('net').textContent = '$' + result.net.toFixed(2);
    el('filled').textContent = result.units;
    for (const id of ['gross', 'fees', 'cost']) el(id).textContent = result[id].toFixed(2);
    el('fills').replaceChildren(...result.fills.map(fill => {
      const match = document.createElement('span');
      match.textContent = fill.units + ' × ' + fill.buy.toFixed(2) + ' → ' + fill.sell.toFixed(2);
      return match;
    }));
    if (!result.units) el('fills').textContent = 'No executable orders';
  });
}
for (const input of document.querySelectorAll('input')) input.oninput = refresh;
el('reset').onclick = () => {
  for (const input of document.querySelectorAll('input')) input.value = input.defaultValue;
  refresh();
};
refresh();
