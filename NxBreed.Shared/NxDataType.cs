using System;
using System.Collections.Generic;
using System.Text;

namespace NxRebuild.shared
{
    [Flags]
    public enum NxDataType
    {
        root = 0,
        Folder = 1,
        Catalog = 2,

        Cow = 4

    }
}
