using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;

namespace PhotosLoader
{
    public static class CollectionExtensions
    {

        public static ObservableCollection<T> ToObservableCollection<T>(this IEnumerable<T> enumerableList)
        {
            if (enumerableList != null)
            {
                //create an emtpy observable collection object
                var observableCollection = new ObservableCollection<T>();
                //loop through all the records and add to observable collection object
                foreach (var item in enumerableList)
                    observableCollection.Add(item);
                //return the populated observable collection
                return observableCollection;
            }
            return null;
        }

        public static void AddRange<T>(this ObservableCollection<T> enumerableList, ObservableCollection<T> newItems)
        {
            if (newItems != null)
            {
                foreach (var item in newItems)
                    enumerableList.Add(item);
                //return the populated observable collection
            }
            
        }
    }
}
