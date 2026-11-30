export default function DashboardLoading() {
    return (
        <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 space-y-8 animate-pulse">
            {/* Title Skeleton */}
            <div className="space-y-2 border-b border-slate-200 pb-5">
                <div className="h-8 w-72 bg-slate-200 rounded" />
                <div className="h-4 w-96 bg-slate-100 rounded" />
            </div>

            {/* KPI Cards Skeleton */}
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5">
                {Array.from({ length: 4 }).map((_, i) => (
                    <div key={i} className="bg-white p-5 rounded-xl border border-slate-200 space-y-3">
                        <div className="h-3 w-20 bg-slate-200 rounded" />
                        <div className="h-7 w-32 bg-slate-300 rounded" />
                        <div className="h-4 w-24 bg-slate-100 rounded" />
                    </div>
                ))}
            </div>

            {/* Dual Charts Skeleton */}
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
                {Array.from({ length: 2 }).map((_, i) => (
                    <div key={i} className="bg-white p-6 rounded-xl border border-slate-200 space-y-4">
                        <div className="h-5 w-48 bg-slate-200 rounded" />
                        <div className="h-3 w-64 bg-slate-100 rounded" />
                        <div className="h-80 w-full bg-slate-100 rounded-lg" />
                    </div>
                ))}
            </div>

            {/* Recent Orders Table Skeleton */}
            <div className="bg-white p-6 rounded-xl border border-slate-200 space-y-4">
                <div className="h-5 w-44 bg-slate-200 rounded" />
                <div className="space-y-3">
                    <div className="h-7 w-full bg-slate-200 rounded" />
                    {Array.from({ length: 5 }).map((_, i) => (
                        <div key={i} className="h-10 w-full bg-slate-100 rounded" />
                    ))}
                </div>
            </div>
        </main>
    );
}