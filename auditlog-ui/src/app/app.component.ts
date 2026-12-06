import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  AuditLog,
  AuditLogService,
  CreateAuditLogRequest,
  AuditChainVerification
} from './services/audit-log.service';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  auditLogs: AuditLog[] = [];
  errorMessage = '';
  successMessage = '';
  isLoading = false;
  isSaving = false;
  pageNumber = 1;
pageSize = 5;
hasNextPage = false;

  newAuditLog: CreateAuditLogRequest = {
    eventType: '',
    actorId: '',
    resourceType: '',
    resourceId: '',
    payload: ''
  };

  verificationResult: AuditChainVerification | null = null;
isVerifying = false;



  constructor(private auditLogService: AuditLogService) {}

  ngOnInit(): void {
    this.loadAuditLogs();
  }



  loadAuditLogs(): void {
  this.isLoading = true;
  this.errorMessage = '';

  this.auditLogService.getAuditLogs(this.pageNumber, this.pageSize).subscribe({
    next: records => {
      this.auditLogs = records;
      this.hasNextPage = records.length === this.pageSize;
      this.isLoading = false;
    },
    error: error => {
      this.errorMessage =
        'Unable to load audit records. Check that the API is running.';
      this.isLoading = false;
      console.error(error);
    }
  });
}

nextPage(): void {
  if (this.hasNextPage) {
    this.pageNumber++;
    this.loadAuditLogs();
  }
}

previousPage(): void {
  if (this.pageNumber > 1) {
    this.pageNumber--;
    this.loadAuditLogs();
  }
}

  archiveAuditLog(id: number): void {
  this.errorMessage = '';
  this.successMessage = '';

  this.auditLogService.archiveAuditLog(id).subscribe({
    next: () => {
      this.successMessage = `Audit record ${id} archived successfully.`;
      this.loadAuditLogs();
    },
    error: error => {
      this.errorMessage =
        error.error?.message || 'Failed to archive audit record.';
    }
  });
}

  exportAuditLogs(): void {
  this.auditLogService.exportAuditLogs().subscribe({
    next: (data) => {
      const json = JSON.stringify(data, null, 2);
      const blob = new Blob([json], { type: 'application/json' });
      const url = window.URL.createObjectURL(blob);

      const link = document.createElement('a');
      link.href = url;
      link.download = 'audit-logs-export.json';
      link.click();

      window.URL.revokeObjectURL(url);
    },
    error: (error) => {
      console.error('Export failed:', error);
    }
  });
}
  
redactAuditLog(id: number) {
  this.auditLogService.redactAuditLog(id).subscribe({
    next: () => {
      this.successMessage = `Audit record ${id} redacted successfully.`;
      this.loadAuditLogs();
    },
    error: (error) => {
      this.errorMessage = error.error?.message || 'Failed to redact audit record.';
    }
  });
}



verifyAuditChain(): void {
  this.errorMessage = '';
  this.successMessage = '';
  this.verificationResult = null;
  this.isVerifying = true;

  this.auditLogService.verifyAuditChain().subscribe({
    next: result => {
      this.verificationResult = result;
      this.isVerifying = false;
    },
    error: error => {
      this.errorMessage = 'Unable to verify the audit chain.';
      this.isVerifying = false;
      console.error(error);
    }
  });
}
  createAuditLog(): void {
    this.errorMessage = '';
    this.successMessage = '';
    this.isSaving = true;

    this.auditLogService.createAuditLog(this.newAuditLog).subscribe({
      next: () => {
        this.successMessage = 'Audit record created successfully.';
        this.newAuditLog = {
          eventType: '',
          actorId: '',
          resourceType: '',
          resourceId: '',
          payload: ''
        };
        this.isSaving = false;
        this.loadAuditLogs();
      },
      error: error => {
        this.errorMessage =
          'Unable to create audit record. Check the API response.';
        this.isSaving = false;
        console.error(error);
      }
    });
  }
}