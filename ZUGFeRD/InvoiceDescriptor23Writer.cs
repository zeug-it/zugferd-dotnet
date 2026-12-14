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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;


namespace ZUGFeRD
{
    internal class InvoiceDescriptor23Writer : IInvoiceDescriptorWriter
    {
        private readonly ZUGFeRDVersion _Version;

        internal InvoiceDescriptor23Writer(ZUGFeRDVersion version = ZUGFeRDVersion.Version23)
        {
            _Version = version;
        }

        // shortcut: the CII writer has no EReporting profile filters (it wrote a document without seller and lines);
        // EReporting is rejected until it is implemented against the Factur-X EREPORTING XSD.
        private const string EREPORTING_NOT_SUPPORTED = "Writing the EReporting profile is not supported.";

        // Is currently unused, therefore commented out.
        //private readonly Profile ALL_PROFILES = Profile.Minimum | Profile.BasicWL | Profile.Basic | Profile.Comfort | Profile.Extended | Profile.XRechnung1 | Profile.XRechnung;


        /// <summary>
        /// Saves the given invoice to the given stream.
        /// Make sure that the stream is open and writeable. Otherwise, an IllegalStreamException will be thron.
        /// </summary>
        /// <param name="descriptor">The invoice object that should be saved</param>
        /// <param name="stream">The target stream for saving the invoice</param>
        /// <param name="format">Format of the target file</param>
        /// <param name="options">Optional `InvoiceFormatOptions`</param>
        public override void Save(InvoiceDescriptor descriptor, Stream stream, ZUGFeRDFormats format = ZUGFeRDFormats.CII, InvoiceFormatOptions options = null)
        {
            if (_Version == ZUGFeRDVersion.Version252 && format != ZUGFeRDFormats.CII)
            {
                throw new UnsupportedException("ZUGFeRD 2.5.2 output is supported only in CII format.");
            }

            IInvoiceDescriptorWriter writer = null;

            if (format == ZUGFeRDFormats.CII)
            {
                writer = new InvoiceDescriptor23CIIWriter(_Version);
            }
            // UBL carries EN 16931 (Comfort, also the profile of Peppol UBL read back) and its XRechnung CIUS
            else if ((format == ZUGFeRDFormats.UBL) && ((descriptor.Profile == Profile.XRechnung) || (descriptor.Profile == Profile.Comfort)))
            {
                writer = new InvoiceDescriptor22UBLWriter();
            }
            if ((format == ZUGFeRDFormats.UBL) && writer == null)
            {
                throw new UnsupportedException($"Format {ZUGFeRDFormats.UBL.ToString()} is only allowed with Profile {Profile.XRechnung.ToString()} or {Profile.Comfort.ToString()}");
            }
            if (writer == null)
            {                
                throw new UnsupportedException($"Profile {descriptor.Profile.ToString()} and format {format.EnumToString()} is not supported.");
            }

            writer.Save(descriptor, stream, format, options);
        } // !Save()


        internal override bool Validate(InvoiceDescriptor descriptor, bool throwExceptions = true)
        {
            if (!_ValidateProfile(descriptor, _Version, throwExceptions))
            {
                return false;
            }

            if (descriptor.Profile == Profile.EReporting) // Save validates before writing to the stream or creating the file
            {
                if (throwExceptions) { throw new UnsupportedException(EREPORTING_NOT_SUPPORTED); }
                return false;
            }

            if (_Version == ZUGFeRDVersion.Version252 && descriptor.Profile == Profile.Extended)
            {
                foreach (ManufacturerParty manufacturer in descriptor.GetTradeLineItems().Select(line => line.Manufacturer).Where(party => party != null))
                {
                    string error = null;
                    if (manufacturer.TaxRegistrations.Count > 2)
                    {
                        error = "A manufacturer permits at most two tax registrations.";
                    }
                    else if (manufacturer.HasPostalAddress && !manufacturer.Country.HasValue)
                    {
                        error = "A manufacturer postal address requires a country.";
                    }
                    if (error != null)
                    {
                        if (throwExceptions) { throw new MissingDataException(error); }
                        return false;
                    }
                }
            }

            if (descriptor.Profile != Profile.Extended) // check tax types, only extended profile allows tax types other than vat
            {
                if (!descriptor.GetTradeLineItems().All(l => !l.TaxType.HasValue || l.TaxType.Equals(TaxTypes.VAT)))
                {
                    if (throwExceptions) { throw new UnsupportedException("Tax types other than VAT only possible with extended profile."); }
                    return false;
                }
            }

            if ((descriptor.Profile == Profile.XRechnung) || (descriptor.Profile == Profile.XRechnung1))
            {
                if (descriptor.Seller != null)
                {
                    if (descriptor.SellerContact == null)
                    {
                        if (throwExceptions) { throw new MissingDataException("Seller contact (BG-6) required when seller is set (BR-DE-2)."); }
                        return false;
                    }
                    else
                    {
                        if (String.IsNullOrWhiteSpace(descriptor.SellerContact.EmailAddress))
                        {
                            if (throwExceptions) { throw new MissingDataException("Seller contact email address (BT-43) is required (BR-DE-7)."); }
                            return false;
                        }
                        if (String.IsNullOrWhiteSpace(descriptor.SellerContact.PhoneNo))
                        {
                            if (throwExceptions) { throw new MissingDataException("Seller contact phone no (BT-42) is required (BR-DE-6)."); }
                            return false;
                        }
                        if (String.IsNullOrWhiteSpace(descriptor.SellerContact.Name) && String.IsNullOrWhiteSpace(descriptor.SellerContact.OrgUnit))
                        {
                            if (throwExceptions) { throw new MissingDataException("Seller contact point (name or org unit) no (BT-41) is required (BR-DE-5)."); }
                            return false;
                        }
                    }
                }

                // XRechnung 3.0 errors (KoSIT configuration); XRechnung1 (1.2) keeps its former behaviour
                if (descriptor.Profile == Profile.XRechnung)
                {
                    string error = null;
                    if (String.IsNullOrWhiteSpace(descriptor.ReferenceOrderNo))
                    {
                        error = "Buyer reference (BT-10) is required (BR-DE-15).";
                    }
                    else if ((descriptor.Seller != null) && String.IsNullOrWhiteSpace(descriptor.SellerElectronicAddress?.Address))
                    {
                        error = "Seller electronic address (BT-34) is required (PEPPOL-EN16931-R020).";
                    }
                    else if ((descriptor.Buyer != null) && String.IsNullOrWhiteSpace(descriptor.BuyerElectronicAddress?.Address))
                    {
                        error = "Buyer electronic address (BT-49) is required (PEPPOL-EN16931-R010).";
                    }
                    if (error != null)
                    {
                        if (throwExceptions) { throw new MissingDataException(error); }
                        return false;
                    }
                }

                // BR-DE-17 (allowed BT-3 subset) is only a warning in XRechnung 3.0.2, so it does not block writing.
            }

            return true;
        } // !Validate()
    }
}
