export type Challenge = {
  id: number;
  title: string;
  description?: string;
  ownerId: number;
  visibility: string;
  status: string;
  startDate: string;
  endDate: string;
};
