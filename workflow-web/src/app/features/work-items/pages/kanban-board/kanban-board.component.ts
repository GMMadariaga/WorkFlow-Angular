import { Component, OnInit, inject, signal, computed, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { CdkDragDrop, DragDropModule, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatChipsModule } from '@angular/material/chips';
import { WorkItemService } from '../../services/work-item.service';
import {
  KANBAN_COLUMNS,
  PRIORITY_CONFIG,
  Priority,
  WorkItemStatus,
  WorkItemSummary
} from '@app/core/models/index';
import { AuthService } from '@app/core/auth/auth.service';

@Component({
  selector: 'app-kanban-board',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    DragDropModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    MatProgressBarModule,
    MatTooltipModule,
    MatChipsModule,
  ],
  templateUrl: './kanban-board.component.html',
  styleUrl: './kanban-board.component.scss'
})
export class KanbanBoardComponent implements OnInit {
  // Input from parent (route param via withComponentInputBinding)
  readonly id = input.required<string>();

  private readonly workItemService = inject(WorkItemService);
  private readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);

  readonly columns = KANBAN_COLUMNS;
  readonly priorityConfig = PRIORITY_CONFIG;
  readonly priorities: Priority[] = ['Low', 'Medium', 'High', 'Critical'];
  readonly today = new Date().toISOString();

  readonly loading = signal(true);
  readonly allItems = signal<WorkItemSummary[]>([]);
  readonly searchTerm = signal('');
  readonly filterPriority = signal<Priority | null>(null);
  readonly showCreateForm = signal(false);
  readonly creating = signal(false);

  // Computed: items grouped by status, with search/priority filter applied
  readonly itemsByStatus = computed(() => {
    const term = this.searchTerm().toLowerCase();
    const priority = this.filterPriority();

    const filtered = this.allItems().filter(item => {
      const matchSearch = !term ||
        item.title.toLowerCase().includes(term) ||
        (item.assigneeName?.toLowerCase().includes(term) ?? false);
      const matchPriority = !priority || item.priority === priority;
      return matchSearch && matchPriority;
    });

    return Object.fromEntries(
      this.columns.map(col => [
        col.status,
        filtered.filter(i => i.status === col.status)
      ])
    ) as Record<WorkItemStatus, WorkItemSummary[]>;
  });

  readonly createForm = this.fb.group({
    title:       ['', [Validators.required, Validators.maxLength(200)]],
    description: [''],
    priority:    ['Medium' as Priority, Validators.required],
  });

  ngOnInit(): void {
    this.loadItems();
  }

  loadItems(): void {
    this.loading.set(true);
    this.workItemService.searchWorkItems(this.id()).subscribe({
      next: items => { this.allItems.set(items); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  // ─── Kanban Drag & Drop ───────────────────────────────────────────────────

  drop(event: CdkDragDrop<WorkItemSummary[]>, targetStatus: WorkItemStatus): void {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
      return;
    }

    const item = event.previousContainer.data[event.previousIndex];

    // Optimistic update: move immediately in UI
    transferArrayItem(
      event.previousContainer.data,
      event.container.data,
      event.previousIndex,
      event.currentIndex
    );

    const originalStatus = item.status;
    item.status = targetStatus;

    // Sync with backend
    this.workItemService.moveWorkItem(this.id(), item.id, { newStatus: targetStatus })
      .subscribe({
        error: () => {
          // Rollback on failure
          item.status = originalStatus;
          transferArrayItem(
            event.container.data,
            event.previousContainer.data,
            event.currentIndex,
            event.previousIndex
          );
        }
      });
  }

  getColumnIds(): string[] {
    return this.columns.map(c => c.status);
  }

  // ─── Create Work Item ─────────────────────────────────────────────────────

  onCreateItem(): void {
    if (this.createForm.invalid) return;

    this.creating.set(true);
    const { title, description, priority } = this.createForm.getRawValue();

    this.workItemService.createWorkItem(this.id(), {
      title: title!,
      description: description ?? undefined,
      priority: (priority ?? 'Medium') as Priority,
    }).subscribe({
      next: () => {
        this.createForm.reset({ priority: 'Medium' });
        this.showCreateForm.set(false);
        this.creating.set(false);
        this.loadItems();
      },
      error: () => this.creating.set(false)
    });
  }
}
