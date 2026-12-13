import { AfterViewInit, Component, ElementRef, viewChild, effect, inject } from '@angular/core';
import * as echarts from 'echarts/core';
import { LineChart } from 'echarts/charts';
import { GridComponent, TooltipComponent, LegendComponent } from 'echarts/components';
import { CanvasRenderer } from 'echarts/renderers';
import { MonitoringService } from '../core/monitoring.service';

// Register only the parts of ECharts that this chart uses
echarts.use([LineChart, GridComponent, TooltipComponent, LegendComponent, CanvasRenderer]);

@Component({
  selector: 'app-temperature-chart',
  templateUrl: './temperature-chart.html',
  styleUrl: './temperature-chart.scss',
})
export class TemperatureChart implements AfterViewInit {
  private readonly host = viewChild.required<ElementRef<HTMLDivElement>>('chart');
  private readonly monitoring = inject(MonitoringService);
  private chart?: echarts.ECharts;

  constructor() {
    effect(() => {
      const history = this.monitoring.history();
      if (!this.chart) return; // the view is not ready yet

      const series = Object.values(history).map(points => ({
        name: points[0].name,
        type: 'line',
        showSymbol: false,
        data: points.map(p => [new Date(p.timestamp).getTime(),
        p.temperature
        ])
      }));

      this.chart.setOption({
        tooltip: { trigger: 'axis' },
        legend: {},
        series
      });
    });
  }

  ngAfterViewInit(): void {

    this.chart = echarts.init(this.host().nativeElement);

    this.chart.setOption({
      xAxis: { type: 'time' },
      yAxis: { type: 'value', name: '°C', scale: true },
      series: []
    });
    // Re-fit the chart whenever its container changes size
    new ResizeObserver(() => this.chart?.resize()).observe(this.host().nativeElement);
  }
}
