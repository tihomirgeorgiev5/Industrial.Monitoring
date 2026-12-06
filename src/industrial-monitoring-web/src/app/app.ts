import { Component, OnInit, computed, inject } from '@angular/core';
import { MonitoringService } from './core/monitoring.service';

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {

  private readonly monitoring = inject(MonitoringService);

  // Convert the machines dictionary to an array for @for
  protected readonly machines = computed(() => Object.values(this.monitoring.machines()));

  ngOnInit(): void {
    void this.monitoring.start();
  }
}


