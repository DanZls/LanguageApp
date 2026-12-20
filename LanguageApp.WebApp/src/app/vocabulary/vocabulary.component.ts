import { Component, OnInit, inject, signal } from '@angular/core';

import { EMPTY, firstValueFrom, Observable } from 'rxjs';
import { TranslationBatchItemDto, TranslationUpdateDto } from '../../models/models';
import { AudioService } from '../../services/audio.service';
import { TranslationHttpService } from '../../services/http.service';
import { NotificationService } from '../../services/notification.service';
import { UserSettingsService } from '../../services/user-settings.service';
import { VocabularyBatch } from './vocabulary-batch';

@Component({
  selector: 'app-vocabulary',
  standalone: true,
  templateUrl: './vocabulary.component.html',
  styleUrl: './vocabulary.component.css',
})
export class VocabularyComponent implements OnInit {
  readonly userSettings = inject(UserSettingsService);

  private readonly translationHttpService = inject(TranslationHttpService);
  private readonly audioService = inject(AudioService);
  private readonly notificationService = inject(NotificationService);

  private readonly emptyTranslation: TranslationBatchItemDto = {
    dictionaryName: '',
    translationId: 0,
    term: '',
    termExample: null,
    translation: '',
    translationWordForms: null,
    translationAlternatives: [],
    translationExample: null,
    audio: null,
    lastViewAt: null,
  };

  readonly translation = signal<TranslationBatchItemDto>(this.emptyTranslation);

  // Words are served in batches; the batch is walked locally and refilled from the backend when empty
  private readonly batch = new VocabularyBatch();
  private currentItem: TranslationBatchItemDto | undefined;

  readonly isTermVisible = signal(false);
  readonly isTranslationVisible = signal(false);
  readonly isMarked = signal(false);


  ngOnInit(): void {
    this.loadNextTranslation()
    .then(() => {
      this.isTermVisible.set(true)
    });
  }

  revealTranslation(): void {
    this.isTranslationVisible.set(true);
    if (this.userSettings.autoPlayAudio()) {
      this.playTranslationAudio();
    }
  }

  async markViewed(): Promise<void> {
    this.isTermVisible.set(false);
    this.isTranslationVisible.set(false);
    await firstValueFrom(
      this.updateTranslation(new TranslationUpdateDto({ isViewed: true }))
    );
    this.applyViewed();
    await this.loadNextTranslation();
    this.isTermVisible.set(true);
  }

  async markLearned(): Promise<void> {
    this.isTermVisible.set(false);
    this.isTranslationVisible.set(false);
    await firstValueFrom(
      this.updateTranslation(new TranslationUpdateDto({ isViewed: true, isLearned: true }))
    );
    if (this.currentItem) {
      this.batch.remove(this.currentItem);
    }
    await this.loadNextTranslation();
    this.isTermVisible.set(true);
  }

  async markSkipped(): Promise<void> {
    this.isTermVisible.set(false);
    this.isTranslationVisible.set(false);
    await firstValueFrom(
      this.updateTranslation(new TranslationUpdateDto({ isSkipped: true }))
    );
    if (this.currentItem) {
      this.batch.remove(this.currentItem);
    }
    await this.loadNextTranslation();
    this.isTermVisible.set(true);
  }

  async markMarked(): Promise<void> {
    await firstValueFrom(
      this.updateTranslation(new TranslationUpdateDto({ isMarked: true }))
    );
    this.isMarked.set(true);
    this.notificationService.success('Word marked.', 1500);
  }

  hasTranslationAudio(): boolean {
    return this.audioService.hasAudio(this.translation().audio);
  }

  playTranslationAudio(): void {
    if (!this.hasTranslationAudio()) {
      this.notificationService.warning('No audio available for this translation.', 2200);
      return;
    }

    this.audioService.playBase64Audio(
      this.translation().audio,
      this.userSettings.audioLoudness(),
    );
  }

  private async loadNextTranslation(): Promise<void> {
    const userEmail = this.userSettings.userEmail();
    if (!userEmail) {
      this.notificationService.warning('Please set your account email in Settings.', 5000);
      return;
    }
    if (this.batch.isEmpty) {
      const loaded = await this.loadBatch(userEmail);
      if (!loaded) {
        return;
      }
    }

    const next = this.batch.next();
    if (!next) {
      this.notificationService.error('Failed to load next translation', 5000);
      return;
    }
    this.currentItem = next;
    this.isMarked.set(false);
    this.translation.set({ ...next });
  }

  private async loadBatch(userEmail: string): Promise<boolean> {
    try {
      const items = await firstValueFrom(
        this.translationHttpService.getTranslationBatch(userEmail)
      );
      this.batch.replace(items);
      return true;
    } catch {
      this.notificationService.error('Failed to load next translation', 5000);
      return false;
    }
  }

  private applyViewed(): void {
    if (this.currentItem) {
      this.batch.markViewed(this.currentItem);
    }
  }

  private updateTranslation(translationUpdate: TranslationUpdateDto): Observable<void> {
    translationUpdate.userEmail = this.userSettings.userEmail();
    translationUpdate.dictionaryName = this.translation().dictionaryName;
    translationUpdate.translationId = this.translation().translationId;
    return this.translationHttpService.updateTranslation(translationUpdate);
  }
}
