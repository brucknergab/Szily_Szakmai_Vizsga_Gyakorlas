import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  // Állítsd be a megfelelő Backend API végpontot (portot)
  private apiUrl = 'http://localhost:5000/api/';

  constructor(private http: HttpClient) { }

  // --- VIZSGA SEGÉDLET ---
  // Ide írd meg a lekérdezéseket (pl. getAll, getById stb.)!
  // Ne felejtsd el az Observable visszatérési típusokat és a megfelelő HttpClient hívásokat!
}
