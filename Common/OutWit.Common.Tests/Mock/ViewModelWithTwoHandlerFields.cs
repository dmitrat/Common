using System.ComponentModel;

namespace OutWit.Common.Tests.Mock
{
    /// <summary>
    /// Holds two fields of handlers of the same type, and only one of them is the event's.
    /// </summary>
    public class ViewModelWithTwoHandlerFields : INotifyPropertyChanged
    {
        #region Events

        public event PropertyChangedEventHandler? ChildPropertyChanged;

        public event PropertyChangedEventHandler? PropertyChanged;

        #endregion
    }
}
