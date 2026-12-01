/* Этот файл является частью библиотеки Saraff.Twain.Extensions
 * © SARAFF SOFTWARE (Кирножицкий Андрей), 2017.
 * Saraff.Twain.Extensions - свободная программа: вы можете перераспространять ее и/или
 * изменять ее на условиях Меньшей Стандартной общественной лицензии GNU в том виде,
 * в каком она была опубликована Фондом свободного программного обеспечения;
 * либо версии 3 лицензии, либо (по вашему выбору) любой более поздней
 * версии.
 * Saraff.Twain.Extensions распространяется в надежде, что она будет полезной,
 * но БЕЗО ВСЯКИХ ГАРАНТИЙ; даже без неявной гарантии ТОВАРНОГО ВИДА
 * или ПРИГОДНОСТИ ДЛЯ ОПРЕДЕЛЕННЫХ ЦЕЛЕЙ. Подробнее см. в Меньшей Стандартной
 * общественной лицензии GNU.
 * Вы должны были получить копию Меньшей Стандартной общественной лицензии GNU
 * вместе с этой программой. Если это не так, см.
 * <http://www.gnu.org/licenses/>.)
 * 
 * This file is part of Saraff.Twain.Extensions.
 * © SARAFF SOFTWARE (Kirnazhytski Andrei), 2017.
 * Saraff.Twain.Extensions is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Lesser General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * Saraff.Twain.Extensions is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Lesser General Public License for more details.
 * You should have received a copy of the GNU Lesser General Public License
 * along with Saraff.Twain.Extensions. If not, see <http://www.gnu.org/licenses/>.
 * 
 * PLEASE SEND EMAIL TO:  twain@saraff.ru.
 */
using System;
using System.Globalization;

namespace Saraff.Twain.Extensions {

    internal static class Twain32EnumerationExtension {

        internal static Twain32.Enumeration ToEnumeration(this object value) {
            if(value == null) {
                return null;
            }
            if(value is Twain32.Enumeration _enumeration) {
                return _enumeration;
            }
            if(value is Twain32.Range _range) {
                return Twain32.Enumeration.FromRange(_range);
            }
            if(value is object[] _array) {
                return Twain32.Enumeration.FromArray(_array);
            }
            if(value is string _string) {
                return Twain32.Enumeration.CreateEnumeration(new object[] { _string },0,0);
            }
            if(value is ValueType _valueType) {
                return Twain32.Enumeration.FromOneValue(_valueType);
            }
            return null;
        }

        internal static Twain32.Enumeration ToEnumeration<T>(this object value) {
            var _enumeration = value.ToEnumeration();
            if(_enumeration == null) {
                return null;
            }
            var _items = new object[_enumeration.Count];
            for(var i = 0; i<_enumeration.Count; i++) {
                _items[i]=ConvertValue<T>(_enumeration[i]);
            }
            return Twain32.Enumeration.CreateEnumeration(_items,_enumeration.CurrentIndex,_enumeration.DefaultIndex);
        }

        internal static T ToValue<T>(this object value) => ConvertValue<T>(value);

        private static T ConvertValue<T>(object value) {
            if(value == null) {
                throw new InvalidOperationException("The capability value is null.");
            }
            var _type = typeof(T);
            var _targetType = Nullable.GetUnderlyingType(_type) ?? _type;
            if(_targetType == value.GetType()) {
                return (T)value;
            }
            if(_targetType.IsEnum) {
                if(value is string _text) {
                    return (T)Enum.Parse(_targetType,_text,true);
                }
                return (T)Enum.ToObject(_targetType,value);
            }
            if(_targetType == typeof(string)) {
                return (T)(object)Convert.ToString(value,CultureInfo.InvariantCulture);
            }
            return (T)Convert.ChangeType(value,_targetType,CultureInfo.InvariantCulture);
        }
    }
}
