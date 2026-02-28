function calculateTotalCost() {
    var boothSelect = document.getElementById('CreateRequest_BoothId');
    var startInput = document.getElementById('CreateRequest_StartDateTime');
    var endInput = document.getElementById('CreateRequest_EndDateTime');
    var costInput = document.getElementById('CreateRequest_TotalCost');
    var costValidation = document.querySelector('span[data-valmsg-for="CreateRequest.TotalCost"]');
    
    if (!boothSelect || !startInput || !endInput || !costInput) return;
    
    if (!boothSelect.value || !startInput.value || !endInput.value) {
        costInput.value = '';
        return;
    }
    
    var selectedOption = boothSelect.options[boothSelect.selectedIndex];
    var hourlyRate = parseFloat(selectedOption.getAttribute('data-hourly-rate'));
    
    var startDate = new Date(startInput.value);
    var endDate = new Date(endInput.value);
    
    if (endDate <= startDate) {
        costInput.value = '';
        return;
    }
    
    var hours = (endDate - startDate) / (1000 * 60 * 60);
    var totalCost = hours * hourlyRate;
    
    costInput.value = totalCost.toFixed(2);
    
    if (costValidation && totalCost > 0) {
        costValidation.textContent = '';
        costValidation.classList.remove('field-validation-error');
        costValidation.classList.add('field-validation-valid');
    }
}

var boothSelect = document.getElementById('CreateRequest_BoothId');
var startInput = document.getElementById('CreateRequest_StartDateTime');
var endInput = document.getElementById('CreateRequest_EndDateTime');

if (boothSelect) boothSelect.addEventListener('change', calculateTotalCost);
if (startInput) startInput.addEventListener('change', calculateTotalCost);
if (endInput) endInput.addEventListener('change', calculateTotalCost);

var createModal = document.getElementById('createModal');
if (createModal) {
    createModal.addEventListener('shown.bs.modal', function() {
        calculateTotalCost();
    });
    
    createModal.addEventListener('hidden.bs.modal', function() {
        var form = createModal.querySelector('form');
        if (form) form.reset();
    });
}

var updateModal = document.getElementById('updateModal');
if (updateModal) {
    updateModal.addEventListener('show.bs.modal', function (event) {
        var button = event.relatedTarget;
        var bookingId = button.getAttribute('data-booking-id');
        var status = button.getAttribute('data-status');
        
        document.getElementById('updateBookingId').value = bookingId;
        document.querySelector('select[name="updateRequest.BookingStatus"]').value = status;
    });
}

function confirmDelete(bookingId, boothName) {
    document.getElementById('deleteBookingId').value = bookingId;
    document.getElementById('deleteBoothName').textContent = boothName;
    new bootstrap.Modal(document.getElementById('deleteModal')).show();
}

window.showCreateModalOnLoad = function() {
    document.addEventListener('DOMContentLoaded', function() {
        new bootstrap.Modal(document.getElementById('createModal')).show();
    });
};
