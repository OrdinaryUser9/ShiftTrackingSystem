export interface User {
  id: number;
  fullName: string;
  username: string;
  email: string;
  badgeCode: string;
}

export interface GetUserListResponse {
  items: User[];
}