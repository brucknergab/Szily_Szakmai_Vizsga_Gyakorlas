import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GameService } from './services/game';
import { Game } from './models/game.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class AppComponent implements OnInit {
  games: Game[] = [];
  errorMessage: string = '';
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
        this.errorMessage = '';
      },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errorMessage = 'Nem sikerült csatlakozni a szerverhez (hálózati hiba).';
        } else if (typeof err.error === 'string') {
          this.errorMessage = err.error;
        } else if (err.error && err.error.detail) {
          this.errorMessage = err.error.detail;
        } else {
          this.errorMessage = 'Hiba az adatok betöltésekor!';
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
        this.errorMessage = '';
      },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errorMessage = 'Nem sikerült csatlakozni a szerverhez (hálózati hiba).';
        } else if (typeof err.error === 'string') {
          this.errorMessage = err.error;
        } else if (err.error && err.error.detail) {
          this.errorMessage = err.error.detail;
        } else {
          this.errorMessage = `Nincs játék ezzel az ID-val: ${this.searchId}`;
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
        this.errorMessage = '';
      },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errorMessage = 'Nem sikerült csatlakozni a szerverhez (hálózati hiba).';
        } else if (typeof err.error === 'string') {
          this.errorMessage = err.error;
        } else if (err.error && err.error.detail) {
          this.errorMessage = err.error.detail;
        } else {
          this.errorMessage = `Nincs ilyen kategóriájú játék: ${this.searchTipusId}`;
        }
        this.games = [];
      }
    });
  }
}