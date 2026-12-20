export interface TranslationBatchItemDto {
  dictionaryName: string;
  translationId: number;
  term: string;
  termExample: string | null;
  translation: string;
  translationWordForms: string | null;
  translationAlternatives: string[];
  translationExample: string | null;
  audio: number[] | null;
  lastViewAt: string | null;
}


export class TranslationUpdateDto {
  userEmail: string = '';
  dictionaryName: string = '';
  translationId: number = 0;
  isViewed: boolean | null = null;
  isLearned: boolean | null = null;
  isMarked: boolean | null = null;
  isSkipped: boolean | null = null;

  constructor(init?: Partial<TranslationUpdateDto>) {
    Object.assign(this, init);
  }
}


export type AppTheme = 'light' | 'dark';


export interface UserSettingsDto {
  autoPlayAudio: boolean;
  audioLoudness: number;
  dictionaryName: string;
  vocabularyBatchSize: number;
  successfulAttemptsToLearn: number;
  daysAfterLastLearn: number;
}
