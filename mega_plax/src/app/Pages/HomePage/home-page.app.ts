import { Component, computed, signal, OnInit, inject } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { ButtonRed } from '../Component/shared/button-red/button-red';

import { ApiResponse } from '../../models/api-responses';

import { ProductionService } from '../../Core/production.services';

interface ProductionRecord {
  date: Date;
  units: number;
}

@Component({
  selector: 'app-home-page',
  imports: [ DecimalPipe],
  templateUrl: './home-page.app.html',
  styleUrl: './home-page.app.css',
})

export class HomePage implements OnInit {

  private productionService = inject(ProductionService);

  // Production of the last 5 days (sample values)

  readonly production = signal<ProductionRecord[]>([]);

 

  private readonly dayFormat = new Intl.DateTimeFormat('es-DO', { weekday: 'short' });

  private readonly dateFormat = new Intl.DateTimeFormat('es-DO', {
    day: '2-digit',
    month: 'short',
  });



  readonly total = computed(() =>
    this.production().reduce((sum, r) => sum + r.units, 0),
  );




  readonly average = computed(() => {
    const data = this.production();
    return data.length ? Math.round(this.total() / data.length) : 0;
  });




  readonly bestDay = computed(() =>
    this.production().reduce((best, r) => (r.units > best.units ? r : best)),
  );




  // Y axis ceiling, rounded up to multiples of 500
  readonly ceiling = computed(() => {
    const max = Math.max(...this.production().map((r) => r.units));
    return Math.max(500, Math.ceil(max / 500) * 500);
  });




  // Y axis ticks: 0%, 25%, 50%, 75% and 100%
  readonly ticks = computed(() =>
    [0, 25, 50, 75, 100].map((percentage) => ({
      percentage,
      value: Math.round((this.ceiling() * percentage) / 100),
    })),
  );



  readonly bars = computed(() => {

    const ceiling = this.ceiling();
    const best = this.bestDay();

    return this.production().map((r) => ({
      day: this.dayFormat.format(r.date),
      date: this.dateFormat.format(r.date),
      units: r.units,
      height: (r.units / ceiling) * 100,
      isBest: r === best,
    }));

  });


 
  /*
  simulateData(): void {

    const values = Array.from({ length: 5 }, () =>
      Math.round(1000 + Math.random() * 1000),
    );
    this.production.set(this.generateData(values));

  }

  */




  
  private generateData(values: number[]): ProductionRecord[] {
    const today = new Date();
    return values.map((units, i) => {
      const date = new Date(today);
      date.setDate(today.getDate() - (values.length - 1 - i));
      return { date, units };
    });
  }
  

  ngOnInit(): void {
    this.loadLastFiveDays();
  }

  loadLastFiveDays(): void {
    this.productionService.getLastFiveDays().subscribe({

      next: (response) => {
        if (response.success) {
          this.production.set(
            this.generateData(response.data)
          );
        }
      },

      error: (error) => {
        console.error('Error al obtener las producciones:', error);
      }

    });
  }


  

}