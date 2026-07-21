function openMenu() {
    const menu = document.querySelector('.menu');
    if (menu) {
        menu.style.display = 'flex';
        document.addEventListener('click', handleClickOutsideMenu);
    }
}

function closeMenu() {
    const menu = document.querySelector('.menu');
    if (menu) {
        menu.style.display = 'none';
        document.removeEventListener('click', handleClickOutsideMenu);
    }
}

function handleClickOutsideMenu(event) {
    const menu = document.querySelector('.menu');
    const menuToggle = document.querySelector('.ri-menu-line');
    if (menu && !menu.contains(event.target) && menuToggle && !menuToggle.contains(event.target)) {
        closeMenu();
    }
}
