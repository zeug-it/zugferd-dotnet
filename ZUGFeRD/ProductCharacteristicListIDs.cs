/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *   http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */
namespace ZUGFeRD
{
    /// <summary>
    /// Code list of the item attribute type code (BT-X-11-1, @listID of ApplicableProductCharacteristic/TypeCode, EXTENDED).
    ///
    /// Without @listID the type code is taken from UNTDID 6313 plus the Factur-X extension.
    /// Source: Factur-X 1.10 / ZUGFeRD 2.6 code lists (codedb list for ApplicableProductCharacteristic/TypeCode/@listID)
    /// </summary>
    public enum ProductCharacteristicListIDs
    {
        /// <summary>
        /// UNTDID 6063
        /// </summary>
        [EnumStringValue("6063")]
        UNTDID6063,

        /// <summary>
        /// UNTDID 6313
        /// </summary>
        [EnumStringValue("6313")]
        UNTDID6313,

        /// <summary>
        /// UNTDID 7143
        /// </summary>
        [EnumStringValue("7143")]
        UNTDID7143,

        /// <summary>
        /// UNTDID 7405
        /// </summary>
        [EnumStringValue("7405")]
        UNTDID7405,

        /// <summary>
        /// Factur-X extension of UNTDID 6313
        /// </summary>
        [EnumStringValue("FACTUR-X")]
        FacturX
    }
}
