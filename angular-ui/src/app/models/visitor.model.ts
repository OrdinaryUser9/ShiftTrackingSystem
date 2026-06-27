import { VisitorType } from './enums';

export interface Visitor {
  id?: number;
  fullName: string;
  documentName: string;
  visitorType: VisitorType;
  entryTime: string;
  leaveTime: string;
  reportId: number;
}

export interface GetVisitorListResponse {
  items: Visitor[];
}