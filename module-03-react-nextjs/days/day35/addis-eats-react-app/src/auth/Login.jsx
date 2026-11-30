import React, { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useNavigate, useLocation, Link } from "react-router-dom";
import { loginSchema } from "./authSchema";
import { useAuthStore } from "./authStore";

export function Login() {
    const navigate = useNavigate();
    const location = useLocation();
    const loginAction = useAuthStore((state) => state.login);
    const [serverError, setServerError] = useState("");

    const from = location.state?.from?.pathname || "/checkout";

    const {
        register,
        handleSubmit,
        formState: { errors, isSubmitting },
    } = useForm({
        resolver: zodResolver(loginSchema),
    });

    const onSubmit = (data) => {
        try {
            setServerError("");
            loginAction(data);
            navigate(from, { replace: true });
        } catch (err) {
            setServerError(err.message);
        }
    };

    return (
        <div className="max-w-md mx-auto bg-white rounded-3xl border border-gray-100 shadow-sm p-8 mt-10">
            <div className="text-center mb-6">
                <h2 className="text-2xl font-black">Customer Sign In</h2>
                <p className="text-sm text-gray-500 mt-1">Access your account to complete orders</p>
            </div>

            {serverError && (
                <div className="mb-4 p-3 bg-red-50 text-red-600 text-xs rounded-xl font-medium text-center" role="alert">
                    {serverError}
                </div>
            )}

            <form onSubmit={handleSubmit(onSubmit)} className="space-y-4" noValidate>
                <div>
                    <label className="block text-xs font-bold uppercase text-gray-600 mb-1">TeleBirr Phone Number</label>
                    <input
                        {...register("phone")}
                        type="text"
                        placeholder="0926111204"
                        className="w-full border border-gray-300 rounded-xl p-3 text-sm outline-none focus:ring-2 focus:ring-orange-500"
                    />
                    {errors.phone && <p className="text-red-500 text-xs mt-1" role="alert">{errors.phone.message}</p>}
                </div>

                <div>
                    <label className="block text-xs font-bold uppercase text-gray-600 mb-1">Secure PIN</label>
                    <input
                        {...register("pin")}
                        type="password"
                        placeholder="••••"
                        className="w-full border border-gray-300 rounded-xl p-3 text-sm outline-none focus:ring-2 focus:ring-orange-500"
                    />
                    {errors.pin && <p className="text-red-500 text-xs mt-1" role="alert">{errors.pin.message}</p>}
                </div>

                <button
                    type="submit"
                    disabled={isSubmitting}
                    className="w-full bg-orange-600 text-white py-3.5 rounded-xl font-bold hover:bg-orange-700 transition shadow-lg shadow-orange-600/20"
                >
                    Sign In to Account
                </button>
            </form>

            <p className="text-center text-sm text-gray-500 mt-6">
                Don't have an account?{" "}
                <Link to="/signup" className="text-orange-600 font-bold hover:underline">
                    Create Account
                </Link>
            </p>
        </div>
    );
}