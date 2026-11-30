import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { ApplicationStatus, JobApplication } from './job-application.model';
import { JobApplicationService } from './job-application.service';

@Component({
  selector: 'app-root',
  imports: [ReactiveFormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  private readonly service = inject(JobApplicationService);
  private readonly fb = inject(FormBuilder);

  readonly statuses: ApplicationStatus[] = ['Pending', 'Applied', 'Interview', 'Rejected', 'Offer'];
  readonly statusLabels: Record<ApplicationStatus, string> = {
    Pending: 'Pendiente',
    Applied: 'Enviada',
    Interview: 'Entrevista',
    Rejected: 'Rechazada',
    Offer: 'Oferta'
  };

  readonly applications = signal<JobApplication[]>([]);
  readonly filter = signal<ApplicationStatus | 'All'>('All');
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly filtered = computed(() => {
    const current = this.filter();
    const list = this.applications();
    return current === 'All' ? list : list.filter(a => a.status === current);
  });

  readonly counts = computed(() => {
    const result: Record<ApplicationStatus, number> = {
      Pending: 0,
      Applied: 0,
      Interview: 0,
      Rejected: 0,
      Offer: 0
    };
    for (const a of this.applications()) {
      result[a.status]++;
    }
    return result;
  });

  readonly form = this.fb.nonNullable.group({
    company: ['', Validators.required],
    position: ['', Validators.required],
    status: ['Applied' as ApplicationStatus],
    appliedDate: [''],
    notes: ['']
  });

  constructor() {
    this.load();
  }

  private load(): void {
    this.service.getAll().subscribe({
      next: items => {
        this.applications.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('No se pudo conectar con la API. ¿Está en marcha?');
        this.loading.set(false);
      }
    });
  }

  add(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    this.service
      .create({
        company: value.company.trim(),
        position: value.position.trim(),
        status: value.status,
        appliedDate: value.appliedDate || null,
        notes: value.notes.trim() || null
      })
      .subscribe({
        next: created => {
          this.applications.update(list => [created, ...list]);
          this.form.reset({ status: 'Applied' });
          this.error.set(null);
        },
        error: () => this.error.set('No se pudo guardar la candidatura.')
      });
  }

  changeStatus(item: JobApplication, event: Event): void {
    const status = (event.target as HTMLSelectElement).value as ApplicationStatus;
    const updated = { ...item, status };
    this.service.update(updated).subscribe({
      next: () =>
        this.applications.update(list => list.map(a => (a.id === item.id ? updated : a))),
      error: () => this.error.set('No se pudo actualizar el estado.')
    });
  }

  remove(item: JobApplication): void {
    if (!confirm(`¿Borrar la candidatura de ${item.company}?`)) {
      return;
    }
    this.service.delete(item.id).subscribe({
      next: () => this.applications.update(list => list.filter(a => a.id !== item.id)),
      error: () => this.error.set('No se pudo borrar la candidatura.')
    });
  }
}