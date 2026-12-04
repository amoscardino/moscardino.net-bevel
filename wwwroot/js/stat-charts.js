import { lineChart, barChart } from 'https://cdn.jsdelivr.net/npm/chartist@2/dist/index.min.js';

(function () {
  const chart = document.getElementById('StatsChart-Years');

  if (chart === null) { return; }

  const stats = JSON.parse(chart.dataset.stats);

  const data = {
    labels: stats.map(x => x.value),
    series: [stats.map(x => x.count)]
  };

  const options = {
    axisY: { onlyInteger: true },
    low: 0
  };

  lineChart(chart, data, options);
})();

(function () {
  const chart = document.getElementById('StatsChart-Months');

  if (chart === null) { return; }

  const stats = JSON.parse(chart.dataset.stats);

  const data = {
    labels: stats.map(x => x.value),
    series: [stats.map(x => x.count)]
  };

  const options = {
    axisY: { onlyInteger: true },
    low: 0
  };

  barChart(chart, data, options);
})();
