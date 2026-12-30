const projectsApiEndpoint = $("#divIndex").data('projectsApiEndpoint');
const projectApiEndpoint = $("#divIndex").data('projectApiEndpoint');

$(document).ready(() => {
    WireEventsToElements();

    GetProjectsAsync();
});

function WireEventsToElements() {
    $(() => {
        $("#divEditProjectDialog").show();

        const projectDialog = $("#divEditProjectDialog");

        projectDialog.dialog({
            draggable: false,
            autoOpen: false,
            title: 'Edit Project',
            width: 600,
            height: 'auto',
            position: { my: "center", at: "center", of: window }
        });

        ConfigureResponsiveDialog(projectDialog);
    });

    $("#dpEditProjectStartDate").datepicker({ dateFormat: "mm/dd/yy" });
    $("#dpEditProjectEndDate").datepicker({ dateFormat: "mm/dd/yy" });
}

async function GetProjectsAsync() {
    try {
        const response = await fetch(projectsApiEndpoint, {
            method: 'GET',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json',
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            global: true,
            dataType: 'json'
        });
        
        if (!response.ok) {
            toastr.error("Error loading projects");

            return;
        }

        const projects = await response.json();

        BuildProjectsDatatable(projects);
    }
    catch (err) {
        toastr.error("Error loading projects");

        console.log(err);
    }
}

function BuildProjectsDatatable(projects) {
    $('#tblProjects').DataTable({
        data: projects,
        columns: [
            { data: "projectID", className: "dt-body-left" },
            { data: "projectName", className: "dt-body-left" },
            { data: "startDate", className: "dt-body-left" },
            { data: "endDate", className: "dt-body-left" },
            {
                data: null,
                className: "dt-body-center editor-edit",
                defaultContent: '<i class="fa fa-pencil" style="cursor: pointer;" title="Edit Project"></i>',
                orderable: false
            },
            {
                data: null,
                className: "dt-body-center editor-delete",
                defaultContent: '<i class="fa fa-trash" style="cursor: pointer;" title="Delete Project"></i>',
                orderable: false
            }
        ],
        order: [[1, "asc"]],
        columnDefs: [
            {
                targets: [0],
                visible: false,
                searchable: false
            },
            {
                targets: [2],
                render: function (data, type) {
                    if (type !== 'display' && type !== 'filter') {
                        return data;
                    }

                    const date = moment(data);
                    return date.isValid() ? date.format('MM/DD/YYYY') : data;
                }
            },
            {
                targets: [3],
                render: function (data, type) {
                    if (type !== 'display' && type !== 'filter') {
                        return data;
                    }

                    const date = moment(data);
                    return date.isValid() ? date.format('MM/DD/YYYY') : data;
                }
            }
        ],
        stateSave: true,
        stateSaveCallback: function (oSettings, oData) {
            localStorage.setItem('tblProjects', JSON.stringify(oData));
        },
        stateLoadCallback: function (oSettings) {
            return JSON.parse(localStorage.getItem('tblProjects'));
        }
    });

    // New record link click event
    $('a.editor-create').on('click', function (e) {
        e.preventDefault();

        $("#divEditProjectDialog").dialog('open');

        $("#txtProjectName").blur();
    });

    // Edit record icon click event
    $('#tblProjects').on('click', 'td.editor-edit', function (e) {
        let $row = $(this).closest('tr');
        let data = $('#tblProjects').DataTable().row($row).data();

        e.preventDefault();

        $("#hdnProjectID").val(data['projectID']);
        $("#txtProjectName").val(data['projectName']);
        const startDate = moment(data['startDate']);
        const endDate = moment(data['endDate']);
        $("#dpEditProjectStartDate").val(startDate.isValid() ? startDate.format('MM/DD/YYYY') : "");
        $("#dpEditProjectEndDate").val(endDate.isValid() ? endDate.format('MM/DD/YYYY') : "");

        $('#divEditProjectDialog').dialog('open');

        $("#txtProjectName").blur();
    });

    // Delete a record icon click event
    $('#tblProjects').on('click', 'td.editor-delete', function (e) {
        let $row = $(this).closest('tr');
        let data = $('#tblProjects').DataTable().row($row).data();
        let project = {
            projectID: data['projectID'],
            projectName: data['projectName'],
            startDate: new Date(data['startDate']),
            endDate: new Date(data['endDate'])
        };

        e.preventDefault();

        swal({
            title: "Are you sure?",
            text: `Delete Project: ${project.projectName}`,
            icon: "warning",
            buttons: {                
                confirm: {
                    text: "Yes",
                    value: null,
                    visible: true,
                    className: "swal-action-button",
                    closeModal: true
                },
                cancel: {
                    text: "No",
                    value: true,
                    visible: true,
                    className: "swal-action-button",
                    closeModal: true,
                }
            },
            dangerMode: true,
        }).then(function (isConfirm) {
            if (!isConfirm) {
                ShowSpinnerHideTable();

                $('#tblProjects').DataTable().destroy();

                DeleteProjectAsync(project);
            } else {
                swal("Cancelled", "Project kept", "error");
            }
        });
    });

    HideSpinnerShowTable();
}

function SaveProjectEditModal() {
    const startDate = $("#dpEditProjectStartDate").datepicker('getDate');
    const endDate = $("#dpEditProjectEndDate").datepicker('getDate');
    if (!startDate || !endDate) {
        toastr.error("Enter valid Start Date and End Date");
        return;
    }

    ShowSpinnerHideTable();

    $("#tblProjects").DataTable().destroy();

    SaveProjectAsync(startDate, endDate);
}

async function SaveProjectAsync(startDate, endDate) {
    const projectID = $("#hdnProjectID").val() != "" ? $("#hdnProjectID").val() : "";
    const projectName = $("#txtProjectName").val();
    const project = {
        ProjectID: projectID,
        ProjectName: projectName,
        StartDate: moment(startDate).format('YYYY-MM-DD[T]00:00:00'),
        EndDate: moment(endDate).format('YYYY-MM-DD[T]00:00:00')
    };
    const restMethod = projectID != "" ? "PATCH" : "POST";

    try {
        const response = await fetch(`${projectApiEndpoint}`, {
            method: restMethod,
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json',
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            global: true,
            dataType: 'json',
            body: JSON.stringify(project)
        });

        if (!response.ok) {
            toastr.error("Error occured");

            return;
        }
        else {
            if (projectID != "") {
                toastr.success("Project updated");
            }
            else {
                toastr.success("Project created");
            }
        }   
        
        GetProjectsAsync();

        CloseProjectEditModal();
    }
    catch (err) {
        toastr.error("Error occured");

        console.log(err);
    }
}

async function DeleteProjectAsync(TblProject) {
    try {
        const response = await fetch(`${projectApiEndpoint}`, {
            method: 'DELETE',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json',
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            global: true,
            dataType: 'json',
            body: JSON.stringify(TblProject)
        });        

        // invalid response
        if (!response.ok) {
            toastr.error("Error occured");
        }
        else {
            toastr.success("Project deleted");
        }

        GetProjectsAsync();
    }
    catch (err) {
        toastr.error("Error occured");

        console.log(err);
    }
}

function CloseProjectEditModal() {
    $("#hdnProjectID").val("");
    $("#txtProjectName").val("");
    $("#dpEditProjectStartDate").val("");
    $("#dpEditProjectEndDate").val("");

    $("#divEditProjectDialog").dialog('close');
}

function HideSpinnerShowTable() {
    $("#divSpinnerLoading").hide();
    $("#divCreateProject").show();
    $("#tblProjects").show();
}

function ShowSpinnerHideTable() {
    $("#divSpinnerLoading").show();
    $("#divCreateProject").hide();
    $("#tblProjects").hide();
}
