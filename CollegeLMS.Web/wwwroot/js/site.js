document.addEventListener("DOMContentLoaded", function () {
    const phoneInputs = document.querySelectorAll('input[name="PhoneNumber"]');

    phoneInputs.forEach((input) => {
        input.addEventListener("input", function (e) {
            let value = (e.target.value || "").replace(/\D/g, "");
            if (value.length > 3 && value.length <= 6) {
                value = value.replace(/(\d{3})(\d+)/, "$1 $2");
            } else if (value.length > 6) {
                value = value.replace(/(\d{3})(\d{3})(\d+)/, "$1 $2 $3");
            }
            e.target.value = value;
        });
    });
});

