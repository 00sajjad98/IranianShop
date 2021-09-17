//#region AddActiveClass

function AddActiveClass(params) {
    var parameters = params.split(",");
    parameters.forEach((param) => {
        $(param).toggleClass("active");
    });
}

//#endregion AddActiveClass

//#region slider-config

$(function () {
    var swiper = new Swiper(".slider-container", {
        autoplay: {
            delay: 2500,
            disableOnInteraction: false,
        },
    });
});

//#endregion slider-config

//#region Product-Rating

$(function () {
    $(".product-rating").css("direction", "ltr").starRating({
        minRating: 0,
        totalStars: 5,
        readOnly: true,
        starSize: 20,
        activeColor: "gold",
        useGradient: false,
    });
});

//#endregion Product-Rating

//#region product-sm

$(function () {
    $(".product-sm-info").children().css("margin-top", "5px");
});

//#endregion product-sm

//#region SubmitForm

function submitForm(FormName) {
    $("form[name=" + FormName + "]").submit();
}

$(function () {
    $(".search-box-input").keyup(function (event) {
        if (event.keyCode === 13) {
            $(".search-box-input").closest("form");
        }
    });
});

//#endregion SubmitForm

//#region Show-Filter-box-content

function ShowFilterBoxContent(FilterboxId) {
    AddActiveClass(FilterboxId);
    $(FilterboxId).not("i").slideToggle();
}


// #endregion Show-Filter-box-content

//#region Date Pickers
$(function () {
    for (let index = 0; index < $(".datepiker").length; index++) {
        const element = $(".datepiker")[index].getAttribute("id");

        kamaDatepicker(element, {
            markToday: true,
            gotoToday: true,
            highlightSelectedDay: true,
            previousButtonIcon: "fas fa-angle-left",
            nextButtonIcon: "fas fa-angle-right",
        });
    }
});

//#endregion

//#region Price-Range

$(function () {
    $(function () {
        $("#slider-range").slider({
            isRTL: false,
            range: true,
            min: 0,
            max: 100000000,
            values: [0, 100000000],
            step: 1000,
            slide: function (event, ui) {
                $("#min_price").val(ui.values[0]);
                $("#max_price").val(ui.values[1]);
            },
        });
        $("#min_price").val($("#slider-range").slider("values", 0));
        $("#max_price").val($("#slider-range").slider("values", 1));
    });
});

//#endregion Price-Range

//#region ChangePageId


function ChangePageId(pageId, formName) {
    debugger;
    $("input[name='pageId']").val(pageId);
    submitForm(formName);
}

//#endregion ChangePageId


//#region Login && Register inputs

function focusFunc(element) {
    let parent = element.parentNode;
    parent.classList.add("focus");
}

function blurFunc(element) {
    let parent = element.parentNode;
    if (element.value == "") {
        parent.classList.remove("focus");
    }
}

$(function () {
    var elements = $(".customInputs");
    for (let index = 0; index < elements.length; index++) {
        blurFunc(elements[index]);
    }
});

//#endregion Login && Register inputs

//#region CopyToClipboard

function CopyToClipboard(param) {
    var result = $(param).text();
    var textArea = document.createElement("textarea");
    textArea.value = result;
    document.body.appendChild(textArea);
    textArea.focus();
    textArea.select();
    document.execCommand("copy");
    document.body.removeChild(textArea);
    toastr.success("عملیات با موفقیت انجام شد", "پیغام موفقیت آمیز");
}

//#endregion CopyToClipboard

//#region SlideImage(SingleProudct)

$(function () {
    var swiper = new Swiper(".SlideImage", {
        navigation: {
            nextEl: ".swiper-button-next",
            prevEl: ".swiper-button-prev",
        },
        breakpoints: {
            300: {
                slidesPerView: 2,
                spaceBetween: 20,
            },

            450: {
                slidesPerView: 3,
                spaceBetween: 20,
            },

            600: {
                slidesPerView: 4,
                spaceBetween: 20,
            },
        },
        autoplay: {
            delay: 2500,
            disableOnInteraction: false,
        },
    });
});

//#endregion SlideImage(SingleProudct)

//#region HowMuchProductsToAddToCart

function Calculate(typeOperation) {
    typeOperation = typeOperation.toLowerCase();
    switch (typeOperation) {
        case "sum":
            document.getElementById("numberOfProducts").value =
                parseInt(document.getElementById("numberOfProducts").value) + 1;
            break;

        case "minus":
            var inputValue = document.getElementById("numberOfProducts").value;

            if (inputValue > 0) {
                document.getElementById("numberOfProducts").value =
                    parseInt(inputValue) - 1;
            }

            break;

        default:
            alert("default");
            break;
    }
}

//#endregion HowMuchProductsToAddToCart

//#region CKEditor
//DecoupledEditor
//    .create(document.querySelector('#editor'), {
//        // toolbar: [ 'heading', '|', 'bold', 'italic', 'link' ]
//    })
//    .then(editor => {
//        const toolbarContainer = document.querySelector('main .toolbar-container');

//        toolbarContainer.prepend(editor.ui.view.toolbar.element);

//        window.editor = editor;
//    })
//    .catch(err => {
//        console.error(err.stack);
//    });
//#endregion CKEditor

//#region ShowSearchBox

function ToggleSearchBox() {
    $(".toggle-search-box").toggle();
    AddActiveClass(".custom-body");
}

function contentSearchBox() {
    var content = $("#searchBoxOnHeader > .search-box").val();
    console.log("content : " + content);
    if (content == "") {
        $("#searchBoxOnHeader").css("border-radius", "10px");
    }
    else {
        $("#searchBoxOnHeader").css("border-radius", "10px 10px 0 0");
    }

}

//#endregion ShowSearchBox


