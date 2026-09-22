using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace COORDINATION
{
    public class NOTIFIABLE : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public void Signale_Changement([CallerMemberName] string P_Nom=null)
        {
            if (PropertyChanged != null) PropertyChanged.Invoke(this, new PropertyChangedEventArgs(P_Nom));
        }
    }
}
 