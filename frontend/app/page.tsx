'use client';

import { useState, type ReactNode } from 'react';
import { analyzeDirectory } from './lib/api';
import type { AnalysisResult, FileRecord } from './types';
import styles from './page.module.css';

export default function Home() {
  const [directoryPath, setDirectoryPath] = useState('');
  const [result, setResult] = useState<AnalysisResult | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  async function handleAnalyze() {
    if (!directoryPath.trim()) return;
    setLoading(true);
    setError(null);
    setResult(null);
    try {
      const data = await analyzeDirectory(directoryPath.trim());
      setResult(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'An unexpected error occurred.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className={styles.main}>
      <h1 className={styles.title}>Directory Change Detector</h1>

      <div className={styles.form}>
        <input
          type="text"
          value={directoryPath}
          onChange={e => setDirectoryPath(e.target.value)}
          onKeyDown={e => e.key === 'Enter' && handleAnalyze()}
          placeholder="Enter directory path (e.g. /home/user/documents)"
          className={styles.input}
        />
        <button
          onClick={handleAnalyze}
          disabled={loading || !directoryPath.trim()}
          className={styles.button}
        >
          {loading ? 'Analyzing…' : 'Analyze'}
        </button>
      </div>

      {error && <div className={styles.error}>{error}</div>}

      {result && (
        <div className={styles.results}>
          <p className={styles.meta}>
            <strong>{result.directoryPath}</strong>
            {' · '}
            {new Date(result.analyzedAt).toLocaleString()}
            {' · '}
            {result.totalTrackedFiles} file(s) tracked
          </p>

          {result.isFirstRun ? (
            <div className={styles.firstRun}>
              Initial snapshot taken — {result.totalTrackedFiles} file(s) recorded.
              Run again after making changes to detect them.
            </div>
          ) : (
            <div className={styles.sections}>
              <ResultSection
                title="Added"
                items={result.added}
                renderItem={(f: FileRecord) => (
                  <div key={f.relativePath} className={styles.row}>
                    <span className={styles.path}>{f.relativePath}</span>
                    <span className={`${styles.badge} ${styles.badgeAdded}`}>v{f.version}</span>
                  </div>
                )}
              />
              <ResultSection
                title="Modified"
                items={result.modified}
                renderItem={(f: FileRecord) => (
                  <div key={f.relativePath} className={styles.row}>
                    <span className={styles.path}>{f.relativePath}</span>
                    <span className={`${styles.badge} ${styles.badgeModified}`}>v{f.version}</span>
                  </div>
                )}
              />
              <ResultSection
                title="Deleted"
                items={result.deleted}
                renderItem={(p: string) => (
                  <div key={p} className={styles.row}>
                    <span className={styles.path}>{p}</span>
                  </div>
                )}
              />
            </div>
          )}
        </div>
      )}
    </main>
  );
}

function ResultSection<T>({
  title,
  items,
  renderItem,
}: {
  title: string;
  items: T[];
  renderItem: (item: T) => ReactNode;
}) {
  return (
    <div className={styles.section}>
      <h2 className={styles.sectionTitle}>
        {title} <span className={styles.count}>({items.length})</span>
      </h2>
      {items.length === 0 ? (
        <p className={styles.empty}>No {title.toLowerCase()} files.</p>
      ) : (
        items.map(renderItem)
      )}
    </div>
  );
}
