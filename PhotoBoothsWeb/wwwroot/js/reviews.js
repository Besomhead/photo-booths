var updateModal = document.getElementById('updateModal');
if (updateModal) {
    updateModal.addEventListener('show.bs.modal', function (event) {
        var button = event.relatedTarget;
        var reviewId = button.getAttribute('data-review-id');
        var rating = button.getAttribute('data-rating');
        var comment = button.getAttribute('data-comment');
        
        document.getElementById('UpdateRequest_ReviewId').value = reviewId;
        document.getElementById('UpdateRequest_Rating').value = rating;
        document.getElementById('UpdateRequest_Comment').value = comment;
    });
}

function confirmDelete(reviewId, boothName) {
    document.getElementById('deleteReviewId').value = reviewId;
    document.getElementById('deleteBoothName').textContent = boothName;
    new bootstrap.Modal(document.getElementById('deleteModal')).show();
}

window.showCreateModalOnLoad = function() {
    document.addEventListener('DOMContentLoaded', function() {
        new bootstrap.Modal(document.getElementById('createModal')).show();
    });
};

window.showUpdateModalOnLoad = function(reviewId) {
    document.addEventListener('DOMContentLoaded', function() {
        new bootstrap.Modal(document.getElementById('updateModal')).show();
    });
};
