import {
  Component,
  computed,
  signal,
  OnInit
} from '@angular/core';

import {
  Subject,
  combineLatest,
  debounceTime,
  distinctUntilChanged,
  switchMap
} from 'rxjs';

import { AsyncPipe } from '@angular/common';

import { DashboardService }
  from '../../services/dashboard.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [AsyncPipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent
  implements OnInit {

  constructor(
    private dashboardService:
      DashboardService
  ) {}

  searchText = signal('');

  totalProducts = signal(0);

  totalRevenue = signal(0);

  lowStockItems = signal(0);

  dashboardSummary =
    computed(() =>
      `Products: ${this.totalProducts()}
       Revenue: ₹${this.totalRevenue()}`
    );

  private searchSubject =
    new Subject<string>();

  products$ =
    this.searchSubject.pipe(

      debounceTime(500),

      distinctUntilChanged(),

      switchMap(searchTerm =>
        this.dashboardService
          .getProducts(searchTerm))
    );

  ngOnInit(): void {

    const savedSearch =
      sessionStorage
        .getItem('search');

    if (savedSearch) {
      this.searchText.set(savedSearch);

      this.searchSubject
        .next(savedSearch);
    }
    else {
      this.searchSubject
        .next('');
    }

    combineLatest([
      this.dashboardService
        .getDashboardStats(),

      this.dashboardService
        .getLowStockCount()
    ])
    .subscribe(
      ([stats, stock]) => {

        this.totalProducts
          .set(stats.totalProducts);

        this.totalRevenue
          .set(stats.totalRevenue);

        this.lowStockItems
          .set(stock);
      });
  }

  onSearch(
    event: Event
  ): void {

    const value =
      (event.target as HTMLInputElement)
      .value;

    this.searchText.set(value);

    sessionStorage.setItem(
      'search',
      value);

    this.searchSubject
      .next(value);
  }
}