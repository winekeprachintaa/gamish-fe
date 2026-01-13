(function () {

    let dt = null;

    // Debug helper
    function log(msg) {
        console.log("[Dashboard]", msg);
    }

    function initDataTable() {
        if (!$.fn.DataTable) {
            console.error("DataTables plugin NOT loaded. Check DataTables JS include.");
            return;
        }

        if (!$("#recentTable").length) {
            console.error("#recentTable not found in DOM.");
            return;
        }

        dt = $("#recentTable").DataTable({
            pageLength: 5,
            lengthChange: false,
            searching: true,
            ordering: true,
            info: true,
            paging: true
        });

        log("DataTable initialized");
    }

    function openSearchDialog() {
        log("openSearchDialog called");

        if (!$.fn.kendoWindow) {
            log("Kendo Window not available, fallback to prompt()");
            const keyword = prompt("Search forms:");
            if (keyword !== null) doSearch(keyword);
            return;
        }

        const html = `
            <div style="padding: 14px;">
                <div style="font-weight:700; margin-bottom:10px;">Search Forms</div>
                <input id="txtKeyword" class="k-textbox" style="width:100%;" placeholder="Type keyword..." />
                <div style="display:flex; gap:10px; margin-top:12px; justify-content:flex-end;">
                    <button class="k-button" id="btnCancelSearch">Cancel</button>
                    <button class="k-button k-primary" id="btnDoSearch">Search</button>
                </div>
            </div>
        `;

        // Remove existing window if any
        const existing = $("#searchWindow").data("kendoWindow");
        if (existing) {
            existing.destroy();
            $("#searchWindow").remove();
        }

        $("body").append(`<div id="searchWindow"></div>`);

        const wnd = $("#searchWindow").kendoWindow({
            title: "",
            modal: true,
            resizable: false,
            width: 360,
            visible: false
        }).data("kendoWindow");

        wnd.content(html);
        wnd.center().open();

        // Bind buttons inside window 
        $(document).off("click", "#btnCancelSearch").on("click", "#btnCancelSearch", function () {
            wnd.close();
        });

        $(document).off("click", "#btnDoSearch").on("click", "#btnDoSearch", function () {
            const keyword = $("#txtKeyword").val() || "";
            log("Search keyword: " + keyword);
            doSearch(keyword);
            wnd.close();
        });

        // Enter key search
        $(document).off("keydown", "#txtKeyword").on("keydown", "#txtKeyword", function (e) {
            if (e.key === "Enter") {
                $("#btnDoSearch").click();
            }
        });

        setTimeout(() => $("#txtKeyword").focus(), 150);
    }

    function doSearch(keyword) {
        if (!dt) {
            console.error("DataTable not initialized. dt is null.");
            return;
        }

        // DataTables built-in search
        dt.search(keyword).draw();
        log("DataTable filtered with: " + keyword);
    }

    function initActions() {
        // delegated event (100% kebaca)
        $(document).off("click", "#btnSearch").on("click", "#btnSearch", function (e) {
            e.preventDefault();
            e.stopPropagation();
            log("#btnSearch clicked");
            openSearchDialog();
        });

        $(document).off("click", "#btnCreateForm").on("click", "#btnCreateForm", function () {
            alert("Create new form (TODO)");
        });

        log("Actions initialized");
    }

    $(document).ready(function () {
        log("dashboard.js loaded");
        initDataTable();
        initActions();
    });

})();
