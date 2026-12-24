using System.ComponentModel;

namespace OutWit.Common.Tests.Mock
{
    /// <summary>
    /// Holds two fields of handlers, and neither is named as the event is: nothing says which one to raise.
    /// </summary>
    public class ViewModelWithUnnamedHandlerFields : INotifyPropertyChanged
    {
        #region Fields

        private PropertyChangedEventHandler? m_first;

        private PropertyChangedEventHandler? m_second;

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler? PropertyChanged
        {
            add { m_first += value; m_second += value; }
            remove { m_first -= value; m_second -= value; }
        }

        #endregion
    }
}
