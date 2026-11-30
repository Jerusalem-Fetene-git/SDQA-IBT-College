import React from "react";

export class ErrorBoundary extends React.Component {
    constructor(props) {
        super(props);
        this.state = { hasError: false, error: null };
    }

    static getDerivedStateFromError(error) {
        return { hasError: true, error };
    }

    componentDidCatch(error, errorInfo) {
        console.error("ErrorBoundary caught error:", error, errorInfo);
    }

    render() {
        if (this.state.hasError) {
            return (
                <div className="p-8 bg-red-50 border border-red-200 rounded-2xl text-center my-10 max-w-lg mx-auto">
                    <h3 className="text-xl font-bold text-red-700">?? Application Error</h3>
                    <p className="text-sm text-red-500 mt-2">{this.state.error?.message || "Something went wrong in this section."}</p>
                    <button
                        onClick={() => window.location.reload()}
                        className="mt-6 bg-red-600 text-white px-6 py-2.5 rounded-xl text-sm font-semibold hover:bg-red-700 transition"
                    >
                        Reload Application
                    </button>
                </div>
            );
        }
        return this.props.children;
    }
}