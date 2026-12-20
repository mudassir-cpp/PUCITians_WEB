$(function () {
    function togglePanel(button, panel) {
        $(button).on("click", function () {
            $(panel).toggleClass("is-closed");
        });
    }

    togglePanel("#toggle-join", "#join-panel");
    togglePanel("#toggle-create", "#create-panel");
    togglePanel("#toggle-write", "#write-panel");

    $(".class-tabs button").on("click", function () {
        const tab = $(this).data("tab");
        $(".class-tabs button").removeClass("active");
        $(this).addClass("active");
        $(".tab-panel").removeClass("active");
        $("#tab-" + tab).addClass("active");
    });

    const refresh = $("#refresh-feed");
    if (!refresh.length) return;

    refresh.on("click", function () {
        const classId = refresh.data("class-id");
        const url = refresh.data("feed-url");
        $.get(url, { id: classId }, function (html) {
            $("#feed").html(html);
        });
    });
});
