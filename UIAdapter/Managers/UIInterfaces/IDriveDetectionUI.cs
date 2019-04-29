using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UIAdapter.Managers.UIInterfaces
{
    public interface IDriveDetectionUI
    {
        void OnDriveArraived(object sender, DriveDetectorEventArgs e);
        void OnDriveRemoved(object sender, DriveDetectorEventArgs e);

    }
}
