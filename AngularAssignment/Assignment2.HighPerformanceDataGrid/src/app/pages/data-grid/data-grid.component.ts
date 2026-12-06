import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  signal
} from '@angular/core';

import { takeUntilDestroyed }
from '@angular/core/rxjs-interop';

import { EmployeeService }
from '../../services/employee.service';

import { Employee }
from '../../models/employee.model';

import { ScrollingModule }
from '@angular/cdk/scrolling';

@Component({
  selector: 'app-data-grid',

  standalone: true,

  imports: [
    ScrollingModule
  ],

  templateUrl:
    './data-grid.component.html',

  styleUrl:
    './data-grid.component.css',

  changeDetection:
    ChangeDetectionStrategy.OnPush
})
export class DataGridComponent {

  constructor(
    private employeeService:
      EmployeeService,

    private destroyRef:
      DestroyRef
  ) {}

  employees =
    signal<Employee[]>([]);

  pageNumber = 1;

  pageSize = 100;

  ngOnInit(): void {

    this.loadData();
  }

  loadData(): void {

    this.employeeService

      .getEmployees(
        this.pageNumber,
        this.pageSize)

      .pipe(
        takeUntilDestroyed(
          this.destroyRef)
      )

      .subscribe(response => {

        this.employees
          .set(response);
      });
  }

  sortByName(): void {

    const sorted =
      [...this.employees()]
      .sort((a, b) =>
        a.name.localeCompare(
          b.name));

    this.employees.set(sorted);
  }

  toggleSelection(
    employee: Employee
  ): void {

    employee.isSelected =
      !employee.isSelected;

    this.employees.set(
      [...this.employees()]);
  }

  updateSalary(
    employee: Employee,
    event: Event
  ): void {

    employee.salary =
      Number(
        (event.target as HTMLInputElement)
          .value);

    this.employees.set(
      [...this.employees()]);
  }

  nextPage(): void {

    this.pageNumber++;

    this.loadData();
  }

  previousPage(): void {

    if (this.pageNumber > 1)
    {
      this.pageNumber--;

      this.loadData();
    }
  }
}