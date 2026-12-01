/* This file is part of Saraff.TwainX.Extensions.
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
 */
using System;

namespace Saraff.TwainX.Extensions {

    /// <summary>
    /// Represents capabilities of a Data Source used by an asynchronous acquisition session.
    /// Instances of this class are valid only inside the configure callback of
    /// <see cref="XDs.AcquireAsync(TwainXAcquireOptions,Action{XCapabilitySession},System.Threading.CancellationToken)"/>.
    /// </summary>
    public sealed class XCapabilitySession {

        private readonly TwainX _twainX;

        internal XCapabilitySession(TwainX twainX) {
            this._twainX=twainX ?? throw new ArgumentNullException(nameof(twainX));
        }

        /// <summary>
        /// Gets the capability.
        /// </summary>
        /// <typeparam name="T">Type of a capability value.</typeparam>
        /// <param name="capability">The capability.</param>
        /// <returns>Instance of XCapability class.</returns>
        public XCapability<T> GetCapability<T>(TwCap capability) {
            return XCapability<T>.CreateForSession(() => this._twainX,capability);
        }

        /// <summary>
        /// Gets supported operations of the capability.
        /// </summary>
        /// <param name="capability">The capability.</param>
        /// <returns>Supported operations.</returns>
        public TwQC IsCapSupported(TwCap capability) {
            return this._twainX.IsCapSupported(capability);
        }

        /// <summary>
        /// Gets instance of the TwainX class that belongs to the acquisition session.
        /// </summary>
        /// <value>
        /// The TwainX class.
        /// </value>
        public TwainX TwainX {
            get {
                return this._twainX;
            }
        }
    }
}
