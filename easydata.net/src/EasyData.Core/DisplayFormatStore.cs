using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace EasyData
{
    /// <summary>Describes a named display format.</summary>
    public class DisplayFormatDescriptor
    {
        /// <summary>Initializes a new instance of the <see cref="DisplayFormatDescriptor"/> class.</summary>
        /// <param name="name">The name of the format.</param>
        /// <param name="format">The format, for example <c>{0:d}</c>.</param>
        public DisplayFormatDescriptor(string name, string format)
        {
            Name = name;
            Format = format;
        }

        /// <summary>Gets the name of the format.</summary>
        public string Name { get; }

        /// <summary>Gets or sets the format, for example <c>{0:d}</c>.</summary>
        public string Format {get; set;}

        /// <summary>Gets or sets a value indicating whether this is the default format for its data type.</summary>
        public bool IsDefault { get; set; } = false;
    }

    /// <summary>Stores the named display formats of a model, grouped by data type.</summary>
    public class DisplayFormatStore : IEnumerable<KeyValuePair<DataType, List<DisplayFormatDescriptor>>>
    {
        private readonly Dictionary<DataType, List<DisplayFormatDescriptor>> _dict = new Dictionary<DataType, List<DisplayFormatDescriptor>>();

        /// <summary>Initializes a new empty instance of the <see cref="DisplayFormatStore"/> class.</summary>
        public DisplayFormatStore()
        {        
        }

        /// <summary>Initializes a new instance of the <see cref="DisplayFormatStore"/> class with the specified formats.</summary>
        /// <param name="dict">The formats, by data type.</param>
        public DisplayFormatStore(Dictionary<DataType, List<DisplayFormatDescriptor>> dict)
        {
            foreach (var kv in dict) {
                _dict.Add(kv.Key, kv.Value);
            }
        }

        /// <summary>Adds a format for the data type, or updates the format with the same name.</summary>
        /// <param name="type">The data type.</param>
        /// <param name="name">The name of the format.</param>
        /// <param name="format">The format.</param>
        /// <param name="isDefault">If <c>true</c>, the format becomes the default one for the data type.</param>
        /// <returns>The added or updated format.</returns>
        public DisplayFormatDescriptor AddOrUpdate(DataType type, string name, string format, bool isDefault = false)
        {
            DisplayFormatDescriptor desc;
            if (TryGetFormat(type, name, out desc)) {
                desc.Format = format;
                desc.IsDefault = isDefault;
            }
            else {
                desc = new DisplayFormatDescriptor(name, format);
                desc.IsDefault = isDefault;
                if (_dict.TryGetValue(type, out var formats)) {
                    if (isDefault) {
                        foreach (var fmt in formats) {
                            fmt.IsDefault = false;
                        }
                    }
                    formats.Add(desc);
                }
                else {
                    _dict.Add(type, new List<DisplayFormatDescriptor>() { desc });
                }
            }
               
            return desc;
        }


        /// <summary>Makes the format with the specified name the default one for the data type.</summary>
        /// <param name="type">The data type.</param>
        /// <param name="name">The name of the format.</param>
        public void SetDefault(DataType type, string name)
        {
            if (_dict.TryGetValue(type, out var formats)) {
                foreach (var format in formats) {
                    format.IsDefault = format.Name == name;
                }
            }
        }

        /// <summary>Returns the default format for the data type.</summary>
        /// <param name="type">The data type.</param>
        /// <returns>The default format, or <c>null</c> if there is none.</returns>
        public DisplayFormatDescriptor GetDefault(DataType type)
        {
            if (_dict.TryGetValue(type, out var formats)) {
                return formats.FirstOrDefault(f => f.IsDefault);
            }

            return null;
        }

        /// <summary>Removes the format with the specified name.</summary>
        /// <param name="type">The data type.</param>
        /// <param name="name">The name of the format.</param>
        public void Delete(DataType type, string name)
        {
            if (_dict.TryGetValue(type, out var formats)) {
                formats.RemoveAll(f => f.Name == name);
            }
        }

        /// <summary>Looks for the format with the specified name.</summary>
        /// <param name="type">The data type.</param>
        /// <param name="name">The name of the format.</param>
        /// <param name="desc">The format found, or <c>null</c>.</param>
        /// <returns><c>true</c> if the format is found; otherwise, <c>false</c>.</returns>
        public bool TryGetFormat(DataType type, string name, out DisplayFormatDescriptor desc)
        {
            var formats = _dict.TryGetValue(type, out var fmts) ? fmts : new List<DisplayFormatDescriptor>();
            desc = formats.Find(f => f.Name == name);

            return desc != null;
        }

        /// <summary>Removes all formats.</summary>
        public void Clear()
        {
            _dict.Clear();
        }

        /// <summary>Returns an enumerator over the data types and their formats.</summary>
        public IEnumerator<KeyValuePair<DataType, List<DisplayFormatDescriptor>>> GetEnumerator()
        {
            return _dict.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}

