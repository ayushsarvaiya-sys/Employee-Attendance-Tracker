import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AttendanceService, DailyAttendanceReport } from '../../services/attendance.service';

@Component({
  selector: 'app-report',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './report.component.html'
})
export class ReportComponent implements OnInit {
  form!: FormGroup;
  reportData: DailyAttendanceReport[] = [];
  isLoading = false;
  isSubmitting = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private attendanceService: AttendanceService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.initForm();
  }

  initForm(): void {
    const today = this.formatDate(new Date());
    this.form = this.fb.group({
      selectedDate: [today, [Validators.required]]
    });
  }

  formatDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  loadReport(): void {
    if (!this.form.valid) {
      this.errorMessage = 'Please select a date';
      return;
    }

    this.isSubmitting = true;
    const selectedDate = this.form.get('selectedDate')?.value;

    this.attendanceService.getDailyReport(selectedDate).subscribe({
      next: (response) => {
        this.reportData = response.data;
        this.isSubmitting = false;
        this.errorMessage = '';

        if (this.reportData.length === 0) {
          this.successMessage = 'No attendance records found for the selected date';
        } else {
          this.successMessage = `Report loaded successfully. ${this.reportData.length} record(s) found.`;
        }

        setTimeout(() => {
          this.successMessage = '';
          this.cdr.detectChanges();
        }, 3000);

        this.cdr.detectChanges();
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'Failed to load report';
        this.isSubmitting = false;
        this.cdr.detectChanges();
      }
    });
  }

  getTotalPresent(): number {
    return this.reportData.filter(r => r.status === 'Present' || r.status === 'ShortHours').length;
  }

  getTotalAbsent(): number {
    return this.reportData.filter(r => r.status === 'Absent').length;
  }

  getTotalShortHours(): number {
    return this.reportData.filter(r => r.status === 'ShortHours').length;
  }

  getTotalViolations(): number {
    return this.reportData.filter(r => r.dailyFlag === 'PolicyViolation').length;
  }

  getStatusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'present':
        return 'status-present';
      case 'absent':
        return 'status-absent';
      case 'shorthours':
        return 'status-shorthours';
      default:
        return '';
    }
  }

  getFlagClass(flag: string): string {
    return flag === 'PolicyViolation' ? 'flag-violation' : 'flag-ok';
  }
}
