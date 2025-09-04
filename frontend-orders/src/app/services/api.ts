import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private baseUrl = 'http://localhost:5050/api';

  constructor(private http: HttpClient) {}

  getPersons(): Observable<any[]> { return this.http.get<any[]>(`${this.baseUrl}/persons`); }
  getItems():   Observable<any[]> { return this.http.get<any[]>(`${this.baseUrl}/items`); }
  createOrder(order: any): Observable<any> { return this.http.post(`${this.baseUrl}/orders`, order); }
}
