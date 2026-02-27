import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { EmployeeService, EmployeeCreate, Employee } from '../../services/employee.service';
import { PolicyService, Policy } from '../../services/policy.service';

@Component({
  selector: 'app-employee',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './employee.component.html'
})
export class EmployeeComponent implements OnInit {
  form!: FormGroup;
  employees: Employee[] = [];
  policies: Policy[] = [];
  isSubmitting = false;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private employeeService: EmployeeService,
    private policyService: PolicyService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.initForm();
    this.loadPolicies();
    this.loadEmployees();
  }

  initForm() {
    this.form = this.fb.group({
      firstName: ['', [Validators.required, Validators.minLength(2)]],
      lastName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      policyId: [0, [Validators.required, Validators.min(1)]]
    });
  }

  loadPolicies() {
    this.policyService.getAll().subscribe({
      next: (response) => {
        this.policies = response.data;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Failed to load policies';
      }
    });
  }

  loadEmployees() {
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
      }
    });
  }

  submit() {
    if (!this.form.valid) {
      this.errorMessage = 'Please fill in all required fields correctly';
      this.markFormGroupTouched(this.form);
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.employeeService.create(this.form.value).subscribe({
      next: () => {
        this.successMessage = 'Employee created successfully!';
        this.form.reset({ policyId: 0 });
        this.loadEmployees();
        this.isSubmitting = false;
        setTimeout(() => {
          this.successMessage = '';
        }, 3000);
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'Failed to create employee';
        this.isSubmitting = false;
        this.cdr.detectChanges();
      }
    });
  }

  getFieldError(fieldName: string): string {
    const control = this.form.get(fieldName);
    if (!control || !control.errors || !control.touched) {
      return '';
    }

    if (control.errors['required']) {
      return `${this.formatFieldName(fieldName)} is required`;
    }
    if (control.errors['minlength']) {
      return `${this.formatFieldName(fieldName)} must be at least ${control.errors['minlength'].requiredLength} characters`;
    }
    if (control.errors['email']) {
      return 'Please enter a valid email address';
    }
    if (control.errors['min']) {
      return `${this.formatFieldName(fieldName)} is required`;
    }
    return '';
  }

  private formatFieldName(name: string): string {
    return name.replace(/([A-Z])/g, ' $1').trim().charAt(0).toUpperCase() + name.slice(1);
  }

  private markFormGroupTouched(formGroup: FormGroup) {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      if (control) {
        control.markAsTouched();
      }
    });
  }

  onReset() {
    this.form.reset({ policyId: 0 });
    this.errorMessage = '';
    this.successMessage = '';
  }
}
