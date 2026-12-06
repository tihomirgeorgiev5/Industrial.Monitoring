export interface MachineSnapshot {
    machineId: string;
    name: string;
    rpm: number;
    temperature: number;
    pressure: number;
    timestamp: string
}
export interface Alarm {
    id: number;
    machineId: string;
    severity: string;
    sensor: string;
    message: string;
    value: number;
    threshold: number;
    raisedAt: string
}