export type ApplicationStatus = 'Pending' | 'Applied' | 'Interview' | 'Rejected' | 'Offer';

export interface JobApplication {
  id: number;
  company: string;
  position: string;
  status: ApplicationStatus;
  appliedDate: string | null;
  notes: string | null;
}

export type NewJobApplication = Omit<JobApplication, 'id'>;