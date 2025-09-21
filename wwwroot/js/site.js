// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

//hamburger menu
const sidebar = document.querySelector("#sidebar");
const toggleButtons = document.querySelectorAll(".sidebar-toggle");

toggleButtons.forEach((btn) => {
    btn.addEventListener("click", () => {
        sidebar.classList.toggle("hide");
    });
});


function animateCounter(selector, startValue = 0, endValue, duration = 2000) {
    const el = document.querySelector(selector);
    if (!el) return;

    const range = endValue - startValue;
    // minimum interval of 20ms to avoid zero or extremely fast intervals
    const stepTime = Math.max(Math.floor(duration / range), 20);

    let current = startValue;
    const counter = setInterval(() => {
        current += 1;
        el.textContent = current;
        if (current >= endValue) {
            clearInterval(counter);
        }
    }, stepTime);
}

// currently set to target specific stat values
animateCounter(".smallNum[data-small-data-val='55']", 0, 55, 4000);
animateCounter(".smallNum[data-small-data-val='20']", 0, 20, 4000);
animateCounter(".bigNum[data-big-data-val='8000']", 8000, 8200, 3000);
animateCounter(".bigNum[data-big-data-val='1000']", 1000, 1250, 3000);
