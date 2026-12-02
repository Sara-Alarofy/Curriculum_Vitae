document.addEventListener("DOMContentLoaded", function () {
    // 1. تمييز الرابط النشط في شريط التنقل تلقائياً حسب المسار
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll(".nav-links a").forEach(link => {
        if (link.getAttribute("href").toLowerCase() === currentPath) {
            link.classList.add("active");
        }
    });

    // 2. إظهار اسم الملف المختار عند رفع السيرة الذاتية (CV)
    const cvInput = document.getElementById("cvFile");
    const fileLabel = document.getElementById("fileNameDisplay");
    if (cvInput && fileLabel) {
        cvInput.addEventListener("change", function () {
            if (this.files.length > 0) {
                fileLabel.textContent = "تم اختيار الملف: " + this.files[0].name;
                fileLabel.style.color = "#2EB6B8";
            }
        });
    }

    // 3. التحقق البسيط قبل إرسال النماذج وإظهار رسالة تفاعلية
    const forms = document.querySelectorAll(".mvc-validated-form");
    forms.forEach(form => {
        form.addEventListener("submit", function (e) {
            let isValid = true;
            const requiredInputs = form.querySelectorAll("[required]");

            requiredInputs.forEach(input => {
                if (!input.value.trim()) {
                    isValid = false;
                    input.style.borderColor = "#E86A33";
                } else {
                    input.style.borderColor = "#2EB6B8";
                }
            });

            if (!isValid) {
                e.preventDefault();
                alert("يرجى تعبئة جميع الحقول المطلوبة المحددة باللون البرتقالي.");
            }
        });
    });
});