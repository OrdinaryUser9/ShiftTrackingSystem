import { ReportStatus } from './enums';
import { Visitor } from './visitor.model';
import { Handover } from './handover.model';

export interface Report {
  id?: number;
  reportDate: string;
  creatorId: number;
  note: string;
  status: ReportStatus;
  shiftId: number;
  visitors?: Visitor[];
  handover?: Handover;
}

export interface GetReportListResponse {
  items: Report[];
}

export interface CreateReportRequest {
  note: string;
  creatorId: number;
  shiftId: number;
  status: ReportStatus;
  reportDate: string;
}