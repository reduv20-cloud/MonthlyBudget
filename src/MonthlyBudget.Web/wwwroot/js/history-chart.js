// Graficul de pe pagina Istoric: venit vs cheltuit, lună de lună.
document.addEventListener('DOMContentLoaded', () => {
    const dataElement = document.getElementById('history-data');
    const canvas = document.getElementById('historyChart');
    if (!dataElement || !canvas || typeof Chart === 'undefined') return;

    const months = JSON.parse(dataElement.textContent);
    const lei = value => new Intl.NumberFormat('ro-RO', { minimumFractionDigits: 2, maximumFractionDigits: 2 }).format(value) + ' lei';

    Chart.defaults.font.family = getComputedStyle(document.body).fontFamily;
    Chart.defaults.color = '#6e6e73';
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) Chart.defaults.animation = false;

    // Stil comun pentru ambele serii de bare
    const barStyle = {
        borderRadius: { topLeft: 4, topRight: 4 },
        borderSkipped: 'bottom',
        maxBarThickness: 18,
        barPercentage: 0.85,      // un mic spațiu între cele două bare ale unei luni
        categoryPercentage: 0.7
    };

    new Chart(canvas, {
        type: 'bar',
        data: {
            labels: months.map(m => m.label),
            datasets: [
                { label: 'Venit', data: months.map(m => m.income), backgroundColor: '#257de0', ...barStyle },
                { label: 'Cheltuit', data: months.map(m => m.spent), backgroundColor: '#f47230', ...barStyle }
            ]
        },
        options: {
            maintainAspectRatio: false,
            interaction: { mode: 'index', intersect: false }, // tooltip cu ambele valori ale lunii
            scales: {
                x: { grid: { display: false }, border: { display: false } },
                y: {
                    beginAtZero: true,
                    border: { display: false },
                    grid: { color: 'rgba(0, 0, 0, 0.06)' },
                    ticks: { maxTicksLimit: 5, callback: v => new Intl.NumberFormat('ro-RO').format(v) }
                }
            },
            plugins: {
                // Două serii => legenda e necesară (identitatea nu se transmite doar prin culoare)
                legend: { position: 'top', align: 'end', labels: { usePointStyle: true, pointStyle: 'circle', boxWidth: 8 } },
                tooltip: {
                    backgroundColor: '#1d1d1f',
                    padding: 10,
                    cornerRadius: 10,
                    callbacks: { label: ctx => `${ctx.dataset.label}: ${lei(ctx.parsed.y)}` }
                }
            }
        }
    });
});
