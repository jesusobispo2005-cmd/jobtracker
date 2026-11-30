import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { JobApplication, NewJobApplication } from './job-application.model';

@Injectable({ providedIn: 'root' })
export class JobApplicationService {
  private readonly http = inject(HttpClient);
  private readonly url = 'http://localhost:5287/api/JobApplications';

  getAll(): Observable<JobApplication[]> {
    return this.http.get<JobApplication[]>(this.url);
  }

  create(item: NewJobApplication): Observable<JobApplication> {
    return this.http.post<JobApplication>(this.url, item);
  }

  update(item: JobApplication): Observable<void> {
    return this.http.put<void>(`${this.url}/${item.id}`, item);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}