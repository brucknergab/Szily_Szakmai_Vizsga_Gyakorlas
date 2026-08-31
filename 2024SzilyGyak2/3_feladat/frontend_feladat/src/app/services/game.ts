import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { Game } from '../models/game.model';

@Injectable({
  providedIn: 'root'
})
export class GameService {
  private apiUrl = 'http://localhost:5027/api/Game';

  constructor(private http: HttpClient) { }

  private mapToGame(item: any): Game {
    return {
      id: item.id,
      nev: item.nev,
      tipus_id: item.tipus_id,
      kep: item.kep ? item.kep : '',
      leiras: 'Lorem ipsum dolor sit amet, consectetur adipisicing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.'
    };
  }

  getAllGames(): Observable<Game[]> {
    return this.http.get<any[]>(this.apiUrl).pipe(
      map(data => data.map(item => this.mapToGame(item)))
    );
  }

  getGameById(id: number): Observable<Game> {
    return this.http.get<any>(`${this.apiUrl}/${id}`).pipe(
      map(item => this.mapToGame(item))
    );
  }

  getGamesByType(tipus_id: string): Observable<Game[]> {
    return this.http.get<any[]>(`${this.apiUrl}/tipus_id/${tipus_id}`).pipe(
      map(data => data.map(item => this.mapToGame(item)))
    );
  }
}