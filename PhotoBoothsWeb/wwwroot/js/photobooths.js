var createModal = document.getElementById('createModal');
if (createModal) {
    createModal.addEventListener('hidden.bs.modal', function() {
        var form = createModal.querySelector('form');
        if (form) form.reset();
    });
}

var updateModal = document.getElementById('updateModal');
if (updateModal) {
    updateModal.addEventListener('show.bs.modal', function (event) {
        var button = event.relatedTarget;
        var boothId = button.getAttribute('data-booth-id');
        var availability = button.getAttribute('data-availability');
        
        document.querySelector('input[name="updateRequest.BoothId"]').value = boothId;
        document.querySelector('select[name="updateRequest.AvailabilityStatus"]').value = availability;
    });
}

function confirmDelete(boothId, boothName) {
    document.getElementById('deleteBoothId').value = boothId;
    document.getElementById('deleteBoothName').textContent = boothName;
    new bootstrap.Modal(document.getElementById('deleteModal')).show();
}

window.showCreateModalOnLoad = function() {
    document.addEventListener('DOMContentLoaded', function() {
        new bootstrap.Modal(document.getElementById('createModal')).show();
    });
};
