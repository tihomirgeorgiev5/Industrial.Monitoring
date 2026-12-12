import { AfterViewInit, Component, ElementRef, viewChild } from '@angular/core';
import * as echarts from 'echarts/core';
import { LineChart } from 'echarts/charts';
import { GridComponent, TooltipComponent, LegendComponent } from 'echarts/components';
import { CanvasRenderer } from 'echarts/renderers';

// Register only the parts of ECharts that this chart uses
echarts.use([LineChart, GridComponent, TooltipComponent, LegendComponent, CanvasRenderer])



@Component({
  selector: 'app-temperature-chart',
  templateUrl: './temperature-chart.html',
  styleUrl: './temperature-chart.scss',
})
export class TemperatureChart implements AfterViewInit {
  private readonly host = viewChild.required<ElementRef<HTMLDivElement>>('chart');

  ngAfterViewInit(): void {
    const chart = echarts.init(this.host().nativeElement);

    chart.setOption({
      xAxis: { type: 'time' },
      yAxis: { type: 'value', name: '°C' },
      series: []
    });
    // Re-fit the chart whenever its container changes size
    new ResizeObserver(() => chart.resize()).observe(this.host().nativeElement);
  }
}
