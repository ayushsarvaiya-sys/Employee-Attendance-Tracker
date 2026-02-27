import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AttendanceService, AttendanceRecordCreate } from '../../services/attendance.service';
import { EmployeeService, Employee } from '../../services/employee.service';

@Component({
  selector: 'app-attendance',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './attendance.component.html'
})
export class AttendanceComponent implements OnInit {
  form!: FormGroup;
  employees: Employee[] = [];
  isSubmitting = false;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private attendanceService: AttendanceService,
    private employeeService: EmployeeService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadEmployees();
  }

  initForm(): void {
    this.form = this.fb.group({
      employeeId: ['', [Validators.required]],
      attendanceDate: ['', [Validators.required]],
      status: ['Present', [Validators.required]],
      hoursWorked: ['', [Validators.required, Validators.min(0), Validators.max(24)]]
    });

    this.form.get('status')?.valueChanges.subscribe((status) => {
      const hoursControl = this.form.get('hoursWorked');
      if (status === 'Absent') {
        hoursControl?.setValue(0);
        hoursControl?.disable();
      } else {
        hoursControl?.enable();
      }
    });
  }

  loadEmployees(): void {
    this.isLoading = true;
    this.employeeService.getAll().subscribe({
      next: (response) => {
        this.employees = response.data;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Failed to load employees';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  submit(): void {
    if (!this.form.valid) {
      this.errorMessage = 'Please fill all required fields correctly';
      this.markFormGroupTouched(this.form);
      return;
    }

    this.isSubmitting = true;
    const formValue = this.form.getRawValue();

    this.attendanceService.create(formValue).subscribe({
      next: () => {
        this.successMessage = 'Attendance recorded successfully';
        this.form.reset({ status: 'Present', hoursWorked: 0 });
        this.isSubmitting = false;
        this.errorMessage = '';
        
        setTimeout(() => {
          this.successMessage = '';
          this.cdr.detectChanges();
        }, 3000);
        
        this.cdr.detectChanges();
      },
      error: (err) => {
        if (err.status === 409) {
          this.errorMessage = 'Attendance already recorded for this employee on this date';
        } else {
          this.errorMessage = err.error?.message || 'Failed to record attendance';
        }
        this.isSubmitting = false;
        this.cdr.detectChanges();
      }
    });
  }

  getFieldError(fieldName: string): string {
    const field = this.form.get(fieldName);
    if (!field || !field.errors || !field.touched) {
      return '';
    }

    const errors = field.errors;
    if (errors['required']) {
      return `${this.formatFieldName(fieldName)} is required`;
    }
    if (errors['min']) {
      return `${this.formatFieldName(fieldName)} must be at least ${errors['min'].min}`;
    }
    if (errors['max']) {
      return `${this.formatFieldName(fieldName)} cannot exceed ${errors['max'].max}`;
    }

    return 'Invalid input';
  }

  private formatFieldName(fieldName: string): string {
    return fieldName.replace(/([A-Z])/g, ' $1').trim().toUpperCase();
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach((key) => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }
}
