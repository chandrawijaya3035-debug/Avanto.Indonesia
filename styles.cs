:root {
  --bg: #0b0c10;
  --bg-elev: #111318;
  --text: #e8eaf0;
  --muted: #a7adbd;
  --brand: #5b8cff;
  --brand-press: #3d6ef5;
  --radius: 16px;
  --shadow: 0 10px 30px rgba(0,0,0,.25);
}

* { box-sizing: border-box; }
html, body { margin: 0; padding: 0; }
body {
  font: 16px/1.6 system-ui, -apple-system, Segoe UI, Roboto, sans-serif;
  color: var(--text);
  background: radial-gradient(1200px 600px at 80% -10%, #1a1f2e 0%, transparent 60%), var(--bg);
}

a { color: var(--brand); text-decoration: none; }
a:hover { text-decoration: underline; }

.skip-link {
  position: absolute; left: -9999px; top: auto; width: 1px; height: 1px; overflow: hidden;
}
.skip-link:focus { position: static; padding: .5rem; background: #000; }

.site-header {
  position: sticky; top: 0; z-index: 100;
  background: rgba(11,12,16,.7); backdrop-filter: blur(8px);
  border-bottom: 1px solid #1e2230;
}
.nav {
  max-width: 1100px; margin: 0 auto; display: flex; align-items: center; gap: 1rem;
  padding: .8rem 1rem;
}
.logo { font-weight: 700; font-size: 1.1rem; color: var(--text); }
.menu-btn {
  margin-left: auto; display: none; border: 1px solid #2b3448; background: var(--bg-elev);
  color: var(--text); padding: .5rem .75rem; border-radius: 10px;
}
.nav-list {
  list-style: none; display: flex; gap: 1rem; margin: 0 0 0 auto; padding: 0;
}
.nav-list a { padding: .5rem .75rem; border-radius: 10px; }
.nav-list .btn { background: var(--brand); color: white; box-shadow: var(--shadow); }
.nav-list .btn:hover { background: var(--brand-press); text-decoration: none; }

.hero {
  max-width: 1100px; margin: 3rem auto; padding: 2.5rem 1rem;
  display: grid; gap: 1rem;
}
.hero h1 { font-size: clamp(2rem, 5vw, 3rem); margin: 0; }
.hero p { color: var(--muted); margin: 0 0 1rem; }
.btn {
  display: inline-block; padding: .75rem 1rem; border-radius: 12px; border: none;
  background: var(--brand); color: #fff; cursor: pointer; box-shadow: var(--shadow);
}
.btn:hover { background: var(--brand-press); }

.section {
  max-width: 1100px; margin: 2rem auto; padding: 0 1rem;
}
.section h2 { margin-bottom: .5rem; }
.grid {
  display: grid; gap: 1rem; grid-template-columns: repeat(3, 1fr);
}
.card {
  background: var(--bg-elev); padding: 1rem; border-radius: var(--radius);
  border: 1px solid #1e2230; box-shadow: var(--shadow);
}
.form { display: grid; gap: .75rem; max-width: 520px; }
label { display: grid; gap: .35rem; }
input, textarea {
  width: 100%; padding: .75rem; border-radius: 12px; border: 1px solid #2b3448;
  background: #0f1117; color: var(--text);
}

.site-footer {
  border-top: 1px solid #1e2230; color: var(--muted);
  padding: 2rem 1rem; text-align: center; margin-top: 3rem;
}

/* Responsive */
@media (max-width: 900px) {
  .grid { grid-template-columns: 1fr 1fr; }
}
@media (max-width: 600px) {
  .menu-btn { display: inline-block; }
  .nav-list { display: none; flex-direction: column; background: var(--bg-elev);
              position: absolute; right: 1rem; top: 60px; padding: .75rem; border-radius: 12px; }
  .nav-list.open { display: flex; }
  .grid { grid-template-columns: 1fr; }
}
@media (prefers-color-scheme: light) {
  :root { --bg: #fbfbfe; --bg-elev: #ffffff; --text: #111; --muted: #555; }
  body { background: var(--bg); }
  .site-header { background: rgba(255,255,255,.7); }
}
