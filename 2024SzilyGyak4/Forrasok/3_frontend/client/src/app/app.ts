import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GameService } from './services/game.service';
import { Game } from './models/game.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App {

  games: Game[] = [];
  errormessage: string = '';
  searchId: number | null = null;
  searchTipusId: string = '';

  isMenuOpen = false;

  toggleMenu(): void {
    this.isMenuOpen = !this.isMenuOpen;
  }


  constructor(private gameService: GameService) { }

  loadAllGames(): void {
    this.gameService.getAllGames().subscribe({
      next: (data) => {
        this.games = data;
        this.errormessage = "";
      },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errormessage = "Nem sikerült csatlakozni a szerverhez, hálózati hiba."
        }
        else{
          this.errormessage = "Hiba az adatok betöltésekor (404)"
        }
        this.games = [];
      }
    })
  }

  loadAllTypesofGames(): void {
        if (!this.searchTipusId) {
          return
        }
    this.gameService.getAllTypesofGames(this.searchTipusId).subscribe({
      next: (data) => {
        this.games = data;
        this.errormessage = "";
      },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errormessage = "Nem sikerült csatlakozni a szerverhez, hálózati hiba."
        }
        else{
          this.errormessage = `Nincs ilyen nevű játék: ${this.searchTipusId}  (404)`
        }
        this.games = [];
      }
    })
  }
  

  loadGameById(): void {
        if (!this.searchId) {
          return
        }
      this.gameService.getGameById(this.searchId).subscribe({
        next: (data) => {
          this.games = [data];
          this.errormessage = '';
        },
        error: (err) => {
          if (err.error instanceof ProgressEvent) {
            this.errormessage = "Nem sikerült csatlakozni a szerverhez, hálózati hiba."
          }
          else{
            this.errormessage = `Nem található ilyen ID-val rendelkező: ${this.searchId}  (404)`
          }
          this.games = [];
        }
      })
    }

}