(function () {
    if (typeof signalR === "undefined") return;

    const countEl = document.getElementById("notification-count");
    const listEl = document.getElementById("notification-list");
    if (!listEl) return;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/notifications")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveNotification", function (payload) {
        const empty = document.getElementById("notification-empty");
        if (empty) empty.remove();

        const li = document.createElement("li");
        if (payload.link) {
            const a = document.createElement("a");
            a.className = "dropdown-item";
            a.href = payload.link;
            a.textContent = payload.message;
            li.appendChild(a);
        } else {
            const span = document.createElement("span");
            span.className = "dropdown-item-text";
            span.textContent = payload.message;
            li.appendChild(span);
        }
        listEl.prepend(li);

        if (countEl) {
            const next = (parseInt(countEl.textContent || "0", 10) || 0) + 1;
            countEl.textContent = String(next);
            countEl.style.display = "";
        }
    });

    connection.start().catch(function (err) {
        console.error("SignalR connection failed:", err);
    });
})();
