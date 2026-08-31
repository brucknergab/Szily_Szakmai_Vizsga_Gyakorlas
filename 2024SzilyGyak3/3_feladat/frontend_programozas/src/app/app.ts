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

export class App implements OnInit {
  games: Game[] = [];
  errormessage: string = '';
  searchId: number | null = null;
  searchTipusId: string = '';


constructor(private gameService: GameService) { }

ngOnInit(): void {
  this.loadAllGames();
}

loadAllGames(): void {
  this.gameService.getAllGames().subscribe({
    next: (data) => {
      this.games = data;
      this.errormessage = '';
    },
    error: (err) => {
      if (err.error instanceof ProgressEvent) {
        this.errormessage = 'Nem sikerült csatlakozni a szerverhez) hálózati hiba.';
      }
      else {
        this.errormessage = err.err || 'Hiba az adatok betöltésekor!';
      }
      this.games = [];
    }
  });
}

loadGameById(): void {
  if (!this.searchId) return;
  this.gameService.getGameById(this.searchId).subscribe({
    next: (data) => {
      this.games = [data];
      this.errormessage = '';
    },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errormessage = 'Nem sikerült csatlakozni a szerverhez (hálózati hiba).';
        } else if (typeof err.error === 'string') {
          this.errormessage = err.error;
        } else if (err.error && err.error.detail) {
          this.errormessage = err.error.detail;
        } else {
          this.errormessage = `Nincs játék ezzel az ID-val: ${this.searchId}`;
        }
        this.games = [];
      }
    });
}

loadGamesByType(): void {
  if (!this.searchTipusId) return;
  this.gameService.getGamesByType(this.searchTipusId).subscribe({
    next: (data) => {
      this.games = data;
      this.errormessage = '';
    },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errormessage = 'Nem sikerült csatlakozni a szerverhez (hálózati hiba).';
        } else if (typeof err.error === 'string') {
          this.errormessage = err.error;
        } else if (err.error && err.error.detail) {
          this.errormessage = err.error.detail;
        } else {
          this.errormessage = `Nincs ilyen kategóriájú játék: ${this.searchTipusId}`;
        }
        this.games = [];
      }
    });
  }

}