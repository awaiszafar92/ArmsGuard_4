(() => {
    if (!document.body.classList.contains('admin-body')) return;

    // Live table search filter across AdminLTE sections
    document.querySelectorAll('[data-table-search]').forEach(input => {
        input.addEventListener('input', () => {
            const table = document.getElementById(input.dataset.tableSearch);
            if (!table) return;
            const term = input.value.trim().toLowerCase();
            table.querySelectorAll('tbody tr').forEach(row => {
                row.hidden = term !== '' && !row.textContent.toLowerCase().includes(term);
            });
        });
    });

    // Populate Edit Weapon Bootstrap Modal
    const editWeaponModal = document.getElementById('editWeaponModal');
    if (editWeaponModal) {
        editWeaponModal.addEventListener('show.bs.modal', event => {
            const trigger = event.relatedTarget;
            if (!trigger) return;
            document.getElementById('editWeaponId').value = trigger.dataset.weaponId || '';
            document.getElementById('editWeaponName').value = trigger.dataset.weaponName || '';
            document.getElementById('editWeaponCategory').value = trigger.dataset.weaponCategory || '';
            document.getElementById('editWeaponManufacturer').value = trigger.dataset.weaponManufacturer || '';
            document.getElementById('editWeaponImagePath').value = trigger.dataset.weaponImage || '';
            document.getElementById('editWeaponDescription').value = trigger.dataset.weaponDescription || '';
        });
    }

    // Populate Delete Confirmation Modal
    const deleteModal = document.getElementById('confirmDeleteModal');
    if (deleteModal) {
        deleteModal.addEventListener('show.bs.modal', event => {
            const trigger = event.relatedTarget;
            if (!trigger) return;
            const form = document.getElementById('confirmDeleteForm');
            const label = document.getElementById('confirmDeleteLabel');
            if (form && trigger.dataset.deleteUrl) {
                form.action = trigger.dataset.deleteUrl;
            }
            if (label) {
                label.textContent = trigger.dataset.deleteLabel || 'this record';
            }
        });
    }

    // Licensing Management demo record inspection & preview status feedback
    const recordModal = document.getElementById('recordModal');
    document.querySelectorAll('[data-view-record]').forEach(button => {
        button.addEventListener('click', () => {
            if (!recordModal) return;
            document.getElementById('recordModalTitle').textContent = `Application ${button.dataset.viewRecord}`;
            document.getElementById('recordModalBody').textContent = button.dataset.details || '';
            bootstrap.Modal.getOrCreateInstance(recordModal).show();
        });
    });

    document.querySelectorAll('.status-select').forEach(select => {
        select.addEventListener('change', () => {
            const feedback = document.getElementById('adminFeedback');
            if (!feedback) return;
            feedback.textContent = `Sample status changed to "${select.value}" for preview only (not persisted).`;
            feedback.classList.add('success');
        });
    });
})();
