using System;

namespace ReferenceAnyPath {
    [AttributeUsage(AttributeTargets.Parameter)]
    public class IdAttribute : Attribute {
        public object Value { get; }
        public IdAttribute(object value) => Value = value;
    }
}