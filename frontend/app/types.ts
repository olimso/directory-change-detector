export interface FileRecord {
  relativePath: string;
  contentHash: string;
  version: number;
}

export interface AnalysisResult {
  isFirstRun: boolean;
  directoryPath: string;
  analyzedAt: string;
  added: FileRecord[];
  modified: FileRecord[];
  deleted: string[];
  totalTrackedFiles: number;
}
