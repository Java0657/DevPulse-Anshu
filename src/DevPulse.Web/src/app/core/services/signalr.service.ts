import { Injectable, inject, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { AuthService } from './auth.service';
import {
  ContactNotification,
  LiveStats
} from '../models/portfolio.models';

@Injectable({ providedIn: 'root' })
export class SignalrService {
  private readonly auth = inject(AuthService);
  private connection?: signalR.HubConnection;
  private connectionMode: 'none' | 'public' | 'admin' = 'none';

  readonly liveVisitors = signal(0);
  readonly totalSiteVisits = signal(0);
  readonly latestContact = signal<ContactNotification | null>(null);

  async connectPublic(): Promise<void> {
    await this.ensureConnection('public');
  }

  async connectAdmin(): Promise<void> {
    await this.ensureConnection('admin');
    await this.connection?.invoke('JoinAdminGroup');
  }

  async disconnect(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = undefined;
      this.connectionMode = 'none';
    }
  }

  private async ensureConnection(mode: 'public' | 'admin'): Promise<void> {
    const useAuth = mode === 'admin';

    if (
      this.connection?.state === signalR.HubConnectionState.Connected &&
      this.connectionMode === mode
    ) {
      return;
    }

    if (this.connection) {
      await this.connection.stop();
      this.connection = undefined;
    }

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/live', {
        accessTokenFactory: () => (useAuth ? this.auth.getToken() ?? '' : '')
      })
      .withAutomaticReconnect()
      .build();

    this.connection.on('VisitorCountUpdated', (count: number) => {
      this.liveVisitors.set(count);
    });

    this.connection.on('LiveStatsUpdated', (stats: LiveStats) => {
      this.liveVisitors.set(stats.liveVisitors);
      this.totalSiteVisits.set(stats.totalSiteVisits);
    });

    this.connection.on('NewContactMessage', (message: ContactNotification) => {
      this.latestContact.set(message);
    });

    await this.connection.start();
    this.connectionMode = mode;
  }
}
