import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  ViewChild,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common'; // Import class DatePipe for formatting dates
import { NgxPaginationModule } from 'ngx-pagination';
import { ConfirmationDialogComponent } from '../../shared-components/confirmation-dialog/confirmation-dialog.component';
import { Employee } from '../../Interfaces/employee.interface'; // from interface component
import { EmployeesService } from '../../services/employees.service'; // for employeesService object in the constructor
import { List } from '../../Interfaces/list.interface';
import { DepartmentsService } from '../../services/departments.service';
import { LookupsService } from '../../services/lookups.service';
import { LookupMajorCodes } from '../../enums/lookup.enums';
@Component({
  //component , pipe , directive , service , module
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NgxPaginationModule,
    NgxPaginationModule,
    ConfirmationDialogComponent,
  ],
  providers: [DatePipe], // Add DatePipe to the providers array (dependency injection)
  selector: 'app-employees',
  styleUrl: './employees.component.css',
  templateUrl: './employees.component.html',
})
export class EmployeesComponent {
  constructor(
    private _dataPipe: DatePipe,
    private _employeesService: EmployeesService,
    private _departmentsService: DepartmentsService,
    private _lookupsService: LookupsService,
    private _cdr: ChangeDetectorRef,
  ) {
    // Inject DatePipe from constructor (object of DatePipe class)
    // used in loadEmployeeForm method to format the date to yyyy-mm-dd format
    // this.loadPositionList();
    // this.loadEmployees();
  }
  ngOnInit() {
    this.loadPositionList();
    this.loadEmployees();
    this.checkRole();
  }
  // ngOnDestroy() {
  //   // when you use other component the (things run the back you can't see it will be end)

  // }
  @ViewChild('closeBtn') closeBtn: ElementRef | undefined;

  // show confirmation dialog
  showConfirmationDialog: boolean = false;
  employeeIdToBeDeleted: number | null = null;

  deleteDialogTitle: string = 'Employee Delete Confirmation';
  deleteDialogBody: string = 'Are you sure you want to delete this employee !?';

  //paginationConfig configure
  paginationConfig = {
    itemsPerPage: 5, // number of items to display per page
    currentPage: 1, // current page number (changeable by user)
    totalItems: 0, // total number of items in the list
  };

  actionButtonsDisabled: boolean = false;

  // define the columns for the employees table (array of strings)
  employeesTableColumns: string[] = [
    'Name',
    'Position',
    'BirthDate',
    'Status',
    'Email',
    'Salary',
    'Department',
    'Manager',
  ];

  // mock data for employees table (array of objects) // got removed
  employees: Employee[] = [];
  employeeForm: FormGroup = new FormGroup({
    id: new FormControl(null),
    firstName: new FormControl(null, [Validators.required]),
    lastName: new FormControl(null, [Validators.required]),
    birthDate: new FormControl(null, [Validators.required]),
    email: new FormControl(null, [Validators.required, Validators.email]),
    salary: new FormControl(null),
    phoneNumber: new FormControl(null, [Validators.required]),
    startDate: new FormControl(null, [Validators.required]),
    endDate: new FormControl(null),
    departmentId: new FormControl(null),
    positionId: new FormControl(null),
    managerId: new FormControl(null),
    isActive: new FormControl(false, [Validators.required]),
  });

  searchEmployeeForm: FormGroup = new FormGroup({
    name: new FormControl(null),
    positionId: new FormControl(null),
    isActive: new FormControl(null),
  });
  departments: List[] = [];

  positions: List[] = [];

  mangers: List[] = [];

  employeeStatus = [
    { value: null, name: 'Select Status' },
    { value: true, name: 'Active' },
    { value: false, name: 'Inactive' },
  ];

  checkRole() {
    let role = localStorage.getItem('role');

    if (role?.toUpperCase() !== 'ADMIN' && role?.toUpperCase() !== 'HR') {
      this.actionButtonsDisabled = true;
    }
  }
  loadSaveDialog(empId?: number) {
    this.resetForm();
    this.loadManagersList(empId);
    this.loadDepartmentsList();
    this.loadPositionList();
  }
  loadPositionList() {
    this.positions = [{ id: null, name: 'Select Position' }];
    this._lookupsService.byMajorCode(LookupMajorCodes.EmployeePosition).subscribe({
      next: (res: any) => {
        if (res?.length > 0) {
          res.forEach((x: any) => {
            let position: List = { id: x.id, name: x.name };
            this.positions.push(position);
          });
          this._cdr.markForCheck();
        }
      },
      error: (err: any) => {
        alert(err.error?.message ?? err.error ?? err.message ?? 'Unexpected Http Error');
      },
    });
  }
  loadDepartmentsList() {
    this.departments = [{ id: null, name: 'Select Manager' }];
    this._departmentsService.list().subscribe({
      next: (res: any) => {
        if (res?.length > 0) {
          res.forEach((x: any) => {
            let department: List = { id: x.id, name: x.name };
            this.departments.push(department);
          });
          this._cdr.markForCheck();
        }
      },
      error: (err: any) => {
        alert(err.error?.message ?? err.error ?? err.message ?? 'Unexpected Http Error');
      },
    });
  }

  loadManagersList(empId?: number) {
    this.mangers = [{ id: null, name: 'Select Manager' }];
    this._employeesService.managersList(empId).subscribe({
      next: (res: any) => {
        if (res?.length > 0) {
          res.forEach((x: any) => {
            let manager: List = { id: x.id, name: x.name };
            this.mangers.push(manager);
          });
          this._cdr.markForCheck();
        }
      },
      error: (err: any) => {
        alert(err.error?.message ?? err.error ?? err.message ?? 'Unexpected Http Error');
      },
    });
  }
  // Method to take the data from the back end (async)
  loadEmployees() {
    this.employees = [];

    let searchObj = {
      name: this.searchEmployeeForm.value.name,
      positionId: this.searchEmployeeForm.value.positionId,
      isActive: this.searchEmployeeForm.value.isActive,
    };
    this._employeesService.getByCriteria(searchObj).subscribe({
      // successful
      next: (res: any) => {
        if (res?.length > 0) {
          // not null
          res.forEach((x: any) => {
            let employee: Employee = {
              id: x.id,
              firstName: x.firstName,
              lastName: x.lastName,
              phoneNumber: x.phoneNumber,
              birthDate: x.birthDate,
              isActive: x.isActive,
              startDate: x.startDate,
              endDate: x.endDate,
              positionId: x.positionId,
              positionName: x.positionName,
              departmentId: x.departmentId,
              departmentName: x.departmentName,
              managerId: x.managerId,
              managerName: x.managerName,
              userId: x.userId,
              email: x.email,
              salary: x.salary,
            };

            this.employees.push(employee);
          });
          this._cdr.markForCheck();
        } else {
        }
      },
      // faller
      error: (err: any) => {
        alert(err.error?.message ?? err.error ?? err.message ?? 'Unexpected Http Error');
      },
    });
  }
  saveEmployee() {
    let emp: Employee = {
      // id: (this.employees[this.employees.length - 1]?.id ?? 0) + 1, // Assuming new employee, id will be generated by backend
      id: this.employeeForm.value.id ?? 0,
      firstName: this.employeeForm.value.firstName,
      lastName: this.employeeForm.value.lastName,
      birthDate: this.employeeForm.value.birthDate,
      email: this.employeeForm.value.email,
      salary: this.employeeForm.value.salary, // even if null, it will be handled by backend
      startDate: this.employeeForm.value.startDate,
      endDate: this.employeeForm.value.endDate,
      isActive: this.employeeForm.value.isActive,
      phoneNumber: this.employeeForm.value.phoneNumber,
      positionId: this.employeeForm.value.positionId,
      // positionName:
      //   this.positions.find((p) => p.id === this.employeeForm.value.positionId)?.name ?? '',
      departmentId: this.employeeForm.value.departmentId,
      // departmentName: this.departments.find((d) => d.id === this.employeeForm.value.departmentId)
      //   ?.name,
      managerId: this.employeeForm.value.managerId,
      // managerName: this.mangers.find((m) => m.id === this.employeeForm.value.managerId)?.name,

      userId: 0, // Assuming new employee, userId will be generated by backend
    };
    if (!this.employeeForm.value.id) {
      // add employee -- create employee
      this._employeesService.create(emp).subscribe({
        next: (res: any) => {
          this.loadEmployees();
          this.closeBtn?.nativeElement.click();
          this.resetForm();
        },
        // faller
        error: (err: any) => {
          alert(err.error?.message ?? err.error ?? err.message ?? 'Unexpected Http Error');
        },
      });
      // Modal will be closed automatically -- #closeBtn is used to close the modal after saving the employee
      this.closeBtn?.nativeElement.click(); // line 11
      // // Reset the form after saving
      this.resetForm();
    } else {
      // update employee
      this._employeesService.update(emp).subscribe({
        next: (res: any) => {
          this.loadEmployees();
          this.closeBtn?.nativeElement.click();
          this.resetForm();
        },
        // faller
        error: (err: any) => {
          alert(err.error?.message ?? err.error ?? err.message ?? 'Unexpected Http Error');
        },
      });

      //#region old-way
      // let index = this.employees.findIndex((x) => x.id === this.employeeForm.value.id);

      // this.employees[index].firstName = this.employeeForm.value.firstName;
      // this.employees[index].lastName = this.employeeForm.value.lastName;
      // this.employees[index].birthDate = this.employeeForm.value.birthDate;
      // this.employees[index].email = this.employeeForm.value.email;
      // this.employees[index].salary = this.employeeForm.value.salary;
      // this.employees[index].startDate = this.employeeForm.value.startDate;
      // this.employees[index].endDate = this.employeeForm.value.endDate;
      // this.employees[index].isActive = this.employeeForm.value.isActive;
      // this.employees[index].phoneNumber = this.employeeForm.value.phoneNumber;
      // this.employees[index].positionId = this.employeeForm.value.positionId;
      // this.employees[index].positionName =
      //   this.positions.find((p) => p.id === this.employeeForm.value.positionId)?.name ?? '';
      // this.employees[index].departmentId = this.employeeForm.value.departmentId;
      // this.employees[index].departmentName =
      //   this.departments.find((d) => d.id === this.employeeForm.value.departmentId)?.name ?? '';
      // this.employees[index].managerId = this.employeeForm.value.managerId;
      // this.employees[index].managerName =
      //   this.mangers.find((m) => m.id === this.employeeForm.value.managerId)?.name ?? '';

      // // Modal will be closed automatically -- #closeBtn is used to close the modal after saving the employee
      // this.closeBtn?.nativeElement.click(); // line 11
      // // Reset the form after saving
      // this.resetForm();
      //#endregion
    }
  }

  resetForm() {
    this.employeeForm.reset({
      isActive: false, // Reset isActive to false
    });
  }

  loadEmployeeForm(id: number) {
    this.loadSaveDialog(id);
    this._employeesService.getById(id).subscribe({
      next: (employee: any) => {
        if (employee) {
          this.employeeForm.patchValue({
            id: employee.id,
            firstName: employee.firstName,
            lastName: employee.lastName,
            birthDate: this._dataPipe.transform(employee.birthDate, 'yyyy-MM-dd'), // yyyy-mm-dd // calling the method inside the pipe date (loki one method)
            email: employee.email,
            salary: employee.salary,
            startDate: this._dataPipe.transform(employee.startDate, 'yyyy-MM-dd'), // yyyy-mm-dd
            endDate: this._dataPipe.transform(employee.endDate, 'yyyy-MM-dd'), // yyyy-mm-dd
            isActive: employee.isActive,
            phoneNumber: employee.phoneNumber,
            positionId: employee.positionId,
            departmentId: employee.departmentId,
            managerId: employee.managerId,
          });
        }
      },
    });
  }

  removeEmployee() {
    // Way Number 1: Remove employee from the array (mutate the original array)
    //this.employees = this.employees.filter((e) => e.id !== id); // remove employee from filter array (filter method will return new array without the employee with the given id)

    // Way Number 2: splice method to remove employee from the array (mutate the original array)
    // let index = this.employees.findIndex((e) => e.id === this.employeeIdToBeDeleted); // from displayconfirmDialog()
    // if (index !== -1) {
    //   this.employees.splice(index, 1); // remove employee from the array (mutate the original array) // the num 1 to to jump 1 index
    // }

    // Way Number 3 : by EndPoint
    if (!this.employeeIdToBeDeleted) {
      return; // no value so nothing to delete
    }
    this._employeesService.delete(this.employeeIdToBeDeleted).subscribe({
      next: (res) => {
        this.loadEmployees();
      },
      error: (err: any) => {
        alert(err.error?.message ?? err.error ?? err.message ?? 'Unexpected Http Error');
      },
    });
  }

  displayConfirmDialog(id: number) {
    this.employeeIdToBeDeleted = id;
    this.showConfirmationDialog = true;

    setTimeout(() => {
      this.deleteDialogTitle = 'Change After 5 Seconds';

      this._cdr.detectChanges();
    }, 10000);
  }
  // (isConfirmed) parameter should be boolean
  confirmEmployeeDelete(isConfirmed: boolean) {
    if (isConfirmed) {
      this.removeEmployee();
    }
    this.employeeIdToBeDeleted = null; // return null
    this.showConfirmationDialog = false; // remove the dialog
  }

  changePage(page: number) {
    this.paginationConfig.currentPage = page; // update the current page number (page is zero-based index, so we add 1)
  }
}
