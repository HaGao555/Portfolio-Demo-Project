$(document).ready(function () {
    load_page();
})

async function load_page() {

    try {

        await LoadReportList();

    } catch (ex) {

    } finally {

    }
}

function LoadReportList() {



}

// ---------- search_report ---------- //

document.getElementById("search_report").addEventListener("input", function () {
    const search = this.value.toLowerCase().trim();
    const blocks = document.querySelectorAll(".searchable-block");

    blocks.forEach(block => {
        const text = block.textContent.toLowerCase();
        if (text.includes(search)) {
            block.style.display = "";
        } else {
            block.style.display = "none";
        }
    });
});