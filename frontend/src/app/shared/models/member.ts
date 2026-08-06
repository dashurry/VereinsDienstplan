export interface Member {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  isAdmin: boolean;
  createdAtUtc: string;
}

export interface UpdateMemberRequest {
  firstName: string;
  lastName: string;
  email: string;
  isAdmin: boolean;
}
