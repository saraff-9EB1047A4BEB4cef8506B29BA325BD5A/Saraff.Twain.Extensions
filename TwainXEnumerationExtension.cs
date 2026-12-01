/* Этот файл является частью библиотеки Saraff.Twain.Extensions
 * © SARAFF SOFTWARE (Кирножицкий Андрей), 2017.
 * Saraff.TwainX.Extensions - свободная программа: вы можете перераспространять ее и/или
 * изменять ее на условиях Меньшей Стандартной общественной лицензии GNU в том виде,
 * в каком она была опубликована Фондом свободного программного обеспечения;
 * либо версии 3 лицензии, либо (по вашему выбору) любой более поздней
 * версии.
 * Saraff.TwainX.Extensions распространяется в надежде, что она будет полезной,
 * но БЕЗО ВСЯКИХ ГАРАНТИЙ; даже без неявной гарантии ТОВАРНОГО ВИДА
 * или ПРИГОДНОСТИ ДЛЯ ОПРЕДЕЛЕННЫХ ЦЕЛЕЙ. Подробнее см. в Меньшей Стандартной
 * общественной лицензии GNU.
 * Вы должны были получить копию Меньшей Стандартной общественной лицензии GNU
 * вместе с этой программой. Если это не так, см.
 * <http://www.gnu.org/licenses/>.)
 * 
 * This file is part of Saraff.Twain.Extensions.
 * © SARAFF SOFTWARE (Kirnazhytski Andrei), 2017.
 * Saraff.TwainX.Extensions is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Lesser General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * Saraff.TwainX.Extensions is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Lesser General Public License for more details.
 * You should have received a copy of the GNU Lesser General Public License
 * along with Saraff.TwainX.Extensions. If not, see <http://www.gnu.org/licenses/>.
 * 
 * PLEASE SEND EMAIL TO:  twain@saraff.ru.
 */
using System;

namespace Saraff.TwainX.Extensions {

    internal static class TwainXEnumerationExtension {

        internal static TwainX.Enumeration ToEnumeration(this object value) {
            if(value == null) {
                throw new ArgumentNullException(nameof(value));
            }
            if(value is TwainX.Enumeration _enumeration) {
                return _enumeration;
            }
            if(value is TwainX.Range _range) {
                return TwainX.Enumeration.FromRange(_range);
            }
            if(value is Array _array) {
                var _values = new object[_array.Length];
                Array.Copy(_array,_values,_array.Length);
                return TwainX.Enumeration.FromArray(_values);
            }
            if(value is string) {
                return TwainX.Enumeration.CreateEnumeration(new object[] { value },0,0);
            }
            if(value is ValueType) {
                return TwainX.Enumeration.FromOneValue((ValueType)value);
            }
            throw new InvalidCastException($"Cannot convert a value of type {value.GetType().FullName} to {typeof(TwainX.Enumeration).FullName}.");
        }

        internal static TwainX.Enumeration ToEnumeration<T>(this object value) {
            TwainX.Enumeration _val = value.ToEnumeration();
            var _result = new object[_val.Count];
            for(int i = 0; i<_val.Count; i++) {
                _result[i]=ValueConverter.ConvertTo<T>(_val[i]);
            }
            return TwainX.Enumeration.CreateEnumeration(_result,_val.CurrentIndex,_val.DefaultIndex);
        }
    }
}
