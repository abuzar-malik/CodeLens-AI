export function getSeverityBadgeClasses(severity: string): string {
  switch (severity.toLowerCase()) {
    case 'critical':
      return 'bg-rose-500/20 text-rose-300 border-rose-500/40';
    case 'high':
      return 'bg-orange-500/20 text-orange-300 border-orange-500/40';
    case 'medium':
      return 'bg-amber-500/20 text-amber-300 border-amber-500/40';
    case 'low':
      return 'bg-sky-500/20 text-sky-300 border-sky-500/40';
    default:
      return 'bg-slate-500/20 text-slate-300 border-slate-500/40';
  }
}

export function getScoreColorClasses(score: number): string {
  if (score >= 85) return 'text-emerald-400 border-emerald-500/40 bg-emerald-500/10';
  if (score >= 60) return 'text-amber-300 border-amber-500/40 bg-amber-500/10';
  return 'text-rose-400 border-rose-500/40 bg-rose-500/10';
}

export function formatUtcDate(isoString: string): string {
  const date = new Date(isoString);
  if (Number.isNaN(date.getTime())) {
    return isoString;
  }
  return date.toLocaleString(undefined, {
    dateStyle: 'medium',
    timeStyle: 'short',
  });
}
