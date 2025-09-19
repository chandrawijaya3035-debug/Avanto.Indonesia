// Mobile menu toggle
const btn = document.querySelector('.menu-btn');
const list = document.querySelector('#nav-list');
if (btn && list) {
  btn.addEventListener('click', () => {
    const open = list.classList.toggle('open');
    btn.setAttribute('aria-expanded', String(open));
  });
}

// Set current year in footer
document.getElementById('year').textContent = new Date().getFullYear();
