import { MatCardModule } from '@angular/material/card';
import { Component, OnInit, computed, inject } from '@angular/core';
import { MonitoringService } from './core/monitoring.service';
import { DatePipe } from '@angular/common';
import { MachineSnapshot } from './core/models';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatTableModule } from '@angular/material/table';
import { TemperatureChart } from './temperature-chart/temperature-chart';


@Component({
  selector: 'app-root',
  imports: [DatePipe, MatCardModule, MatToolbarModule, MatTableModule, TemperatureChart],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {

  private readonly monitoring = inject(MonitoringService);

  // Convert the machines dictionary to an array for @for
  protected readonly machines = computed(() => Object.values(this.monitoring.machines()));

  protected readonly alarms = this.monitoring.alarms;

  protected status(m: MachineSnapshot): 'ok' | 'warning' | 'critical' {
    if (m.temperature >= 95 || m.pressure >= 9.5 || m.rpm >= 3700) {
      return 'critical';
    } else if (m.temperature >= 85 || m.pressure >= 8 || m.rpm >= 3300) {
      return 'warning';
    } else {
      return 'ok';
    }
  }

  protected readonly alarmColumns = ['raisedAt', 'machineId', 'severity', 'message'];

  ngOnInit(): void {
    void this.monitoring.start();
  }
}


