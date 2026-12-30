* { box-sizing: border-box; }
body { margin: 0; font-family: system-ui, sans-serif; background: #0f172a; color: #e2e8f0; }
header { padding: 2rem; text-align: center; }
header h1 { margin: 0 0 .25rem; }
header p { margin: 0; color: #94a3b8; }
main { display: grid; grid-template-columns: repeat(auto-fit, minmax(340px, 1fr)); gap: 1rem; padding: 1rem 2rem 2rem; max-width: 1200px; margin: auto; }
.cards { grid-column: 1 / -1; display: grid; grid-template-columns: repeat(auto-fit, minmax(160px, 1fr)); gap: 1rem; }
.card { background: #1e293b; border-radius: 12px; padding: 1rem; border-top: 4px solid var(--c); cursor: pointer; transition: transform .15s; }
.card:hover, .card.active { transform: translateY(-3px); }
.card.active { outline: 2px solid var(--c); }
.card b { font-size: 1.1rem; }
.card .big { font-size: 1.6rem; margin: .4rem 0; }
.up { color: #4ade80; } .down { color: #f87171; }
.panel { background: #1e293b; border-radius: 12px; padding: 1rem 1.25rem; }
.panel.wide { grid-column: 1 / -1; }
.panel h2 { margin-top: 0; font-size: 1.1rem; }
.row { display: grid; grid-template-columns: 90px 1fr 50px; align-items: center; gap: .5rem; margin: .5rem 0; font-size: .9rem; }
.track { background: #334155; border-radius: 6px; height: 18px; overflow: hidden; }
.fill { height: 100%; border-radius: 6px; transition: width .6s; }
.row.dim { opacity: .3; }
svg { width: 100%; height: auto; }
svg .dim { opacity: .15; }
.legend { display: flex; flex-wrap: wrap; gap: 1rem; margin-top: .5rem; font-size: .85rem; }
.legend i { display: inline-block; width: 12px; height: 12px; border-radius: 3px; margin-right: 4px; }