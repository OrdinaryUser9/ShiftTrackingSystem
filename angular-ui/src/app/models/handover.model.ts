import { HandoverStatus } from './enums';

export interface Handover {
  id?: number;
  reportId: number;
  acceptorId: number;
  acceptorNote: string;
  senderId: number;
  senderNote: string;
  status: HandoverStatus;
}

export interface GetHandoverListResponse {
  items: Handover[];
}