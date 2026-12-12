using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace ArchitectApp.Infrastracture
{
    /// <summary>
    /// Static container used to obtain shared dependencies by their contract type.
    /// Intended for infrastructure and bootstrap code only.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        /// <summary>
        /// Registers a service instance under the contract type <typeparamref name="T"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">The service instance is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">A service with the same contract type is already registered.</exception>
        public static void Register<T>(T service) where T : class
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            Type contract = typeof(T);
            if (!Services.TryAdd(contract, service))
            {
                throw new InvalidOperationException(
                    $"Service of type '{contract.FullName}' is already registered.");
            }
        }

        /// <summary>
        /// Removes the service registered under the contract type <typeparamref name="T"/>.
        /// </summary>
        /// <returns><see langword="true"/> if the service was removed; otherwise, <see langword="false"/>.</returns>
        public static bool Unregister<T>() where T : class
        {
            return Services.Remove(typeof(T));
        }

        /// <summary>
        /// Returns the service registered under the contract type <typeparamref name="T"/>.
        /// </summary>
        /// <exception cref="InvalidOperationException">No service is registered for <typeparamref name="T"/>.</exception>
        public static T Resolve<T>() where T : class
        {
            Type contract = typeof(T);
            if (Services.TryGetValue(contract, out object service))
            {
                return (T)service;
            }

            throw new InvalidOperationException(
                $"Service of type '{contract.FullName}' is not registered.");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        [SuppressMessage("ReSharper", "UnusedMember.Local", Justification = "Called by Unity when entering play mode.")]
        private static void Reset()
        {
            Services.Clear();
        }
    }
}
