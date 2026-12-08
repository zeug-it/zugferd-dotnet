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
using System;
using System.Collections.Generic;

namespace ZUGFeRD
{
    /// <summary>Manufacturer details for ZUGFeRD 2.5.2 EXTENDED (BG-X-93).</summary>
    public class ManufacturerParty : Party
    {
        internal bool HasPostalAddress => Country.HasValue ||
            !String.IsNullOrWhiteSpace(Postcode) || !String.IsNullOrWhiteSpace(Street) ||
            !String.IsNullOrWhiteSpace(Street2) || !String.IsNullOrWhiteSpace(AddressLine3) ||
            !String.IsNullOrWhiteSpace(City) || !String.IsNullOrWhiteSpace(CountrySubdivisionName);

        /// <summary>Further identifiers, following the inherited first ID.</summary>
        public List<GlobalID> AdditionalIDs { get; } = new List<GlobalID>();
        /// <summary>Further global identifiers, following the inherited first GlobalID.</summary>
        public List<GlobalID> AdditionalGlobalIDs { get; } = new List<GlobalID>();
        /// <summary>Manufacturer role code (BT-X-596).</summary>
        public string RoleCode { get; set; }
        /// <summary>Manufacturer contacts (BG-X-94).</summary>
        public List<Contact> Contacts { get; } = new List<Contact>();
        /// <summary>Manufacturer electronic address (BT-X-613).</summary>
        public ElectronicAddress ElectronicAddress { get; set; }
        /// <summary>Up to two VAT or local tax registrations.</summary>
        public List<TaxRegistration> TaxRegistrations { get; } = new List<TaxRegistration>();
    }
}
