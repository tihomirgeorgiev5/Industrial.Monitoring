import { Injectable, signal, inject } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Alarm, MachineSnapshot } from './models';
import { HttpClient} from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class MonitoringService {
    // Latest reading per machine, keyed by machineId
    readonly machines = signal<Record<string, MachineSnapshot>>({});

    private readonly http = inject(HttpClient);

    // Newest alarm first
    readonly alarms = signal<Alarm[]>([]);

    async start(): Promise<void> {
        const history = await firstValueFrom(this.http.get<Alarm[]>('/api/alarms'));
this.alarms.set(history);
        const connection = new signalR.HubConnectionBuilder()
            .withUrl('/hubs/monitoring')
            .withAutomaticReconnect()
            .build();

        //connection.on('telemetry', ...) updates this.machines

        connection.on('telemetry', (s: MachineSnapshot) => {
            this.machines.update(m => ({ ...m, [s.machineId]: s }));
        });

        //connection.on('alarm', ...) updates this.alarms (keep at most 50)

        connection.on('alarm', (a: Alarm) => {
            this.alarms.update(list => [a, ...list].slice(0, 50));
        });

        await connection.start();
    }
}