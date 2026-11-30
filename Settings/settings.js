// window.chrome.webview.postMessage("JS ready");

sendToCS("JS ready");

const PROWSER_VERSION_MAJOR = 0;
const PROWSER_VERSION_MINOR = 0;
const PROWSER_VERSION_DATE = "00.00.0000";
const version = document.getElementById("PROWSER_VERSION")
version.textContent = `v${PROWSER_VERSION_MAJOR}.${PROWSER_VERSION_MINOR}-${PROWSER_VERSION_DATE}`;

const themeSelector = document.getElementById("themeSelector");
const importedTheme = document.getElementById("imported-theme");

let stylesCount = 0;

function sendToCS(type, data = null) {
    window.chrome.webview.postMessage({type, data})
}

// window.chrome.webview.addEventListener("message", (event) => {
//     let stylePath = event.data.split(/[\\/]/).pop();
//     let styleName = stylePath.replace(/\.[^.]+$/, "").replace(/[_^-]/g, " ");

//     const themeOption = document.createElement("option");
//     themeOption.innerHTML = stylePath;

//     themeSelector.appendChild(themeOption);

//     styles.push(stylePath);

//     if (styles.length === 1) {
//         console.log(`styles: ${styles}`)
//         importedTheme.href = "themes/" + stylePath;
//     }
// });





// Test of JSON
window.chrome.webview.addEventListener("message", (event) => {
    const message = event.data;

    switch (message.type) {
        case "settingsJson":
            let stylePath = message.split(/[\\/]/).pop();
            const themeOption = document.createElement("option");
            themeOption.innerHTML = stylePath;

            themeSelector.appendChild(themeOption);

            importedTheme.href = "themes/" + message;
            console.log("message: " + message)
            break;
        default:
            console.warn("Unknown type of message: " + message.type); // TODO: message always is unknown
            console.warn("data of unknown message: " + message.date); 
    }
});


function ThemeSelector_Change() {
    console.log(`themeSelector.value: ${themeSelector.value}`);

    importedTheme.href = "themes/" + themeSelector.value;
    // window.chrome.webview.postMessage(themeSelector.value);

    sendToCS("selectedTheme", themeSelector.value);
}