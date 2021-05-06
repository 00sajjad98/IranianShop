
function ShowModal(title, controllername, actionname, id) {
    $.get("/AdminPanel/" + controllername + "/" + actionname + "/" + id, function (result) {
        $(".modal-body").html(result);
        $(".modal-title").text(title);
        $(".modal").slideDown(1200);
    });
}

function CloseModal() {
    $(".modal").slideUp(1200,
        function () {
            $(".modal-body").html(null);
            $(".modal-title").text("");
        });
}
