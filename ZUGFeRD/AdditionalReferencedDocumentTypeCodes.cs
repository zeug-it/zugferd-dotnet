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
using System.Linq;
using System.Text;

namespace ZUGFeRD
{
    /// <summary>
    /// http://www.unece.org/trade/untdid/d00a/tred/tred5153.htm
    /// </summary>
    public enum AdditionalReferencedDocumentTypeCode
    {
        /// <summary>
        /// simple reference document
        /// </summary>
        [EnumStringValue("916")]
        ReferenceDocument = 916,

        /// <summary>
        /// an invoice which could contain items
        /// </summary>
        [EnumStringValue("130")]
        InvoiceDataSheet = 130,

        /// <summary>
        /// price and sales catalog
        /// </summary>
        [EnumStringValue("50")]
        PriceSalesCatalogueResponse = 50,

        /// <summary>
        /// Request for payment
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("71")]
        RequestForPayment = 71,

        /// <summary>
        /// Debit note related to goods or services
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("80")]
        DebitNoteRelatedToGoodsOrServices = 80,

        /// <summary>
        /// Credit note related to goods or services
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("81")]
        CreditNoteRelatedToGoodsOrServices = 81,

        /// <summary>
        /// Metered services invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("82")]
        MeteredServicesInvoice = 82,

        /// <summary>
        /// Credit note related to financial adjustments
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("83")]
        CreditNoteRelatedToFinancialAdjustments = 83,

        /// <summary>
        /// Debit note related to financial adjustments
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("84")]
        DebitnoteRelatedToFinancialAdjustments = 84,

        /// <summary>
        /// Tax notification
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("102")]
        TaxNotification = 102,

        /// <summary>
        /// Direct payment valuation
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("202")]
        DirectPaymentValuation = 202,

        /// <summary>
        /// Provisional payment valuation
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("203")]
        ProvisionalPaymentValuation = 203,

        /// <summary>
        /// Payment valuation
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("204")]
        PaymentValuation = 204,

        /// <summary>
        /// Interim application for payment
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("211")]
        InterimApplicationForPayment = 211,

        /// <summary>
        /// Final payment request based on completion of work
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("218")]
        FinalPaymentRequestBasedOnCompletionOfWork = 218,

        /// <summary>
        /// Payment request for completed units
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("219")]
        PaymentRequestForCompletedUnits = 219,

        /// <summary>
        /// Self billed credit note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("261")]
        SelfBilledCreditNote = 261,

        /// <summary>
        /// Consolidated credit note - goods and services
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("262")]
        ConsolidatedCreditNoteGoodsAndServices = 262,

        /// <summary>
        /// Price variation invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("295")]
        PriceVariationInvoice = 295,

        /// <summary>
        /// Credit note for price variation
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("296")]
        CreditNoteForPriceVariation = 296,

        /// <summary>
        /// Delcredere credit note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("308")]
        DelcredereCreditNote = 308,

        /// <summary>
        /// Proforma invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("325")]
        ProformaInvoice = 325,

        /// <summary>
        /// Partial invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("326")]
        PartialInvoice = 326,

        /// <summary>
        /// Commercial invoice which includes a packing list
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("331")]
        CommercialInvoiceWithPackingList = 331,

        /// <summary>
        /// Commercial invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("380")]
        Invoice = 380,

        /// <summary>
        /// Credit note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("381")]
        CreditNote = 381,

        /// <summary>
        /// Commission note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("382")]
        CommissionNote = 382,

        /// <summary>
        /// Debit note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("383")]
        DebitNote = 383,

        /// <summary>
        /// Corrected invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("384")]
        Correction = 384,

        /// <summary>
        /// Consolidated invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("385")]
        ConsolidatedInvoice = 385,

        /// <summary>
        /// Prepayment invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("386")]
        PrepaymentInvoice = 386,

        /// <summary>
        /// Hire invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("387")]
        HireInvoice = 387,

        /// <summary>
        /// Tax invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("388")]
        TaxInvoice = 388,

        /// <summary>
        /// Self-billed invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("389")]
        SelfBilledInvoice = 389,

        /// <summary>
        /// Delcredere invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("390")]
        DelcredereInvoice = 390,

        /// <summary>
        /// Factored invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("393")]
        FactoredInvoice = 393,

        /// <summary>
        /// Lease invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("394")]
        LeaseInvoice = 394,

        /// <summary>
        /// Consignment invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("395")]
        ConsignmentInvoice = 395,

        /// <summary>
        /// Factored credit note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("396")]
        FactoredCreditNote = 396,

        /// <summary>
        /// Optical Character Reading (OCR) payment credit note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("420")]
        OcrPaymentCreditNote = 420,

        /// <summary>
        /// Debit advice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("456")]
        DebitAdvice = 456,

        /// <summary>
        /// Reversal of debit
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("457")]
        ReversalOfDebit = 457,

        /// <summary>
        /// Reversal of credit
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("458")]
        ReversalOfCredit = 458,

        /// <summary>
        /// Self-billed corrective invoice, invoice type, Corrected
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("471")]
        SelfBilledCorrectiveInvoice = 471,

        /// <summary>
        /// Factored Corrective Invoice, invoice type, Corrected
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("472")]
        FactoredCorrectiveInvoice = 472,

        /// <summary>
        /// Self billed Factored corrective invoice, invoice type, Corrected
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("473")]
        SelfBilledFactoredCorrectiveInvoice = 473,

        /// <summary>
        /// Self Prepayment invoice, invoice type, Original
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("500")]
        SelfPrepaymentInvoice = 500,

        /// <summary>
        /// Self billed factored invoice, invoice type, Original
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("501")]
        SelfBilledFactoredInvoice = 501,

        /// <summary>
        /// Self billet factored Credit Note, Credit note type, Corrected
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("502")]
        SelfBilledFactoredCreditNote = 502,

        /// <summary>
        /// Prepayment credit note, credit note type, Corrected
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("503")]
        PrepaymentCreditNoteCorrected = 503,

        /// <summary>
        /// Self billed debit note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("527")]
        SelfBilledDebitNote = 527,

        /// <summary>
        /// Forwarder's credit note
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("532")]
        ForwardersCreditNote = 532,

        /// <summary>
        /// Forwarder's invoice discrepancy report
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("553")]
        ForwardersInvoiceDiscrepancyReport = 553,

        /// <summary>
        /// Insurer's invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("575")]
        InsurersInvoice = 575,

        /// <summary>
        /// Forwarder's invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("623")]
        ForwardersInvoice = 623,

        /// <summary>
        /// Port charges documents
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("633")]
        PortChargesDocuments = 633,

        /// <summary>
        /// Invoice information for accounting purposes
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("751")]
        InvoiceInformation = 751,

        /// <summary>
        /// Freight invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("780")]
        FreightInvoice = 780,

        /// <summary>
        /// Claim notification
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("817")]
        ClaimNotification = 817,

        /// <summary>
        /// Consular invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("870")]
        ConsularInvoice = 870,

        /// <summary>
        /// Partial construction invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("875")]
        PartialConstructionInvoice = 875,

        /// <summary>
        /// Partial final construction invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("876")]
        PartialFinalConstructionInvoice = 876,

        /// <summary>
        /// Final construction invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("877")]
        FinalConstructionInvoice = 877,

        /// <summary>
        /// Customs invoice
        /// </summary>
        /// <remarks>
        /// UNTDID 1001 document type; permitted for line-level AdditionalReferencedDocument/TypeCode (Factur-X 1.10 EXTENDED, codedb list 19)
        /// </remarks>
        [EnumStringValue("935")]
        CustomsInvoice = 935
    }
}
