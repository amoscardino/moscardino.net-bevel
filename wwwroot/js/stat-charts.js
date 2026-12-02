
(function () {
    const chart = document.getElementById('StatsChart-Years');

    if (chart === null)
        return;

    const stats = JSON.parse(chart.dataset.stats);

    const data = {
        labels: stats.map(x => x.value),
        series: [
            stats.map(x => x.count)
        ]
    };

    const options = {
        axisY: { onlyInteger: true },
        low: 0
    };

    new Chartist.Line(chart, data, options);
})();

(function () {
    const chart = document.getElementById('StatsChart-Months');

    if (chart === null)
        return;

    const stats = JSON.parse(chart.dataset.stats);

    const data = {
        labels: stats.map(x => x.value.substring(5, 8)),
        series: [
            stats.map(x => x.count)
        ]
    };

    new Chartist.Bar(chart, data);
})();
