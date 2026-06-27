export interface Shift {
  id: number;
  name: string;
  startTime: string;
  endTime: string;
}

export interface GetShiftListResponse {
  items: Shift[];
}