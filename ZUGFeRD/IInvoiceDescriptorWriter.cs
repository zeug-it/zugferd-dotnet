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
    internal abstract class IInvoiceDescriptorWriter
    {
        /// <summary>
        /// Business process (BT-23) written when the descriptor has none: Peppol BIS Billing 3.0 (PEPPOL-EN16931-R001).
        /// </summary>
        protected const string DefaultBusinessProcess = "urn:fdc:peppol.eu:2017:poacc:billing:01:1.0";

        protected Dictionary<string, string> _Namespaces = new Dictionary<string, string>();
        protected InvoiceDescriptor _Descriptor;
        public abstract void Save(InvoiceDescriptor descriptor, Stream stream, ZUGFeRDFormats format = ZUGFeRDFormats.CII, InvoiceFormatOptions options = null);


        /// <summary>
        /// Renders into memory first and opens the target only after that succeeded, so a failed save leaves an existing
        /// file unchanged and no handle open. The target is written in place, which keeps its permissions, ACLs and symlinks.
        /// </summary>
        public void Save(InvoiceDescriptor descriptor, string filename, ZUGFeRDFormats format = ZUGFeRDFormats.CII, InvoiceFormatOptions options = null)
        {
            if (!Validate(descriptor, true))
            {
                return;
            }

            using (MemoryStream buffer = new MemoryStream())
            {
                Save(descriptor, buffer, format, options);

                using (FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.Write))
                {
                    buffer.WriteTo(fs);
                }
            }
        } // !Save()


        /// <summary>
        /// Checks the descriptor against the rules of the target version and profile. Returns false or, with
        /// <paramref name="throwExceptions"/>, throws on the first violation. The syntax writers that a version writer
        /// delegates to (CII, UBL) are validated by that version writer, so they keep this default.
        /// </summary>
        internal virtual bool Validate(InvoiceDescriptor descriptor, bool throwExceptions = true)
        {
            return true;
        } // !Validate()


        /// <summary>
        /// Rejects a profile that the target version cannot write (no guideline ID), before anything is written.
        /// </summary>
        protected static bool _ValidateProfile(InvoiceDescriptor descriptor, ZUGFeRDVersion version, bool throwExceptions)
        {
            string error = InvoiceValidator._MandatoryCodeErrors(descriptor).FirstOrDefault();
            if (error != null)
            {
                if (throwExceptions) { throw new MissingDataException(error); }
                return false;
            }

            if (throwExceptions)
            {
                _ = descriptor.Profile.EnumToString(version); // throws UnsupportedException when the version has no such profile
                return true;
            }

            return descriptor.Profile.ToGuidelineId(version) != null;
        } // !_ValidateProfile()


        /// <summary>
        /// Throws when the invoice number (BT-1) is missing.
        /// </summary>
        protected static void _RequireInvoiceNo(InvoiceDescriptor descriptor)
        {
            if (String.IsNullOrWhiteSpace(descriptor.InvoiceNo))
            {
                throw new MissingDataException("Invoice number (BT-1) is required.");
            }
        } // !_RequireInvoiceNo()


        /// <summary>
        /// Throws when a payee (BG-10) is given without name (BT-59).
        /// </summary>
        protected static void _RequirePayeeName(InvoiceDescriptor descriptor)
        {
            if ((descriptor.Payee != null) && String.IsNullOrWhiteSpace(descriptor.Payee.Name))
            {
                throw new MissingDataException("Payee name (BT-59) is required when a payee is set.");
            }
        } // !_RequirePayeeName()


        /// <summary>
        /// Throws when the line has no identifier (BT-126).
        /// </summary>
        protected static void _RequireLineID(TradeLineItem tradeLineItem)
        {
            if (String.IsNullOrWhiteSpace(tradeLineItem.AssociatedDocument?.LineID))
            {
                throw new MissingDataException($"Invoice line identifier (BT-126) is required (item {tradeLineItem.Name}).");
            }
        } // !_RequireLineID()


        /// <summary>
        /// Throws when the item name (BT-153) of the line is missing.
        /// </summary>
        protected static void _RequireItemName(TradeLineItem tradeLineItem)
        {
            if (String.IsNullOrWhiteSpace(tradeLineItem.Name))
            {
                throw new MissingDataException($"Item name (BT-153) is required (line {tradeLineItem.AssociatedDocument?.LineID}).");
            }
        } // !_RequireItemName()


        /// <summary>
        /// Throws when the invoice total amount with VAT (BT-112) is missing.
        /// </summary>
        protected static void _RequireGrandTotalAmount(InvoiceDescriptor descriptor)
        {
            if (!descriptor.GrandTotalAmount.HasValue)
            {
                throw new MissingDataException("Invoice total amount with VAT (BT-112) is required.");
            }
        } // !_RequireGrandTotalAmount()


        /// <summary>
        /// Throws when the VAT category code (BT-151) or the tax type code of the line is missing.
        /// </summary>
        protected static void _RequireLineTax(TradeLineItem tradeLineItem)
        {
            if (!tradeLineItem.TaxType.HasValue || !tradeLineItem.TaxCategoryCode.HasValue)
            {
                throw new MissingDataException($"Invoiced item VAT category code (BT-151) and tax type code are required (line {tradeLineItem.AssociatedDocument?.LineID}).");
            }
        } // !_RequireLineTax()


        /// <summary>
        /// Throws when one of the given debtor accounts has no IBAN (BT-91).
        /// </summary>
        protected static void _RequireDebitedAccountIdentifier(IEnumerable<BankAccount> debitorAccounts)
        {
            if (debitorAccounts.Any(account => String.IsNullOrWhiteSpace(account.IBAN)))
            {
                throw new MissingDataException("Debited account identifier (BT-91) is required for a debtor financial account.");
            }
        } // !_RequireDebitedAccountIdentifier()


        /// <summary>
        /// A line that only carries a note (see <see cref="InvoiceDescriptor.AddTradeLineCommentItem(string, string, string)"/>).
        /// </summary>
        protected static bool _IsCommentItem(TradeLineItem tradeLineItem)
        {
            return (tradeLineItem.AssociatedDocument?.Notes.Count > 0) && (tradeLineItem.BilledQuantity == 0) && String.IsNullOrWhiteSpace(tradeLineItem.Description);
        } // !_IsCommentItem()


        protected void _WriteHeaderComments(ProfileAwareXmlTextWriter writer, InvoiceFormatOptions options)
        {
            if (options == null || writer == null)
            {
                return;
            }

            if (!options.IncludeXmlComments || options.XmlHeaderComments == null)
            {
                return;
            }

            foreach (string comment in options.XmlHeaderComments)
            {
                if (!String.IsNullOrEmpty(comment))
                {
                    writer.WriteComment(comment);
                }
            }
        } // !_WriteHeaderComments()


        protected void _WriteComment(ProfileAwareXmlTextWriter writer, InvoiceFormatOptions options, string comment)
        {
            if ((writer == null) || (options == null) || String.IsNullOrEmpty(comment))
            {
                return;
            }

            if (!options.IncludeXmlComments)
            {
                return;
            }

            writer.WriteComment(comment);
        } // !_WriteComment()


        protected string _formatDecimal(decimal? value, int numDecimals = 2)
        {
            if (value == null)
            {
                return String.Empty;
            }

            return RoundAmount(value.Value, numDecimals).ToString($"F{numDecimals}", CultureInfo.InvariantCulture);
        } // !_formatDecimal()


        /// <summary>
        /// Formats with numDecimals, or with maxNumDecimals when rounding to numDecimals would change the value
        /// (e.g. a rate of 2.125 % is written as 2.1250, 19 % stays 19.00).
        /// </summary>
        protected string _formatAdaptiveDecimal(decimal? value, int numDecimals = 2, int maxNumDecimals = 4)
        {
            if (value == null)
            {
                return String.Empty;
            }

            return _formatDecimal(value, RoundAmount(value.Value, numDecimals) == value.Value ? numDecimals : maxNumDecimals);
        } // !_formatAdaptiveDecimal()


        /// <summary>
        /// Formats discount or penalty terms as XRechnung line for BT-20, e.g. #SKONTO#TAGE=14#PROZENT=2.00#BASISBETRAG=252.94#.
        /// BR-DE-18 allows only SKONTO in #...# lines, so penalty terms are free text, see <see cref="_formatPaymentTermsText"/>.
        /// </summary>
        /// <returns>null if type, days or percentage are missing</returns>
        protected string _formatXRechnungPaymentTerms(PaymentTerms paymentTerms)
        {
            if (!paymentTerms.PaymentTermsType.HasValue || !paymentTerms.DueDays.HasValue || !paymentTerms.Percentage.HasValue)
            {
                return null;
            }

            if (paymentTerms.PaymentTermsType == PaymentTermsType.Verzug)
            {
                return _formatPaymentTermsText(paymentTerms);
            }

            string baseAmount = paymentTerms.BaseAmount.HasValue ? $"#BASISBETRAG={_formatDecimal(paymentTerms.BaseAmount)}" : String.Empty;
            return $"#SKONTO#TAGE={paymentTerms.DueDays}#PROZENT={_formatDecimal(paymentTerms.Percentage)}{baseAmount}#";
        } // !_formatXRechnungPaymentTerms()


        /// <summary>
        /// Formats discount or penalty terms as free text for BT-20, e.g. Skonto: 14 Tage, 2.00 Prozent, Basisbetrag 252.94
        /// Used where the profile or syntax has no structured elements for them. Missing values are left out.
        /// </summary>
        /// <returns>null if the type or all values are missing</returns>
        protected string _formatPaymentTermsText(PaymentTerms paymentTerms)
        {
            string[] values = new[]
            {
                paymentTerms.DueDays.HasValue ? $"{paymentTerms.DueDays} Tage" : null,
                paymentTerms.Percentage.HasValue ? $"{_formatAdaptiveDecimal(paymentTerms.Percentage)} Prozent" : null,
                paymentTerms.BaseAmount.HasValue ? $"Basisbetrag {_formatDecimal(paymentTerms.BaseAmount)}" : null
            }.Where(value => value != null).ToArray();

            if (!paymentTerms.PaymentTermsType.HasValue || (values.Length == 0))
            {
                return null;
            }

            string label = paymentTerms.PaymentTermsType == PaymentTermsType.Verzug ? "Verzug" : "Skonto";
            return $"{label}: {String.Join(", ", values)}";
        } // !_formatPaymentTermsText()


        /// <summary>
        /// Writes an element with the value formatted by <see cref="_formatAdaptiveDecimal"/>, with forceCurrency in the
        /// currency of the invoice. Does nothing when value is null.
        /// </summary>
        protected void _writeOptionalAdaptiveAmount(ProfileAwareXmlTextWriter writer, string prefix, string tagName, decimal? value, int numDecimals = 2, int maxNumDecimals = 4, bool forceCurrency = false, Profile profile = Profile.Unknown)
        {
            if (!value.HasValue)
            {
                return;
            }

            writer.WriteStartElement(prefix, tagName, profile);
            if (forceCurrency)
            {
                writer.WriteAttributeString("currencyID", this._Descriptor.Currency.EnumToString());
            }

            writer.WriteValue(_formatAdaptiveDecimal(value, numDecimals, maxNumDecimals));
            writer.WriteEndElement(); // !tagName
        } // !_writeOptionalAdaptiveAmount()


        internal static decimal RoundAmount(decimal value, int numDecimals = 2)
        {
            return Math.Round(value, numDecimals, MidpointRounding.AwayFromZero);
        }


        /// <summary>
        /// Determines whether a VAT breakdown (BG-23) may carry a VAT exemption reason text (BT-120) or code (BT-121).
        /// EN 16931 forbids both for the categories listed below.
        /// </summary>
        protected static bool _AllowsTaxExemptionReason(TaxCategoryCodes? categoryCode)
        {
            switch (categoryCode)
            {
                case TaxCategoryCodes.S: // BR-S-10
                case TaxCategoryCodes.Z: // BR-Z-10
                case TaxCategoryCodes.L: // BR-AF-10 (IGIC)
                case TaxCategoryCodes.M: // BR-AG-10 (IPSI)
                    return false;
                default:
                    return true;
            }
        } // !_AllowsTaxExemptionReason()


        protected string _formatDate(DateTime date, bool formatAs102 = true, bool toUBLDate = false)
        {
            if (formatAs102)
            {
                return date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            }
            else
            {
                if (toUBLDate)
                    return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                return date.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            }
        } // !_formatDate()


        /// <summary>
        /// Writes BasisDateTime and BasisPeriodMeasure of CII discount or penalty terms (first two elements of the sequence).
        /// </summary>
        protected void _writePaymentTermsBasis(ProfileAwareXmlTextWriter writer, PaymentTerms paymentTerms)
        {
            if (paymentTerms.MaturityDate.HasValue)
            {
                writer.WriteStartElement("ram", "BasisDateTime");
                writer.WriteStartElement("udt", "DateTimeString");
                writer.WriteAttributeString("format", "102");
                writer.WriteValue(_formatDate(paymentTerms.MaturityDate.Value));
                writer.WriteEndElement(); // !udt:DateTimeString
                writer.WriteEndElement(); // !ram:BasisDateTime
            }

            if (paymentTerms.DueDays.HasValue)
            {
                writer.WriteStartElement("ram", "BasisPeriodMeasure");
                writer.WriteAttributeString("unitCode", "DAY");
                writer.WriteValue(paymentTerms.DueDays.Value.ToString(CultureInfo.InvariantCulture));
                writer.WriteEndElement(); // !ram:BasisPeriodMeasure
            }
        } // !_writePaymentTermsBasis()


        /// <summary>
        /// Writes SpecifiedTradeProduct/IncludedReferencedProduct of a CII line (BG-X-1, Extended only).
        /// IndustryAssignedID exists only since ZUGFeRD 2.1.
        /// </summary>
        protected void _writeCiiIncludedReferencedProducts(ProfileAwareXmlTextWriter writer, List<IncludedReferencedProduct> products, bool withIndustryAssignedID = false)
        {
            foreach (IncludedReferencedProduct product in products)
            {
                writer.WriteStartElement("ram", "IncludedReferencedProduct", Profile.Extended);
                if (!String.IsNullOrWhiteSpace(product.GlobalID?.GetSchemeID()) && !String.IsNullOrWhiteSpace(product.GlobalID.ID))
                {
                    writer.WriteStartElement("ram", "GlobalID");
                    writer.WriteAttributeString("schemeID", product.GlobalID.GetSchemeID());
                    writer.WriteValue(product.GlobalID.ID);
                    writer.WriteEndElement(); // !ram:GlobalID
                }

                writer.WriteOptionalElementString("ram", "SellerAssignedID", product.SellerAssignedID);
                writer.WriteOptionalElementString("ram", "BuyerAssignedID", product.BuyerAssignedID);
                if (withIndustryAssignedID)
                {
                    writer.WriteOptionalElementString("ram", "IndustryAssignedID", product.IndustryAssignedID);
                }
                writer.WriteOptionalElementString("ram", "Name", product.Name); // BT-X-18
                writer.WriteOptionalElementString("ram", "Description", product.Description);

                if (product.UnitQuantity.HasValue)
                {
                    writer.WriteStartElement("ram", "UnitQuantity");
                    if (product.UnitCode.HasValue)
                    {
                        writer.WriteAttributeString("unitCode", product.UnitCode.Value.EnumToString());
                    }
                    writer.WriteValue(_formatDecimal(product.UnitQuantity, 4));
                    writer.WriteEndElement(); // !ram:UnitQuantity
                }
                writer.WriteEndElement(); // !ram:IncludedReferencedProduct
            }
        } // !_writeCiiIncludedReferencedProducts()
    }
}
