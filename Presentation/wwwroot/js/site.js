document.addEventListener("DOMContentLoaded", function () {
    const clock = document.getElementById("taskbar-clock");

    if (!clock) {
        return;
    }

    const render = () => {
        clock.textContent = new Date().toLocaleTimeString([], {
            hour: "2-digit",
            minute: "2-digit"
        });
    };

    render();
    window.setInterval(render, 30000);
});
