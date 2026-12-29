(function () {
    var note = document.querySelector("[data-saved-at]");
    if (!note) return;

    var bangla = note.lang === "bn";
    var minutes = Math.max(0, Math.floor((Date.now() - Date.parse(note.getAttribute("data-saved-at"))) / 60000));
    var amount = minutes < 60 ? minutes : minutes < 1440 ? Math.floor(minutes / 60) : Math.floor(minutes / 1440);
    var unit = minutes < 60 ? 0 : minutes < 1440 ? 1 : 2;
    var number = bangla ? amount.toLocaleString("bn-BD") : String(amount);
    var age = bangla
        ? number + " " + ["মিনিট", "ঘণ্টা", "দিন"][unit] + " আগে সংরক্ষিত"
        : "Saved " + number + " " + ["minute", "hour", "day"][unit] + (amount === 1 ? "" : "s") + " ago";
    note.querySelector("[data-saved-age]").textContent = age;
})();

document.getElementById("retry").addEventListener("click", function () {
    window.location.reload();
});

window.addEventListener("online", function () {
    window.location.reload();
});
