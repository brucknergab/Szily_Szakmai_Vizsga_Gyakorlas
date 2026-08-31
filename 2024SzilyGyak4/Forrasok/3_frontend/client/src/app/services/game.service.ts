import { Game } from "../models/game.model";
import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";

@Injectable({
    providedIn: 'root'
})
export class GameService {

    private apiUrl = 'http://localhost:5177/api/Game';

    constructor(private http: HttpClient) { }

    getAllGames(): Observable<Game[]> {
        return this.http.get<any[]>(this.apiUrl);
    }

    getAllTypesofGames(tipus_id: string): Observable<Game[]> {
        return this.http.get<any[]>(`${this.apiUrl}/Tipus_id?tipus_id=${tipus_id}`);
    }

    getGameById(id: number): Observable<Game> {
        return this.http.get<any>(`${this.apiUrl}/id?id=${id}`);
    }

}