function base64ToArrayBuffer(base64) {
    var binaryString = window.atob(base64);
    var binaryLen = binaryString.length;
    var bytes = new Uint8Array(binaryLen);
    for (var i = 0; i < binaryLen; i++) {
        var ascii = binaryString.charCodeAt(i);
        bytes[i] = ascii;
    }
    return bytes;
}

function saveByteArray(reportName, byte, contentType) {
    var blob = new Blob([byte], { type: contentType });
    var link = document.createElement('a');
    link.href = window.URL.createObjectURL(blob);
    var fileName = reportName;
    link.download = fileName;
    link.click();
};

function generateFile(fileName, data, contentType) {
    var sampleArr = base64ToArrayBuffer(data);
    saveByteArray(fileName, sampleArr, contentType);
}


function base64ToArrayBufferLatest(base64) {
    var binaryString = window.atob(base64);
    var binaryLen = binaryString.length;
    var bytes = new Uint8Array(binaryLen);
    for (var i = 0; i < binaryLen; i++) {
        var ascii = binaryString.charCodeAt(i);
        bytes[i] = ascii;
    }
    return bytes;
}

function saveByteArrayLatest(reportName, byte, contentType) {
    var blob = new Blob([byte], { type: contentType });
    var link = document.createElement('a');
    link.href = window.URL.createObjectURL(blob);
    link.download = reportName;
    link.click();
}

function generateFileWithContent(fileName, data, contentType) {
    saveByteArrayLatest(fileName, base64ToArrayBufferLatest(data), contentType);
}

window.saveAsFile = function (fileName, byteString) {
    const blob = new Blob([byteString], { type: 'application/octet-stream' });
    const link = document.createElement('a');
    link.href = window.URL.createObjectURL(blob);
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};

function downloadFileFromStream(filename, content) {
    const data = new Uint8Array(content);
    const blob = new Blob([data], { type: 'application/octet-stream' }); // Adjust the MIME type as necessary
    const url = URL.createObjectURL(blob);

    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    URL.revokeObjectURL(url);
}