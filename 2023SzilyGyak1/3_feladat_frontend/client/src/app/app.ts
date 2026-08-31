import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TabletService } from './services/tabletService'
import { Tablet } from './models/tablet.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App {

  tablets: Tablet[] = [];
  errormessage: string = '';
  searchId: number | null = null;
  searchGyarto: string = '';

  isMenuOpen = false;

  toggleMenu(): void {
    this.isMenuOpen = !this.isMenuOpen;
  }


  constructor(private tabletService: TabletService) { }

  loadAllTablets(): void {
    this.tabletService.getAllTablets().subscribe({
      next: (data) => {
        this.tablets = data;
        this.errormessage = '';
      },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errormessage = "Nem sikerült csatlakozni a szerverhez. Hálózati hiba."
        }
        else {
          this.errormessage = "Nincs adat az adatbázisban. (404)"
        }
        this.tablets = [];
      }
    });
  }


  loadAllTabletsByGyarto(): void {
    this.tabletService.getAllByGyarto(this.searchGyarto).subscribe({
      next: (data) => {
        this.tablets = data;
        this.errormessage = '';
      },
      error: (err) => {
        if (err.err instanceof ProgressEvent) {
          this.errormessage = "Nem sikerült csatlakozni a szerverhez."
        }
        else {
          this.errormessage = "Nincs ilyen gyártójú tablet az adatbázisban: ${this.searchGyarto}. (404)"
        }
      }
    });
  }

  loadOneTabletById(): void {
    if (!this.searchId) {
      return
    }
    this.tabletService.getByIdTablet(this.searchId).subscribe({
      next: (data) => {
        this.tablets = [data];
        this.errormessage = '';
      },
      error: (err) => {
        if (err.error instanceof ProgressEvent) {
          this.errormessage = "Nem sikerült a szerverrer való csatlakozás."
        }
        else {
          this.errormessage = "Nem található ezzel az id-val rendelkező rekord az adatbázisban: ${this.searchId}"
        }
        this.tablets = [];
      }
    });
  }

}