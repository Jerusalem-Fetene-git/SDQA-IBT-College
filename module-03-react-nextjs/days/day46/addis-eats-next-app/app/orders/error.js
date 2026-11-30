"use client";

export default function DashboardError({ error, reset }) {
    return (
        <main className="max-w-2xl mx-auto px-4 py-16 text-center">
            <div className="bg-white border border-rose-200 shadow-sm rounded-2xl p-8 space-y-5">
                <div className="mx-auto w-12 h-12 rounded-full bg-rose-100 text-rose-600 flex items-center justify-center text-xl font-bold">
                    ??
                </div>
                <div className="space-y-2">
                    <h2 className="text-xl font-bold text-slate-900">Unable to Load Dashboard Data</h2>
                    <p className="text-sm text-slate-600">
                        {error?.message || "A network or database connection interruption occurred while fetching analytics."}
                    </p>
                </div>
                <div>
                    <button
                        onClick={() => reset()}
                        className="inline-flex items-center px-4 py-2 text-sm font-semibold text-white bg-rose-600 hover:bg-rose-700 rounded-lg shadow-sm transition-colors"
                    >
                        Retry Dashboard
                    </button>
                </div>
            </div>
        </main>
    );
}