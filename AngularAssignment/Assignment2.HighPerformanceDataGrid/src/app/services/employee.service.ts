import { Injectable } from '@angular/core';
import { Observable, of, delay } from 'rxjs';
import { Employee } from '../models/employee.model';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {

  getEmployees(
    pageNumber: number,
    pageSize: number
  ): Observable<Employee[]> {

    const employees =
      Array.from(
        { length: 10000 },
        (_, index) => ({
          id: index + 1,
          name: `Employee ${index + 1}`,
          department: 'Technology',
          salary: 30000 + index
        })
      );

    const start =
      (pageNumber - 1) * pageSize;

    return of(
      employees.slice(
        start,
        start + pageSize
      )
    ).pipe(delay(500));
  }
}