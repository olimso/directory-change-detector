import type { Metadata } from 'next';
import './globals.css';

export const metadata: Metadata = {
  title: 'Directory Change Detector',
  description: 'Detect changes in a local directory across runs',
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
