using System;
using System.Globalization;

namespace Saraff.TwainX.Extensions {

    internal static class ValueConverter {

        internal static T ConvertTo<T>(object value) {
            if(value == null) {
                if(default(T) == null) {
                    return default(T);
                }
                throw new InvalidCastException($"Cannot convert a null value to {typeof(T).FullName}.");
            }

            if(value is T typed) {
                return typed;
            }

            var _targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            if(_targetType.IsEnum) {
                if(value is string _text) {
                    return (T)Enum.Parse(_targetType,_text,true);
                }
                var _raw = Convert.ChangeType(value is Enum _enum ? (object)_enum : value,Enum.GetUnderlyingType(_targetType),CultureInfo.InvariantCulture);
                return (T)Enum.ToObject(_targetType,_raw);
            }

            if(value is IConvertible && typeof(IConvertible).IsAssignableFrom(_targetType)) {
                return (T)Convert.ChangeType(value,_targetType,CultureInfo.InvariantCulture);
            }

            try {
                return (T)value;
            } catch(InvalidCastException ex) {
                throw new InvalidCastException($"Cannot convert a value of type {value.GetType().FullName} to {typeof(T).FullName}.",ex);
            }
        }
    }
}
