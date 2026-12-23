$(document).ready(() => {
    WireEventsToElements();
    GetEmployeesAsync();
});

function WireEventsToElements() {
    $(() => {
        $("#divEditEmployeeDialog").show();

        $("#divEditEmployeeDialog").dialog({
            draggable: false,
            autoOpen: false,
            title: 'Edit Employee',
            maxWidth: 600,
            maxHeight: 500,
            width: 600,
            height: 'auto'
        });
    });

    $("#editDateHired").datepicker();
}

async function GetEmployeesAsync() {
    const urlGetEmployees = $("#divEmployees").data("getEmployeesUrl");

    try {
        const response = await fetch(urlGetEmployees, {
            method: 'GET',
            headers: {
                'Accept': 'application/json'
            }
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
        columnDefs: [
            {
                targets: [0],
                visible: false,
                searchable: false
            },
            {
                targets: [4],
                render: DataTable.render.moment('YYYY-MM-DDTHH:mm:ss', 'MM/DD/YYYY')
            }
        ],
        order: [[2, "asc"], [1, "asc"]],
        stateSave: true,
        stateSaveCallback: function (settings, data) {
            localStorage.setItem('tblEmployees', JSON.stringify(data));
        },
        stateLoadCallback: function () {
            return JSON.parse(localStorage.getItem('tblEmployees'));
        }
    });

    // Event handlers for Edit and Delete icons
    $('#tblEmployees').on('click', 'td.editor-edit', function (e) {
        const row = $(this).closest('tr');
        const data = $('#tblEmployees').DataTable().row(row).data();

        e.preventDefault();

        $("#hdnEmployeeID").val(data['employeeID']);
        $("#editFirstName").val(data['firstName']);
        $("#editLastName").val(data['lastName']);
        $("#editPositionTitle").val(data['positionTitle']);
        $("#editDateHired").val(new Date(data['dateHired']).toLocaleDateString("en-US"));

        $('#divEditEmployeeDialog').dialog('open');

        $("#editFirstName").blur();
    });

    $('#tblEmployees').on('click', 'td.editor-delete', function (e) {
        const row = $(this).closest('tr');
        const data = $('#tblEmployees').DataTable().row(row).data();
        const employee = {
            employeeID: data['employeeID'],
            firstName: data['firstName'],
            lastName: data['lastName'],
            positionTitle: data['positionTitle'],
            dateHired: new Date(data['dateHired'])
        };

        e.preventDefault();

        swal({
            title: "Are you sure?",
            text: `Delete Employee: ${employee.firstName} ${employee.lastName}`,
            icon: "warning",
            buttons: [
                'Yes',
                'No'
            ],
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

    $('#divEmployeesSpinner').hide();
    $('#tblEmployees').show();
}

function ShowSpinnerHideTable() {
    $('#tblEmployees').hide();
    $('#divEmployeesSpinner').show();
}

function HideSpinnerShowTable() {
    $('#divEmployeesSpinner').hide();
    $('#tblEmployees').show();
}

function SaveEmployeeEditModal() {
    ShowSpinnerHideTable();

    $('#tblEmployees').DataTable().destroy();

    SaveEmployeeAsync();
}

async function SaveEmployeeAsync() {
    const employeeId = $("#hdnEmployeeID").val();
    const firstName = $("#editFirstName").val();
    const lastName = $("#editLastName").val();
    const positionTitle = $("#editPositionTitle").val();
    const dateHiredString = $("#editDateHired").val();
    const dateHiredParse = Date.parse(dateHiredString);
    const dateHired = new Date(dateHiredParse);

    const employee = {
        employeeID: employeeId,
        firstName: firstName,
        lastName: lastName,
        positionTitle: positionTitle,
        dateHired: dateHired
    };

    try {
        const response = await fetch('/api/EmployeeAPI/Employee', {
            method: 'PATCH',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            },
            body: JSON.stringify(employee)
        });

        if (!response.ok) {
            toastr.error("Error occurred");
            GetEmployeesAsync();
            return;
        }

        toastr.success("Employee updated");
        CloseEmployeeEditModal();
        GetEmployeesAsync();
    }
    catch (error) {
        toastr.error("Error occurred");
        console.error(error);
        GetEmployeesAsync();
    }
}

async function DeleteEmployeeAsync(employee) {
    try {
        const response = await fetch('/api/EmployeeAPI/Employee', {
            method: 'DELETE',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            },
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
        GetEmployeesAsync();
    }
}

function CloseEmployeeEditModal() {
    $("#hdnEmployeeID").val("");
    $("#editFirstName").val("");
    $("#editLastName").val("");
    $("#editPositionTitle").val("");
    $("#editDateHired").val("");

    $('#divEditEmployeeDialog').dialog('close');
}
