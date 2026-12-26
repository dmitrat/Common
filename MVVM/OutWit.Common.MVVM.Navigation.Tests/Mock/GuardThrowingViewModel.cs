using System;
using System.Threading;
using System.Threading.Tasks;
using OutWit.Common.MVVM.Navigation.Interfaces;
using OutWit.Common.MVVM.Navigation.Model;

namespace OutWit.Common.MVVM.Navigation.Tests.Mock
{
    /// <summary>
    /// A view model that breaks when it is asked whether it may be shown.
    /// </summary>
    public sealed class GuardThrowingViewModel : INavigationGuard, IDisposable
    {
        #region INavigationGuard

        public Task<bool> CanNavigateToAsync(NavigationContext context, CancellationToken cancellation)
        {
            throw new InvalidOperationException("the target broke");
        }

        public Task<bool> CanNavigateFromAsync(NavigationContext context, CancellationToken cancellation)
        {
            return Task.FromResult(true);
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            Disposed++;
        }

        #endregion

        #region Properties

        public static int Disposed { get; set; }

        #endregion
    }
}
