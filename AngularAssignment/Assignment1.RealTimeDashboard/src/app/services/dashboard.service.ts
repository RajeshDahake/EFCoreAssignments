import { Injectable } from '@angular/core';
import { Observable, of, delay } from 'rxjs';

import { Product } from '../models/product.model';
import { DashboardStats } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private readonly products: Product[] = [
    {
      id: 1,
      name: 'iPhone 17',
      category: 'Mobile',
      price: 90000
    },
    {
      id: 2,
      name: 'Samsung S25',
      category: 'Mobile',
      price: 85000
    },
    {
      id: 3,
      name: 'MacBook Air',
      category: 'Laptop',
      price: 120000
    },
    {
      id: 4,
      name: 'Dell XPS',
      category: 'Laptop',
      price: 115000
    }
  ];

  getProducts(searchTerm: string)
    : Observable<Product[]> {

    const filteredProducts =
      this.products.filter(product =>
        product.name
          .toLowerCase()
          .includes(
            searchTerm.toLowerCase()
          ));

    return of(filteredProducts)
      .pipe(delay(500));
  }

  getDashboardStats()
    : Observable<DashboardStats> {

    return of({
      totalProducts: 120,
      totalRevenue: 450000,
      lowStockItems: 12
    }).pipe(delay(1000));
  }

  getLowStockCount()
    : Observable<number> {

    return of(12)
      .pipe(delay(800));
  }
}