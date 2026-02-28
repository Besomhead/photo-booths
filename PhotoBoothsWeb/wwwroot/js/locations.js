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
        var locationId = button.getAttribute('data-location-id');
        var name = button.getAttribute('data-name');
        var address = button.getAttribute('data-address');
        var city = button.getAttribute('data-city');
        var state = button.getAttribute('data-state');
        var zipcode = button.getAttribute('data-zipcode');
        
        document.getElementById('UpdateRequest_LocationId').value = locationId;
        document.getElementById('UpdateRequest_Name').value = name;
        document.getElementById('UpdateRequest_Address').value = address;
        document.getElementById('UpdateRequest_City').value = city;
        document.getElementById('UpdateRequest_State').value = state;
        document.getElementById('UpdateRequest_ZipCode').value = zipcode;
    });
}

function confirmDelete(locationId, locationName) {
    document.getElementById('deleteLocationId').value = locationId;
    document.getElementById('deleteLocationName').textContent = locationName;
    new bootstrap.Modal(document.getElementById('deleteModal')).show();
}

window.showCreateModalOnLoad = function() {
    document.addEventListener('DOMContentLoaded', function() {
        new bootstrap.Modal(document.getElementById('createModal')).show();
    });
};

window.showUpdateModalOnLoad = function(locationId) {
    document.addEventListener('DOMContentLoaded', function() {
        new bootstrap.Modal(document.getElementById('updateModal')).show();
    });
};
