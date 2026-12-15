/* Shared popup: loadPdf(path, name), loadFacultyinfo(url), closePopup().
   Requires jQuery and pdfobject.min.js (both loaded in _Layout before this file). */

function loadPdf(path, name) {
    if (path && path.trim() !== '') {
        path = path.replace("~", "");
        $("#newsname").text(name || '').toggle(!!name);
        $("#pdfreader")
            .removeClass("faculty-mode")
            .empty();
        popupOpenClose($("#popup"));
        PDFObject.embed(path, "#pdfreader", {
            // Shown on browsers without an inline PDF viewer (most phones)
            fallbackLink: "<p style='padding:20px;text-align:center;'>This browser can't show PDFs inline. " +
                          "<a href='[url]' target='_blank' rel='noopener'>Open / download the PDF</a></p>"
        });
    }
}

/* Backwards-compatible alias (old Layout / NewsLetter code called this) */
function openPdfPopup(path, name) { loadPdf(path, name); }

/* Loads a partial view (e.g. Faculty/Details/{id}) into the same popup */
function loadFacultyinfo(url) {
    if (url && url.trim() !== '') {
        $("#newsname").text('').hide();
        $("#pdfreader")
            .addClass("faculty-mode")
            .html('<p style="padding:20px; text-align:center;">Loading...</p>');
        popupOpenClose($("#popup"));
        $("#pdfreader").load(url);
    }
}

function closePopup(popup) {
    if ($(".formElementError").is(':visible')) {
        $(".formElementError").remove();
    }
    $(popup).removeClass("is-open");
    $("#pdfreader").empty().scrollTop(0);
    $("body").css("overflow", "");
}

function popupOpenClose(popup) {
    if ($(".wrapper", popup).length === 0) {
        $(popup).wrapInner("<div class='wrapper'></div>");
    }

    $(popup).addClass("is-open");
    $("body").css("overflow", "hidden");

    $(popup).off("click.popupBackdrop").on("click.popupBackdrop", function (e) {
        if (e.target === this) {
            closePopup(popup);
        }
    });

    $(popup).find(".popup-btn-close").off("click.popupClose").on("click.popupClose", function () {
        closePopup(popup);
    });
}

$(document).ready(function () {
    $(".popup-trigger").on("click", function () {
        popupOpenClose($($(this).data('target')));
    });

    $(document).on("keydown", function (e) {
        if (e.key === "Escape" && $("#popup").hasClass("is-open")) {
            closePopup($("#popup"));
        }
    });
});
