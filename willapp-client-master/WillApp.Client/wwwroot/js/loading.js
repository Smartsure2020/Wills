function setLoadingState(show) {
    const loadingPanel = document.getElementById('main-loading-panel');

    if (show) {
        loadingPanel.classList.remove('hide');
    }
    else {
        loadingPanel.classList.add('hide');
    }
}

function openLoadingPanel() {
    const loadingPanel = document.getElementById('main-loading-panel');
    loadingPanel.classList.remove('hide');
}

function closeLoadingPanel() {
    const loadingPanel = document.getElementById('main-loading-panel');
    loadingPanel.classList.add('hide');
}