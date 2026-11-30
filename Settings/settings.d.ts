/**
 * Microsoft Edge WebView2 JavaScript API declarations.
 *
 * Provides IntelliSense for window.chrome.webview in JavaScript files.
 * Based on Microsoft's WebView2 JavaScript API reference:
 * https://learn.microsoft.com/en-us/microsoft-edge/webview2/reference/javascript/webview
 *
 * These declarations affect editor tooling only. They do not create the
 * WebView2 runtime API and do not make chrome.webview available in a normal
 * browser such as Chrome or Firefox.
 */

interface WebViewHostObjectsAsyncRoot {
    [name: string]: unknown;
    options: {
        /**
         * Controls whether Date objects are serialized as dates when passed
         * through host object proxies.
         */
        shouldSerializeDates: boolean;
    };
    sync: WebViewHostObjectsSyncRoot;
}

interface WebViewHostObjectsSyncRoot {
    [name: string]: unknown;
}

interface WebViewMessageEvent extends MessageEvent {
    /**
     * Data sent from the native WebView2 host.
     * Its actual type depends on the value sent by CoreWebView2.
     */
    data: any;
}

interface WebViewSharedBufferReceivedEvent extends Event {
    /**
     * The received shared buffer. Pass this buffer to releaseBuffer()
     * when you have finished using it.
     */
    getBuffer(): ArrayBuffer;
}

interface WebView extends EventTarget {
    /**
     * Proxies for objects exposed by the native host with
     * CoreWebView2.AddHostObjectToScript().
     */
    readonly hostObjects: WebViewHostObjectsAsyncRoot;

    /**
     * Sends a JSON-serializable value from JavaScript to the native host.
     * Raises CoreWebView2.WebMessageReceived in the host application.
     */
    postMessage(message: any): void;

    /**
     * Sends a message together with DOM objects supported by WebView2,
     * such as File objects.
     */
    postMessageWithAdditionalObjects(
        message: any,
        additionalObjects: ArrayLike<any>
    ): void;

    /**
     * Releases a shared-memory buffer received through the
     * sharedbufferreceived event.
     */
    releaseBuffer(buffer: ArrayBuffer): void;

    addEventListener(
        type: "message",
        listener: (this: WebView, event: WebViewMessageEvent) => any,
        options?: boolean | AddEventListenerOptions
    ): void;

    addEventListener(
        type: "sharedbufferreceived",
        listener: (this: WebView, event: WebViewSharedBufferReceivedEvent) => any,
        options?: boolean | AddEventListenerOptions
    ): void;

    addEventListener(
        type: string,
        listener: EventListenerOrEventListenerObject,
        options?: boolean | AddEventListenerOptions
    ): void;

    removeEventListener(
        type: "message",
        listener: (this: WebView, event: WebViewMessageEvent) => any,
        options?: boolean | EventListenerOptions
    ): void;

    removeEventListener(
        type: "sharedbufferreceived",
        listener: (this: WebView, event: WebViewSharedBufferReceivedEvent) => any,
        options?: boolean | EventListenerOptions
    ): void;

    removeEventListener(
        type: string,
        listener: EventListenerOrEventListenerObject,
        options?: boolean | EventListenerOptions
    ): void;
}

interface WindowChrome {
    readonly webview: WebView;
}

interface Window {
    /**
     * Chromium-specific objects exposed by the WebView2 runtime.
     * chrome.webview is available only inside a WebView2-hosted page.
     */
    readonly chrome: WindowChrome;
}
