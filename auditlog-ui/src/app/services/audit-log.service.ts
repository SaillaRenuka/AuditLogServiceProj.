import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {  HttpParams } from '@angular/common/http';

export interface AuditLog {
  id: number;
  eventType: string;
  actorId: string;
  resourceType: string;
  resourceId: string;
  payload: string;
  timestamp: string;
  previousHash: string;
  currentHash: string;
  isArchived: boolean;
  archivedAt: string | null;
  isRedacted: boolean;
  payloadHash: string;
  
}

export interface CreateAuditLogRequest {
  eventType: string;
  actorId: string;
  resourceType: string;
  resourceId: string;
  payload: string;
}
export interface AuditChainVerification {
  isValid: boolean;
  failedRecordId: number | null;
  violationType: string | null;
}
@Injectable({
  providedIn: 'root'
})
export class AuditLogService {
  private readonly apiUrl = 'https://localhost:7166/api/AuditLogs';

  constructor(private http: HttpClient) {}

  getAuditLogs(pageNumber: number, pageSize: number): Observable<AuditLog[]> {
  const params = new HttpParams()
    .set('pageNumber', pageNumber)
    .set('pageSize', pageSize);

  return this.http.get<AuditLog[]>(this.apiUrl, { params });
}




  
  verifyAuditChain(): Observable<AuditChainVerification> {
  return this.http.get<AuditChainVerification>(`${this.apiUrl}/verify`);
}

  createAuditLog(request: CreateAuditLogRequest): Observable<AuditLog> {
    return this.http.post<AuditLog>(this.apiUrl, request);
  }
 

  exportAuditLogs(): Observable<any> {
  return this.http.get<any>(`${this.apiUrl}/export`);
}

archiveAuditLog(id: number): Observable<unknown> {
  return this.http.post(`${this.apiUrl}/${id}/archive`, {});
}

  redactAuditLog(id: number) {
  return this.http.post(
    `${this.apiUrl}/${id}/redact`,
    {}
  );
}
}