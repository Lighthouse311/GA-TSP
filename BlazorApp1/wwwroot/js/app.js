// Dùng để lưu các đối tượng biểu đồ Chart.js
window.tspCharts = {};

window.initializeOrUpdateLineChart = (canvasId, labels, data) => {
    const ctx = document.getElementById(canvasId).getContext('2d');
    if (window.tspCharts[canvasId]) {
        // Cập nhật biểu đồ đã tồn tại
        window.tspCharts[canvasId].data.labels = labels;
        window.tspCharts[canvasId].data.datasets[0].data = data;
        window.tspCharts[canvasId].update();
    } else {
        // Khởi tạo biểu đồ mới
        window.tspCharts[canvasId] = new Chart(ctx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Quãng đường tốt nhất',
                    data: data,
                    borderColor: 'rgb(75, 192, 192)',
                    tension: 0.1,
                    fill: false
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    x: {
                        title: {
                            display: true,
                            text: 'Thế hệ'
                        }
                    },
                    y: {
                        title: {
                            display: true,
                            text: 'Quãng đường'
                        },
                        beginAtZero: false // Không bắt đầu từ 0
                    }
                }
            }
        });
    }
};

window.initializeOrUpdateBarChart = (canvasId, labels, data) => {
    const ctx = document.getElementById(canvasId).getContext('2d');
    if (window.tspCharts[canvasId]) {
        // Cập nhật biểu đồ đã tồn tại
        window.tspCharts[canvasId].data.labels = labels;
        window.tspCharts[canvasId].data.datasets[0].data = data;
        window.tspCharts[canvasId].update();
    } else {
        // Khởi tạo biểu đồ mới
        window.tspCharts[canvasId] = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Tần suất cạnh',
                    data: data,
                    backgroundColor: 'rgba(153, 102, 255, 0.5)',
                    borderColor: 'rgb(153, 102, 255)',
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    x: {
                        title: {
                            display: true,
                            text: 'Cạnh (Thành phố → Thành phố)'
                        }
                    },
                    y: {
                        title: {
                            display: true,
                            text: 'Số lần xuất hiện'
                        },
                        beginAtZero: true
                    }
                }
            }
        });
    }
};