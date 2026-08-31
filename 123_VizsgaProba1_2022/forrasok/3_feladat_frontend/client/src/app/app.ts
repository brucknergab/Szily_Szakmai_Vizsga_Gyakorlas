import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
// import { ApiService } from './services/service';
// import { Item } from './models/model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule], // Angular beépített modulok be vannak készítve (ngModel, ngFor)
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  
  // Változók a feladatokhoz
  // items: Item[] = [];
  errorMessage: string = '';
  // searchId: number | null = null;
  // searchName: string = '';

  // constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    // Ide írhatod azokat a metódusokat, amiknek az oldal betöltésekor azonnal le kell futniuk.
  }

  // --- VIZSGA SEGÉDLET ---
  // Ide írd meg azokat a metódusokat (pl. loadAll), amik a service-t hívják!
  // Iratkozz fel rájuk (subscribe), mentsd el az adatokat, és kezeld le a hibákat (error ág)!
}
