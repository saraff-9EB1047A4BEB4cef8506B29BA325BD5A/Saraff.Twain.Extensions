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
using System.Collections.Generic;

namespace Saraff.Twain.Extensions {

    public sealed class XCapability<T> {

        private XCapability() {
        }

        /// <summary>
        /// Creates the specified a Capability.
        /// </summary>
        /// <param name="ds">The DS.</param>
        /// <param name="cap">The Capability.</param>
        /// <returns></returns>
        public static XCapability<T> Create(XDs ds,TwCap cap) {
            if(ds == null) {
                throw new ArgumentNullException(nameof(ds));
            }
            return new XCapability<T> {
                DataSource=ds,
                CapabilityId=cap
            };
        }

        /// <summary>
        /// Sets the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        public void Set(T value) {
            this.Twain32.SetCap(this.CapabilityId,value);
        }

        /// <summary>
        /// Resets current value of capability to a default value.
        /// </summary>
        public void Reset() {
            this.Twain32.ResetCap(this.CapabilityId);
        }

        /// <summary>
        /// Gets the capability identifier.
        /// </summary>
        /// <value>
        /// The capability identifier.
        /// </value>
        public TwCap CapabilityId {
            get;
            private set;
        }

        /// <summary>
        /// Gets the capability identifier.
        /// </summary>
        /// <value>
        /// The capability identifier.
        /// </value>
        [Obsolete("Use CapabilityId instead.")]
        public TwCap Id => this.CapabilityId;

        /// <summary>
        /// Gets the values.
        /// </summary>
        /// <value>
        /// The values.
        /// </value>
        public IEnumerable<XCapabilityValue<T>> Values {
            get {
                var _values = this.Twain32.GetCap(this.CapabilityId).ToEnumeration<T>();
                if(_values == null) {
                    yield break;
                }
                for(var i = 0; i<_values.Count; i++) {
                    yield return XCapabilityValue<T>.Create(this,(T)_values[i]);
                }
            }
        }

        /// <summary>
        /// Gets supported operations.
        /// </summary>
        /// <value>
        /// Supported operations.
        /// </value>
        public TwQC IsSupported {
            get {
                return this.Twain32.IsCapSupported(this.CapabilityId);
            }
        }

        /// <summary>
        /// Gets the Data Source.
        /// </summary>
        /// <value>
        /// The Data Source.
        /// </value>
        public XDs DataSource {
            get;
            private set;
        }

        private Twain32 Twain32 {
            get {
                return this.DataSource.EnsureOpened();
            }
        }
    }
}
