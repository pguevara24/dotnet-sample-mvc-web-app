// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

function ConfigureResponsiveDialog(dialog) {
    $(window).on("resize orientationchange", () => {
        if (dialog.dialog("isOpen")) {
            dialog.dialog("option", "position", {
                my: "center",
                at: "center",
                of: window
            });
        }
    });
}
