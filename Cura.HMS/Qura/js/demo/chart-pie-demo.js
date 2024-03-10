// Set new default font family and font color to mimic Bootstrap's default styling
Chart.defaults.global.defaultFontFamily = 'Nunito', '-apple-system,system-ui,BlinkMacSystemFont,"Segoe UI",Roboto,"Helvetica Neue",Arial,sans-serif';
Chart.defaults.global.defaultFontColor = '#858796';

// Pie Chart Example
var ctx = document.getElementById("myPieChart");
var myPieChart = new Chart(ctx, {
    type: 'doughnut',
    data: {
        labels: ["Very Satisfied (26%)", "Satisfied (39%)", "Not Satisfied (20%)", "Satisfied (15%)"],
        datasets: [{
            data: [26, 39, 20, 15],
            backgroundColor: ['#6f42c1', '#007bff', '#00cccc', '#969dab'],
            hoverBackgroundColor: ['#6f42c1', '#007bff', '#00cccc', '#969dab'],
            hoverBorderColor: "rgba(234, 236, 244, 1)",

        }],
    },
    options: {
        maintainAspectRatio: false,
        styling: {
            borderWidth: '40px',
            weight: 15
        },
        tooltips: {
            backgroundColor: "rgb(255,255,255)",
            bodyFontColor: "#858796",
            borderColor: '#dddfeb',
            borderWidth: 1,
            xPadding: 15,
            yPadding: 15,
            displayColors: false,
            caretPadding: 10,
        },

        legend: {
            // display: false
            position: 'right',
            labels: {
                boxWidth: 5
            }
        },
        plugins: {
            labels: {
                render: 'percentage',
                fontColor: ['white', 'white', 'white', 'white'],
                precision: 2
            }
        },

        cutoutPercentage: 40,
    },
});