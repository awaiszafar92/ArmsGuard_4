(() => {
    const showMessage = (element, text, isSuccess = false) => {
        element.textContent = text;
        element.classList.toggle('success', isSuccess);
    };

    const licensingForm = document.getElementById('licensingForm');
    if (licensingForm) {
        licensingForm.addEventListener('submit', event => {
            event.preventDefault();
            const feedback = document.getElementById('licensingFeedback');
            if (!licensingForm.reportValidity()) return;
            showMessage(feedback, 'Demonstration request validated. Nothing was submitted to an authority or saved.', true);
            licensingForm.reset();
        });
    }
})();
