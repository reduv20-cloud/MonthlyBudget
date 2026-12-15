// Graficele de pe dashboard (Chart.js).
// Datele vin din pagină, dintr-un <script type="application/json" id="dashboard-data">.
document.addEventListener('DOMContentLoaded', () => {
    const dataElement = document.getElementById('dashboard-data');
    if (!dataElement || typeof Chart === 'undefined') return; // fără date sau fără Chart.js: nu desenăm nimic

    const data = JSON.parse(dataElement.textContent);

    // Formatare românească: 1.234,50 lei
    const lei = value => new Intl.NumberFormat('ro-RO', { minimumFractionDigits: 2, maximumFractionDigits: 2 }).format(value) + ' lei';

    // Stil comun, discret (text gri, fără grilă stridentă)
    Chart.defaults.font.family = getComputedStyle(document.body).fontFamily;
    Chart.defaults.color = '#6e6e73';

    // Respectăm setarea "reduce motion" a sistemului
    const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (reduceMotion) Chart.defaults.animation = false;

    const tooltip = {
        backgroundColor: '#1d1d1f',
        padding: 10,
        cornerRadius: 10,
        displayColors: false
    };

    // ----- 1. Donut: cheltuieli pe categorii -----
    const categoryCanvas = document.getElementById('categoryChart');
    if (categoryCanvas && data.categories.length > 0) {
        new Chart(categoryCanvas, {
            type: 'doughnut',
            data: {
                labels: data.categories.map(c => c.name),
                datasets: [{
                    data: data.categories.map(c => c.amount),
                    backgroundColor: data.categories.map(c => c.color),
                    borderColor: '#ffffff', // spațiu de 2px între felii
                    borderWidth: 2,
                    hoverOffset: 6
                }]
            },
            options: {
                cutout: '72%',
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }, // legenda e în HTML, sub grafic, cu sume
                    tooltip: { ...tooltip, callbacks: { label: ctx => `${ctx.label}: ${lei(ctx.parsed)}` } }
                }
            }
        });
    }

    // ----- 2. Bare: cheltuieli pe zile -----
    const dailyCanvas = document.getElementById('dailyChart');
    if (dailyCanvas) {
        new Chart(dailyCanvas, {
            type: 'bar',
            data: {
                labels: data.days.map(d => d.day),
                datasets: [{
                    label: 'Cheltuit',
                    data: data.days.map(d => d.amount),
                    backgroundColor: '#257de0',
                    hoverBackgroundColor: '#1a5fb0',
                    borderRadius: { topLeft: 4, topRight: 4 }, // capăt rotunjit doar sus, baza rămâne dreaptă
                    borderSkipped: 'bottom',
                    maxBarThickness: 14
                }]
            },
            options: {
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false }, // tooltip-ul apare oriunde pe coloana zilei
                scales: {
                    x: {
                        grid: { display: false },
                        border: { display: false },
                        ticks: { autoSkip: true, maxTicksLimit: 10, maxRotation: 0 }
                    },
                    y: {
                        beginAtZero: true,
                        border: { display: false },
                        grid: { color: 'rgba(0, 0, 0, 0.06)' },
                        ticks: { maxTicksLimit: 5, callback: v => new Intl.NumberFormat('ro-RO').format(v) }
                    }
                },
                plugins: {
                    legend: { display: false }, // o singură serie: nu are nevoie de legendă
                    tooltip: {
                        ...tooltip,
                        callbacks: {
                            title: items => `Ziua ${items[0].label}`,
                            label: ctx => lei(ctx.parsed.y)
                        }
                    }
                }
            }
        });
    }
});
