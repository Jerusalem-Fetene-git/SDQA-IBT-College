import React, { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useNavigate, useLocation, Link } from "react-router-dom";
import { signupSchema } from "./authSchema";
import { useAuthStore } from "./authStore";

export function Signup() {
    const navigate = useNavigate();
    const location = useLocation();
    const signupAction = useAuthStore((state) => state.signup);
    const [serverError, setServerError] = useState("");

    const from = location.state?.from?.pathname || "/checkout";

    const {
        register,
        handleSubmit,
        formState: { errors, isSubmitting },
    } = useForm({
        resolver: zodResolver(signupSchema),
    });

    const onSubmit = (data) => {
        try {
            setServerError("");
            signupAction(data);
            navigate(from, { replace: true });
        } catch (err) {
            setServerError(err.message);
        }
    };

    return (
        <div className="max-w-md mx-auto bg-white rounded-3xl border border-gray-100 shadow-sm p-8 mt-10">
            <div className="text-center mb-6">
                <h2 className="text-2xl font-black">Create Customer Account</h2>
                <p className="text-sm text-gray-500 mt-1">Register to start ordering with Addis Eats</p>
            </div>

            {serverError && (
                <div className="mb-4 p-3 bg-red-50 text-red-600 text-xs rounded-xl font-medium text-center" role="alert">
                    {serverError}
                </div>
            )}

            <form onSubmit={handleSubmit(onSubmit)} className="space-y-4" noValidate>
                <div>
                    <label className="block text-xs font-bold uppercase text-gray-600 mb-1">Full Name</label>
                    <input
                        {...register("name")}
                        type="text"
                        placeholder="Jerusalem Fetene"
                        className="w-full border border-gray-300 rounded-xl p-3 text-sm outline-none focus:ring-2 focus:ring-orange-500"
                    />
                    {errors.name && <p className="text-red-500 text-xs mt-1" role="alert">{errors.name.message}</p>}
                </div>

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
                    <label className="block text-xs font-bold uppercase text-gray-600 mb-1">Create PIN</label>
                    <input
                        {...register("pin")}
                        type="password"
                        placeholder="••••"
                        className="w-full border border-gray-300 rounded-xl p-3 text-sm outline-none focus:ring-2 focus:ring-orange-500"
                    />
                    {errors.pin && <p className="text-red-500 text-xs mt-1" role="alert">{errors.pin.message}</p>}
                </div>

                <div>
                    <label className="block text-xs font-bold uppercase text-gray-600 mb-1">Confirm PIN</label>
                    <input
                        {...register("confirmPin")}
                        type="password"
                        placeholder="••••"
                        className="w-full border border-gray-300 rounded-xl p-3 text-sm outline-none focus:ring-2 focus:ring-orange-500"
                    />
                    {errors.confirmPin && <p className="text-red-500 text-xs mt-1" role="alert">{errors.confirmPin.message}</p>}
                </div>

                <button
                    type="submit"
                    disabled={isSubmitting}
                    className="w-full bg-orange-600 text-white py-3.5 rounded-xl font-bold hover:bg-orange-700 transition shadow-lg shadow-orange-600/20"
                >
                    Register & Continue
                </button>
            </form>

            <p className="text-center text-sm text-gray-500 mt-6">
                Already have an account?{" "}
                <Link to="/login" className="text-orange-600 font-bold hover:underline">
                    Sign In
                </Link>
            </p>
        </div>
    );
}