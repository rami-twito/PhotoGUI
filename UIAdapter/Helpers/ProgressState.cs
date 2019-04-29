using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UIAdapter.Helpers
{
    public class ProgressState
    {
        public ProgressState(int CurrentItemIndex, int ItemsCount)
        {
            this.CurrentItemIndex = CurrentItemIndex;
            this.ItemsCount = ItemsCount;
        }
        public int CurrentItemIndex { get; set; }
        public int ItemsCount { get; set; }
    }
}
