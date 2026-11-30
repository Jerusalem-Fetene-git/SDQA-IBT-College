export default function Loading() {
  return (
    <div className="max-w-5xl mx-auto p-6 space-y-6">
      <div className="h-8 w-44 bg-slate-200 rounded animate-pulse" />
      <div className="border border-slate-200 rounded-lg p-4 bg-white space-y-3">
        {/* Table header skeleton */}
        <div className="h-6 w-full bg-slate-200 rounded animate-pulse" />
        {/* 5 row skeletons matching the page size */}
        {Array.from({ length: 5 }).map((_, i) => (
          <div key={i} className="h-10 w-full bg-slate-100 rounded animate-pulse" />
        ))}
      </div>
    </div>
  );
}