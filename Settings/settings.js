sendToCS("JS ready"); // Tell about JS ready

// Display verion for Prowser. In future im do its automate
const PROWSER_VERSION_MAJOR = 0;
const PROWSER_VERSION_MINOR = 0;
const PROWSER_VERSION_DATE = "00.00.0000";
const version = document.getElementById("PROWSER_VERSION")
version.textContent = `v${PROWSER_VERSION_MAJOR}.${PROWSER_VERSION_MINOR}-${PROWSER_VERSION_DATE}`;

// Theme selector and his options
const themeSelector = document.getElementById("themeSelector");
const importedTheme = document.getElementById("imported-theme");

let stylesCount = 0;

// Func for fast message to C#
function sendToCS(type, data = null) {
    window.chrome.webview.postMessage({type, data})
}

// Gain messages from C#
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
        default: // For message errors. Example, in C# you tell to JS "Yess" and in JS you try to receive "Yes" (register)
            console.warn("Unknown type of message: " + message.type); // TODO: message always is unknown. Why?
            console.warn("data of unknown message: " + message.date); 
    }
});


function ThemeSelector_Change() {
    console.log(`themeSelector.value: ${themeSelector.value}`);

    importedTheme.href = "themes/" + themeSelector.value;
    // window.chrome.webview.postMessage(themeSelector.value);

    sendToCS("selectedTheme", themeSelector.value);
}