// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const text = document.querySelector(".background-text");

text.animate(
    [
        { transform: "translateX(-100px)", opacity: 0 },
        { transform: "translateX(0)", opacity: 1 }
    ],
    {
        duration: 900,
        easing: "ease-out",
        fill: "forwards"
    }
);
const car = document.querySelector(".img-fluid");

if (car) {
    Object.assign(car.style, {
        position: "relative",
        left: "50%",
        right: "5%",
        transform: "translateX(50%)"
    });

    car.animate(
        [
            { transform: "translateX(100%)" },
            { transform: "translateX(0)" }
        ],
        {
            duration: 2000,
            easing: "ease-out",
            fill: "forwards"
        }
    );
}
