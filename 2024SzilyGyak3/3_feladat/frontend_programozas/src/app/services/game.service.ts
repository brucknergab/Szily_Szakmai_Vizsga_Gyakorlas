import { Game } from "../models/game.model";
import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { map } from "rxjs/operators";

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
            kep: item.kep ? item.kep : 'hianyzo_kep.png',
            leiras: 'Ez egy alap leírás, mert a használt backenden nincs ilyen tulajdonsága a Game-nek.'
        }
    }

    getAllGames(): Observable<Game[]> {
        return this.http.get<any[]>(this.apiUrl).pipe(
            map(data => data.map(item => this.mapToGame(item)))
        );
    }

    //Itt fontos a ` használata, AltGr + 7, máshogy nem megy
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