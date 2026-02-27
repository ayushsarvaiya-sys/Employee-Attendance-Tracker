import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AttendanceRecord {
  id: number;
  employeeId: number;
  employeeFullName: string;
  attendanceDate: string;
  status: string;
  hoursWorked: number;
  createdAt: string;
}

export interface AttendanceRecordCreate {
  employeeId: number;
  attendanceDate: string;
  status: string;
  hoursWorked: number;
}

export interface DailyAttendanceReport {
  employeeId: number;
  fullName: string;
  policyName: string;
  minDailyHours: number;
  attendanceDate: string;
  status: string;
  hoursWorked: number;
  dailyFlag: string;
}

export interface ApiResponse<T> {
  statusCode: number;
  message: string;
  data: T;
}

@Injectable({
  providedIn: 'root'
})
export class AttendanceService {
  private apiUrl = 'https://localhost:7175/api/AttendanceRecords';
  private reportUrl = 'https://localhost:7175/api/Reports';

  constructor(private http: HttpClient) {}

  create(record: AttendanceRecordCreate): Observable<ApiResponse<AttendanceRecord>> {
    return this.http.post<ApiResponse<AttendanceRecord>>(this.apiUrl, record);
  }

  getDailyReport(date: string): Observable<ApiResponse<DailyAttendanceReport[]>> {
    return this.http.get<ApiResponse<DailyAttendanceReport[]>>(`${this.reportUrl}/daily-attendance?date=${date}`);
  }
}
