// =============================
// DARK MODE HANDLER
// =============================
const root = document.documentElement;
const toggle = document.getElementById("darkToggle");
const savedTheme = localStorage.getItem("theme") || "light";

root.setAttribute("data-theme", savedTheme);
toggle.checked = savedTheme === "dark";

toggle.addEventListener("change", () => {
    const newTheme = toggle.checked ? "dark" : "light";
    root.setAttribute("data-theme", newTheme);
    localStorage.setItem("theme", newTheme);
});

// =============================
// CHART.JS LOADER
// =============================
if (document.getElementById("courseChart")) {
    fetch("/Student/ChartData")
        .then((r) => r.json())
        .then((data) => {
            const ctx = document.getElementById("courseChart").getContext("2d");

            new Chart(ctx, {
                type: "bar",
                data: {
                    labels: data.map((x) => x.course),
                    datasets: [
                        {
                            label: "Total Fee by Course",
                            data: data.map((x) => x.totalFee),
                            backgroundColor: "rgba(13,110,253,0.85)",
                            borderRadius: 8,
                        },
                    ],
                },
                options: {
                    plugins: { legend: { display: false } },
                    responsive: true,
                },
            });
        });
}
