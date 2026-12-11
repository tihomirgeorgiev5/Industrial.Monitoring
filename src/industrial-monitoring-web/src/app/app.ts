import { MatCardModule} from '@angular/material/card';
import { Component, OnInit, computed, inject } from '@angular/core';
import { MonitoringService } from './core/monitoring.service';
import { DatePipe } from '@angular/common';


@Component({
  selector: 'app-root',
  imports: [DatePipe, MatCardModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {

  private readonly monitoring = inject(MonitoringService);

  // Convert the machines dictionary to an array for @for
  protected readonly machines = computed(() => Object.values(this.monitoring.machines()));

  protected readonly alarms = this.monitoring.alarms;

  ngOnInit(): void {
    void this.monitoring.start();
  }
}


