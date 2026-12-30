const employeesApiEndpoint = $("#divEmployees").data('employeesApiEndpoint');
const employeeApiEndpoint = $("#divEmployees").data('employeeApiEndpoint');
const positionsApiEndpoint = $("#divEmployees").data('positionsApiEndpoint');

$(document).ready(async () => {
    WireEventsToElements();
    if (await GetPositionsAsync()) {
        await GetEmployeesAsync();
    }
});

function WireEventsToElements() {
    $(() => {
        $("#divEditEmployeeDialog").show();

        const employeeDialog = $("#divEditEmployeeDialog");

        employeeDialog.dialog({
            draggable: false,
            autoOpen: false,
            title: 'Edit Employee',
            width: 600,
            height: 'auto',
            position: { my: "center", at: "center", of: window }
        });

        ConfigureResponsiveDialog(employeeDialog);
    });

    $("#dpEditDateHired").datepicker({ dateFormat: 'mm/dd/yy' });
}

async function GetPositionsAsync() {
    try {
        const response = await fetch(positionsApiEndpoint, {
            method: 'GET',
            headers: { 'Accept': 'application/json' }
        });

        if (!response.ok) {
            toastr.error("Error loading positions");
            return false;
        }

        const positions = await response.json();
        const positionSelect = $("#ddlPosition");
        positionSelect.empty().append(new Option("Select a position", ""));

        positions.forEach(position => {
            positionSelect.append(new Option(position.position, position.positionId));
        });

        return true;
    }
    catch (error) {
        toastr.error("Error loading positions");
        console.error(error);
        return false;
    }
}

async function GetEmployeesAsync() {
    try {
        const response = await fetch(employeesApiEndpoint, {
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
            toastr.error("Error loading employees");

            return;
        }

        const employees = await response.json();

        BuildEmployeesDataTable(employees);
    }
    catch (error) {
        toastr.error("Error loading employees");

        console.error(error);
    }
}

function BuildEmployeesDataTable(employees) {
    $('#tblEmployees').DataTable({
        data: employees,
        columns: [
            { data: "employeeID", className: "dt-body-left" },
            { data: "firstName", className: "dt-body-left" },
            { data: "lastName", className: "dt-body-left" },
            { data: "positionTitle", className: "dt-body-left" },
            { data: "dateHired", className: "dt-body-left" },
            {
                data: null,
                className: "dt-body-center editor-edit",
                defaultContent: '<i class="fa fa-pencil" style="cursor: pointer;" title="Edit Employee"></i>',
                orderable: false
            },
            {
                data: null,
                className: "dt-body-center editor-delete",
                defaultContent: '<i class="fa fa-trash" style="cursor: pointer;" title="Delete Employee"></i>',
                orderable: false
            }
        ],
        order: [[2, "asc"], [1, "asc"]],
        columnDefs: [
            {
                targets: [0],
                visible: false,
                searchable: false
            },
            {
                targets: [4],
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
            localStorage.setItem('tblEmployees', JSON.stringify(oData));
        },
        stateLoadCallback: function () {
            return JSON.parse(localStorage.getItem('tblEmployees'));
        }
    });

    // New record link click event
    $("a.editor-create").on('click', function (e) {
        e.preventDefault();

        $('#divEditEmployeeDialog').dialog('open');

        $("#txtFirstName").blur();
    });

    // Edit record icon click event
    $("#tblEmployees").on('click', 'td.editor-edit', function (e) {
        const row = $(this).closest('tr');
        const data = $("#tblEmployees").DataTable().row(row).data();

        e.preventDefault();

        $("#hdnEmployeeID").val(data['employeeID']);
        $("#txtFirstName").val(data['firstName']);
        $("#txtLastName").val(data['lastName']);
        $("#ddlPosition").val(data['positionID']);
        const dateHired = moment(data['dateHired']);
        $("#dpEditDateHired").val(dateHired.isValid() ? dateHired.format('MM/DD/YYYY') : "");

        $("#divEditEmployeeDialog").dialog('open');

        $("#txtFirstName").blur();
    });

    // Delete a record icon click event
    $("#tblEmployees").on('click', 'td.editor-delete', function (e) {
        const row = $(this).closest('tr');
        const data = $("#tblEmployees").DataTable().row(row).data();
        const employee = {
            employeeID: data['employeeID'],
            firstName: data['firstName'],
            lastName: data['lastName'],
            positionID: data['positionID'],
            dateHired: new Date(data['dateHired'])
        };

        e.preventDefault();

        swal({
            title: "Are you sure?",
            text: `Delete Employee: ${employee.firstName} ${employee.lastName}`,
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

                $('#tblEmployees').DataTable().destroy();

                DeleteEmployeeAsync(employee);
            } else {
                swal("Cancelled", "Employee kept", "error");
            }
        });
    });

    HideSpinnerShowTable();
}

function SaveEmployeeEditModal() {
    const dateHired = $("#dpEditDateHired").datepicker("getDate");
    if (!dateHired) {
        toastr.error("Enter a valid Date Hired");
        return;
    }

    if (!$("#ddlPosition").val()) {
        toastr.error("Select a position");
        return;
    }

    ShowSpinnerHideTable();

    $('#tblEmployees').DataTable().destroy();

    SaveEmployeeAsync(dateHired);
}

async function SaveEmployeeAsync(dateHired) {
    const employeeId = $("#hdnEmployeeID").val();
    const firstName = $("#txtFirstName").val();
    const lastName = $("#txtLastName").val();
    const positionId = $("#ddlPosition").val();
    const employee = {
        EmployeeID: employeeId,
        FirstName: firstName,
        LastName: lastName,
        PositionID: positionId,
        DateHired: moment(dateHired).format("YYYY-MM-DD[T]00:00:00")
    };
    const restMethod = employeeId != "" ? "PATCH" : "POST";

    try {
        const response = await fetch(`${employeeApiEndpoint}`, {
            method: restMethod,
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json',
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            global: true,
            dataType: 'json',
            body: JSON.stringify(employee)
        });

        if (!response.ok) {
            toastr.error("Error occurred");

            return;
        }
        else {
            if (employeeId != "") {
                toastr.success("Employee updated");
            }
            else {
                toastr.success("Employee created");
            }
        }

        GetEmployeesAsync();

        CloseEmployeeEditModal();
    }
    catch (error) {
        toastr.error("Error occurred");

        console.error(error);
    }
}

async function DeleteEmployeeAsync(employee) {
    try {
        const response = await fetch(`${employeeApiEndpoint}`, {
            method: 'DELETE',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json',
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            global: true,
            dataType: 'json',
            body: JSON.stringify(employee)
        });

        if (!response.ok) {
            toastr.error("Error occurred");
        }
        else {
            toastr.success("Employee deleted");
        }

        GetEmployeesAsync();
    }
    catch (error) {
        toastr.error("Error occurred");

        console.error(error);
    }
}

function CloseEmployeeEditModal() {
    $("#hdnEmployeeID").val("");
    $("#txtFirstName").val("");
    $("#txtLastName").val("");
    $("#ddlPosition").val("");
    $("#dpEditDateHired").val("");

    $("#divEditEmployeeDialog").dialog('close');
}

function HideSpinnerShowTable() {
    $("#divEmployeesSpinner").hide();
    $("#divCreateEmployee").show();
    $("#tblEmployees").show();
}

function ShowSpinnerHideTable() {
    $("#divEmployeesSpinner").show();    
    $("#divCreateEmployee").hide();
    $("#tblEmployees").hide();
}
