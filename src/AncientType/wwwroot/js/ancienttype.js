// Forwards the physical keyboard to the trainer, so it can be used alongside the on-screen keys.
window.ancientType = {
    _handler: null,

    attachKeys(dotnet) {
        this.detachKeys();
        this._handler = e => {
            if (e.ctrlKey || e.metaKey || e.altKey) return;
            const t = e.target;
            if (t && (t.tagName === "INPUT" || t.tagName === "SELECT" || t.tagName === "TEXTAREA")) return;
            if (e.key.length === 1 || e.key === "Enter") {
                e.preventDefault();
                dotnet.invokeMethodAsync("OnPhysicalKey", e.key);
            }
        };
        document.addEventListener("keydown", this._handler);
    },

    // Prints once the old-script fonts have loaded, so the sheet never prints in a fallback serif.
    async printWhenReady() {
        await document.fonts.ready;
        window.print();
    },

    detachKeys() {
        if (this._handler) document.removeEventListener("keydown", this._handler);
        this._handler = null;
    },
};
