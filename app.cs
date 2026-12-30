let selected = null;

function renderCards() {
  const el = document.getElementById("cards");
  el.innerHTML = PLATFORMS.map(p => `
    <div class="card ${selected === p.name ? "active" : ""}" style="--c:${p.color}" data-name="${p.name}">
      <b>${p.name}</b>
      <div class="big">${p.users} Mrd.</div>
      <span class="${p.growth >= 0 ? "up" : "down"}">${p.growth >= 0 ? "▲" : "▼"} ${Math.abs(p.growth)} % / Jahr</span>
    </div>`).join("");
  el.querySelectorAll(".card").forEach(c => c.onclick = () => {
    selected = selected === c.dataset.name ? null : c.dataset.name;
    render();
  });
}

function renderBars(id, key) {
  const max = Math.max(...PLATFORMS.map(p => p[key]));
  document.getElementById(id).innerHTML = [...PLATFORMS].sort((a, b) => b[key] - a[key]).map(p => `
    <div class="row ${selected && selected !== p.name ? "dim" : ""}">
      <span>${p.name}</span>
      <div class="track"><div class="fill" style="width:${p[key] / max * 100}%;background:${p.color}"></div></div>
      <span>${p[key]}</span>
    </div>`).join("");
}

function renderLine() {
  const W = 800, H = 320, m = { l: 40, r: 20, t: 20, b: 30 };
  const max = Math.ceil(Math.max(...PLATFORMS.flatMap(p => p.growthSeries)));
  const x = i => m.l + i * (W - m.l - m.r) / (YEARS.length - 1);
  const y = v => H - m.b - v / max * (H - m.t - m.b);
  let svg = `<svg viewBox="0 0 ${W} ${H}">`;
  for (let v = 0; v <= max; v++) {
    svg += `<line x1="${m.l}" x2="${W - m.r}" y1="${y(v)}" y2="${y(v)}" stroke="#334155"/>` +
           `<text x="${m.l - 8}" y="${y(v) + 4}" fill="#94a3b8" font-size="12" text-anchor="end">${v}</text>`;
  }
  YEARS.forEach((yr, i) => svg += `<text x="${x(i)}" y="${H - 8}" fill="#94a3b8" font-size="12" text-anchor="middle">${yr}</text>`);
  PLATFORMS.forEach(p => {
    const pts = p.growthSeries.map((v, i) => `${x(i)},${y(v)}`).join(" ");
    const dim = selected && selected !== p.name ? "dim" : "";
    svg += `<g class="${dim}"><polyline points="${pts}" fill="none" stroke="${p.color}" stroke-width="3"/>` +
      p.growthSeries.map((v, i) => `<circle cx="${x(i)}" cy="${y(v)}" r="4" fill="${p.color}"><title>${p.name} ${YEARS[i]}: ${v} Mrd.</title></circle>`).join("") + `</g>`;
  });
  document.getElementById("line").innerHTML = svg + "</svg>";
  document.getElementById("legend").innerHTML = PLATFORMS.map(p => `<span><i style="background:${p.color}"></i>${p.name}</span>`).join("");
}

function render() {
  renderCards();
  renderBars("users", "users");
  renderBars("engagement", "engagement");
  renderLine();
}
render();