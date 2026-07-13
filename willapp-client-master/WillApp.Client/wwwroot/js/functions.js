function open(uri) {
    var link = document.createElement("a");
    link.target = "_blank";
    link.href = uri;
    link.click();
}

function download(uri, name) {
    var link = document.createElement("a");
    link.download = name;
    link.href = uri;
    link.click();
}

function openLink(uri) {
    var link = document.createElement("a");
    link.target = "_blank";
    link.href = uri;
    link.click();
}

function disableButton(button, state) {
    let btn = document.getElementById(button);
    btn.disabled = state;
}

window.scrollToOption = (container, selectedIndex) => {
    const options = container.querySelectorAll('.option-button');
    const selectedOption = options[selectedIndex];
    if (selectedOption) {
        container.scrollTop = selectedOption.offsetTop - container.offsetTop;
    }
};