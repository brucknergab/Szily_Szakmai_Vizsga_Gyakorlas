import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Tablet } from '../models/tablet.model';

@Injectable({
  providedIn: 'root'
})
export class TabletService {
    
    private apiUrl = 'http://localhost:5086/api/Tablet';
    constructor(private http: HttpClient) { }

    getAllTablets(): Observable<Tablet[]> {
        return this.http.get<any[]>(this.apiUrl);
    }

    getByIdTablet(id: number): Observable<Tablet> {
        return this.http.get<any>(`${this.apiUrl}/${id}`);
    }

    getAllByGyarto(gyarto: string): Observable<Tablet[]> {
        return this.http.get<any[]>(`${this.apiUrl}/gyarto/${gyarto}`);
    }
}