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
    /// ISO Quantity Codes
    ///
    /// Official reference:
    /// https://unece.org/trade/uncefact/cl-recommendations
    /// (Rec 20)
    ///
    /// See ee also
    /// http://www.robert-kuhlemann.de/iso_masseinheiten.htm
    ///
    /// Rec 21 source:
    /// https://docs.peppol.eu/poacc/billing/3.0/codelist/UNECERec20/
    /// (starting with X, length of 3)
    /// </summary>
    public enum QuantityCodes
    {
        /// <summary>
        /// megajoule
        /// </summary>
        [EnumStringValue("3B")]
        _3B,

        /// <summary>
        /// part per million
        /// </summary>
        [EnumStringValue("59")]
        _59,
		
		/// <summary>
        /// batch
        /// </summary>
        [EnumStringValue("5B")]
        _5B,

        /// <summary>
        /// Bulk pack
        /// </summary>
        [EnumStringValue("AB")]
        AB,

        /// <summary>
        /// activity
        /// </summary>
        ACT,

        /// <summary>
        /// millisecond
        /// </summary>
        C26,

        /// <summary>
        /// Eins (Stück)
        /// Abkürzung: Stk.
        ///
        /// Previously, PCE was also used. This has been removed.
        /// </summary>
        [EnumStringValue("C62", "PCE")]
        C62,

        /// <summary>
        /// degree Celsius
        /// </summary>
        CEL,

        /// <summary>
        /// centigram; Zentigramm
        /// </summary>
        [EnumStringValue("CGM")]
        CGM,

        /// <summary>
        /// hundred leave; 100 Blätter
        /// A unit of count defining the number of leaves, expressed in units of one hundred leaves.
        /// </summary>
        CLF,

        /// <summary>
        /// centilitre
        /// </summary>
        CLT,

        /// <summary>
        /// square centimetre
        /// </summary>
        CMK,

        /// <summary>
        /// cubic centimetre
        /// </summary>
        CMQ,

        /// <summary>
        /// hundred pack
        /// A unit of count defining the number of hundred-packs (hundred-pack: set of one hundred items packaged together).
        /// </summary>
        CNP,

        /// <summary>
        /// volt - ampere
        /// </summary>
        D46,

        /// <summary>
        /// Tag
        /// Abkürzung: Tag(e)
        /// </summary>
        DAY,

        /// <summary>
        /// decilitre
        /// </summary>
        DLT,

        /// <summary>
        /// square decimetre
        /// </summary>
        DMK,

        /// <summary>
        /// cubic decimetre
        /// </summary>
        DMQ,

        /// <summary>
        /// decimetre
        /// </summary>
        DMT,

        /// <summary>
        /// each: A unit of count defining the number of items regarded as separate units.
        /// </summary>
        EA,
		
	    /// <summary>
        /// foot
        /// </summary>
        FOT,	

        /// <summary>
        /// gigajoule
        /// </summary>
        GV,

        /// <summary>
        /// Piece: A unit of count defining the number of pieces (piece: a single item, article or exemplar).
        /// </summary>
        /// <seealso cref="QuantityCodes.C62"/>
        H87,

        /// <summary>
        /// square hectometre
        /// Abbreviation: ha
        /// </summary>
        [EnumStringValue("H18", "HAR")]
        H18,

        /// <summary>
        /// hectolitre
        /// </summary>
        HLT,

        /// <summary>
        /// Stunde
        /// Abkürzung: Std.
        /// </summary>
        HUR,

        /// <summary>
        /// person
        /// A unit of count defining the number of persons.
        /// </summary>
        IE,
		
        /// <summary>
        /// hundred metre
        /// </summary>
		JPS,
		
		/// <summary>
        /// kilolitre
        /// </summary>
		K6,

        /// <summary>
        /// lux
        /// </summary>
        LUX,

        /// <summary>
        /// kilowatt demand
        /// A unit of measure defining the power load measured at predetermined intervals.
        /// </summary>
        K1,

        /// <summary>
        /// kilovolt ampere reactive hour
        /// A unit of measure defining the accumulated reactive energy equal to one kilovolt ampere of reactive power per hour.
        /// </summary>
        K3,

        /// <summary>
        /// standard acceleration of free fall
        /// </summary>
        K40,

        /// <summary>
        /// Kilogramm
        /// Abkürzung: kg
        /// </summary>
        KGM,

        /// <summary>
        /// kilojoule
        /// </summary>
        KJO,

        /// <summary>
        /// kilovar
        /// Abkürzung: kVAR
        /// </summary>
        KVR,

        /// <summary>
        /// Hundred
        /// </summary>
        CEN,

        /// <summary>
        /// Zentimeter
        /// Abkürzung: cm
        /// </summary>
        CMT,

        /// <summary>
        /// Kilometer
        /// Abkürzung: km (Rec20r13) für XRechnung
        /// </summary>
        [EnumStringValue("KMT", "KTM")]
        KMT,

        /// <summary>
        /// Kilowattstunde
        /// Abkürzung: kWh
        /// </summary>
        KWH,

        /// <summary>
        /// Kilowatt
        /// Abkürzung: kW
        /// </summary>
        KWT,

        /// <summary>
        /// pound
        /// </summary>
        LBR,

        /// <summary>
        /// length
        /// </summary>
        LN,

        /// <summary>
        /// Pauschale
        /// Abkürzung: pausch.
        /// </summary>
        LS,

        /// <summary>
        /// Liter
        /// Abkürzung: l
        /// </summary>
        LTR,

        /// <summary>
        /// megavolt ampere reactive hour
        /// A unit of electrical reactive power defining the total amount of reactive power across a power system.
        /// </summary>
        MAH,

        /// <summary>
        /// megawatt
        /// A unit of power defining the rate of energy transferred or consumed when a current of 1000 amperes flows due to a potential of 1000 volts at unity power factor.
        /// </summary>
        MAW,

        /// <summary>
        /// millibar
        /// </summary>
        MBR,

        /// <summary>
        /// Minute
        /// Abkürzung: min
        /// </summary>
        MIN,

        /// <summary>
        /// Quadratmillimeter
        /// Abkürzung: mm^2
        /// </summary>
        MMK,

        /// <summary>
        /// Millimeter
        /// Abkürzung: mm
        /// </summary>
        MMT,

        /// <summary>
        /// Quadratmeter
        /// Abkürzung: m^2
        /// </summary>
        MTK,

        /// <summary>
        /// Kubikmeter
        /// Abkürzung: m^3
        /// </summary>
        MTQ,

        /// <summary>
        /// Meter
        /// Abkürzung: m
        /// </summary>
        MTR,

        /// <summary>
        /// Megawatt Stunde (1000 kW.h)
        /// Abkürzung: MWh
        /// </summary>
        MWH,

        /// <summary>
        /// Square Metre Day
        /// </summary>
        MKD,

        /// <summary>
        /// Square Metre Month
        /// </summary>
        MKM,

        /// <summary>
        /// Square Metre Week
        /// </summary>
        MKW,

        /// <summary>
        /// cubic millimetre
        /// </summary>
        MMQ,

        /// <summary>
        /// Cubic Metre Day
        /// </summary>
        MQD,

        /// <summary>
        /// cubic metre per hour
        /// </summary>
        MQH,

        /// <summary>
        /// Cubic Metre Month
        /// </summary>
        MQM,

        /// <summary>
        /// cubic metre per second
        /// </summary>
        MQS,

        /// <summary>
        /// Cubic Metre Week
        /// </summary>
        MQW,

        /// <summary>
        /// Anzahl Artikel
        /// Abkürzung: Anz.
        /// </summary>
        NAR,

        /// <summary>
        /// number of packs
        /// A unit of count defining the number of packs (pack: a collection of objects packaged together).
        /// </summary>
        NMP,

        /// <summary>
        /// Prozent
        /// Abkürzung: %
        /// </summary>
        P1,

        /// <summary>
        /// Paar
        /// Pair
        /// </summary>
        /// <remarks>
        /// A unit of count defining the number of pairs (pair: item described by two's).
        ///
        /// Previously, NPR was used to indicate pairs. This has been removed.
        /// </remarks>
        [EnumStringValue("PR")]
        PR,

        /// <summary>
        /// Set
        /// Abkürzung: Set(s)
        /// </summary>
        SET,

        /// <summary>
        /// Tonne (metrisch)
        /// Abkürzung:  t
        /// </summary>
        TNE,

        /// <summary>
        /// Woche
        /// Abkürzung: Woche(n)
        /// </summary>
        WEE,

        /// <summary>
        /// Monat
        /// Abkürzung: Monat(e)
        /// </summary>
        MON,

        /// <summary>
        /// Jahr
        /// Abkürzung: Jahr(e)
        /// </summary>
        ANN,

        /// <summary>
        /// Quartal
        /// Abkürzung: Quartal(e)
        ///
        /// Quarter (of a year)
        /// </summary>
        QAN,
		
		/// <summary>
        /// ream
        /// </summary>
        RM,

        /// <summary>
        /// Halbjahr
        /// Abkürzung: Halbjahre(e)
        ///
        /// Half (of a year)
        /// </summary>
        SAN,

        /// <summary>
        /// Sekunde
        /// Abkürzung: Sekunde(n)
        /// </summary>
        SEC,

        /// <summary>
        /// Ten pack
        /// </summary>
        TP,

        /// <summary>
        /// Bündel
        /// Abkürzung: Bund
        /// </summary>
        XBE,

        /// <summary>
        /// Flasche
        /// Abkürzung: Fl
        /// Previously, BO was also used. This has been removed.
        /// </summary>
        /// <remarks>
        /// Bottle, non-protected, cylindrical
        /// A narrow-necked cylindrical shaped vessel without external protective packing material
        /// </remarks>
        [EnumStringValue("XBO", "BO")]
        XBO,

        /// <summary>
        /// Karton
        /// Abkürzung: Kt
        /// Previously, CT was also used. This has been removed.
        /// </summary>
        [EnumStringValue("XCT", "CT")]
        XCT,

        /// <summary>
        /// Palette
        /// Abkürzung: Pal
        /// Previously, PX was also used. This has been removed.
        /// </summary>
        /// <remarks>
        /// Platform or open-ended box, usually made of wood, on which goods are retained for ease of mechanical handling during transport and storage.
        /// </remarks>
        [EnumStringValue("XPX", "PX")]
        XPX,

        /// <summary>
        /// Stange
        /// Abkürzung: Stg
        /// </summary>
        XRD,

        /// <summary>
        /// Kiste oder ein Gestell, das mehrere Flaschen sicher hält
        /// Bottlecrate / bottlerack
        /// Previously, BC was also used. This has been removed.
        /// </summary>
        [EnumStringValue("XBC", "BC")]
        XBC,

        /// <summary>
        /// Tafel/Board
        /// Abkürzung: Tf
        /// </summary>
        XBD,

        /// <summary>
        /// tausend Stück
        /// Abkürzung: Tsd
        /// </summary>
        /// <remarks>
        /// A unit of count defining the number of pieces in multiples of 1000 (piece: a single item, article or exemplar).
        /// </remarks>
        T3,

        /// <summary>
        /// Verpackung
        /// </summary>
        /// <remarks>
        /// Standard packaging unit
        /// </remarks>
        XPK,

        /// <summary>
        /// Ar
        /// Abkürzung: a
        /// </summary>
        /// <remarks>
        /// 100 m^2
        /// </remarks>
        FF,

        /// <summary>
        /// Rolle
        /// </summary>
        XRO,

        /// <summary>
        /// Dose
        /// </summary>
        XTN,

        /// <summary>
        /// Kanister
        /// </summary>
        XCI,

        /// <summary>
        /// Tube
        /// </summary>
        XTU,

        /// <summary>
        /// Beutel
        /// </summary>
        XBG,

        /// <summary>
        /// (Papier) Bogen
        /// </summary>
        XST,

        /// <summary>
        /// Sack
        /// </summary>
        XSA,

        /// <summary>
        /// Fass
        /// </summary>
        XBA,

        /// <summary>
        /// Eimer
        /// </summary>
        XBJ,

        /// <summary>
        /// Gramm
        /// </summary>
        GRM,

        /// <summary>
        /// Kit
        /// </summary>
        KT,

        /// <summary>
        /// Piece
        /// A loose or unpacked article.
        /// </summary>
        XPP,

        /// <summary>
        /// Box
        /// </summary>
        XBX,

        /// <summary>
        /// Trommel
        /// Drum
        /// </summary>
        XDR,

        /// <summary>
        /// Kiste
        /// Crate
        /// </summary>
        XCR,

        /// <summary>
        /// Becher
        /// Cup
        /// </summary>
        XCU,

        /// <summary>
        /// Block
        /// </summary>
        [EnumStringValue("XOK", "D64")]
        XOK,

        /// <summary>
        ///  Tray
        /// </summary>
        XPU,

        /// <summary>
        /// Container
        /// Chest
        /// </summary>
        XCH,

        /// <summary>
        /// Korb
        /// Basket
        /// </summary>
        XBK,

        /// <summary>
        /// Matte
        /// Mat
        /// </summary>
        XMT,

        /// <summary>
        /// Zentner
        /// decitonne
        /// </summary>
        DTN,

        /// <summary>
        /// Portion
        /// </summary>
        /// <remarks>
        /// A quantity of allowance of food allotted to, or enough for, one person.
        /// </remarks>
        PTN,

        /// <summary>
        /// microcurie
        /// Abkürzung: µCi
        /// </summary>
        M5,

        /// <summary>
        /// microlitre
        /// Abkürzung: µl
        /// </summary>
        [EnumStringValue("4G")]
        _4G,

        /// <summary>
        /// megabecquerel
        /// Abkürzung: MBq
        /// </summary>
        [EnumStringValue("4N")]
        _4N,

        /// <summary>
        /// microgram
        /// Abkürzung: µg
        /// </summary>
        MC,

        /// <summary>
        /// micromole
        /// Abkürzung: µmol
        /// </summary>
        FH,

        /// <summary>
        /// becquerel
        /// Abkürzung: Bq
        /// </summary>
        BQL,

        /// <summary>
        /// curie
        /// Abkürzung: Ci
        /// </summary>
        CUR,

        /// <summary>
        /// millicurie
        /// Abkürzung: mCi
        /// </summary>
        MCU,

        /// <summary>
        /// milligram
        /// Abkürzung: mg
        /// </summary>
        MGM,

        /// <summary>
        /// millilitre
        /// Abkürzung: ml
        /// </summary>
        MLT,

        /// <summary>
        /// nanomole
        /// Abkürzung: nmol
        /// </summary>
        Z9,

        /// <summary>
        /// Packet
        /// </summary>
        XPA,

        /// <summary>
        /// Service
        /// </summary>
        /// <remarks>
        /// Services offered with no time frame specified
        /// </remarks>
        E48,

        /// <summary>
        /// page - hardcopy
        /// </summary>
        QB,

        /// <summary>
        /// page
        /// </summary>
        ZP,

        /// <summary>
        /// Mutually Defined
        /// </summary>
        ZZ,

        /// <summary>
        /// Metric Carat
        /// </summary>
        /// <remarks>
        /// Einheit für die Masse von Edelsteinen. Abkürzung Kt oder ct (kein gesetzliches Einheitszeichen)
        /// </remarks>
        CTM,

        /// <summary>
        /// Ampoule, non-protected
        /// </summary>
        XAM,

        /// <summary>
        /// Ampoule, protected
        /// </summary>
        XAP,

        /// <summary>
        /// Balloon, non-protected
        /// </summary>
        XBF,

        /// <summary>
        /// Can, rectangular
        /// </summary>
        XCA,

        /// <summary>
        /// Cask
        /// </summary>
        XCK,

        /// <summary>
        /// Cartridge
        /// Package containing a charge such as propelling explosive for firearms or ink toner for a printer.
        /// </summary>
        XCQ,

        /// <summary>
        /// Case
        /// </summary>
        XCS,

        /// <summary>
        /// Can, cylindrical
        /// </summary>
        XCX,

        /// <summary>
        /// Flask
        /// </summary>
        XFL,

        /// <summary>
        /// Receptacle, glass
        /// Containment vessel made of glass for retaining substances or articles.
        /// </summary>
        XGR,

        /// <summary>
        /// Unpacked or unpackaged
        /// </summary>
        XNE,

        /// <summary>
        /// Container, outer
        /// A type of containment box that serves as the outer shipping container, not otherwise specified as transport equipment.
        /// </summary>
        XOU,
		
		/// <summary>
        /// Pouch
        /// </summary>
        XPO,

        /// <summary>
        /// Pot
        /// </summary>
        XPT,

        /// <summary>
        /// Spool
        /// </summary>
        XSO,
		
		/// <summary>
        /// Bag, plastics film 
        /// </summary>
        XXD,
        
        /// <summary>
        /// Pallet, wooden
        /// </summary>
        X8A,

        /// <summary>
        /// Crate, multiple layer, cardboard
        /// </summary>
        XDC,

        /// <summary>
        /// Cage, roll
        /// </summary>
        XCW,

        /// <summary>
        /// Sack, multi-wall
        /// </summary>
        XMS,
		
		/// <summary>
        /// Unit
        /// </summary>
        XUN,

        /// <summary>
        /// inch
        /// </summary>
        INH,

        /// <summary>
        /// square inch
        /// </summary>
        INK,

        /// <summary>
        /// cubic inch
        /// </summary>
        INQ,

        /// <summary>
        /// bar [unit of pressure]
        /// </summary>
        BAR,

        /// <summary>
        /// gigawatt hour
        /// </summary>
        GWH,

        /// <summary>
        /// Container, not otherwise specified as transport equipment
        /// </summary>
        XCN,

        /// <summary>
        /// Cylinder
        /// </summary>
        XCY,

        /// <summary>
        /// Coil
        /// </summary>
        XCL,

        /// <summary>
        /// Envelope
        /// </summary>
        XEN,

        /// <summary>
        /// Jar
        /// </summary>
        XJR,

        /// <summary>
        /// Keg
        /// </summary>
        XKG,

        /// <summary>
        /// Pail
        /// </summary>
        XPL,

        /// <summary>
        /// Reel
        /// </summary>
        XRL,

        /// <summary>
        /// Sachet
        /// </summary>
        XSH,

        /// <summary>
        /// Vat
        /// </summary>
        XVA,

        /// <summary>
        /// Vial
        /// </summary>
        XVI,

        /// <summary>
        /// ton-force (US short)
        /// </summary>
        L94,

        /// <summary>
        /// group
        /// </summary>
        [EnumStringValue("10")]
        _10,

        /// <summary>
        /// outfit
        /// </summary>
        [EnumStringValue("11")]
        _11,

        /// <summary>
        /// ration
        /// </summary>
        [EnumStringValue("13")]
        _13,

        /// <summary>
        /// shot
        /// </summary>
        [EnumStringValue("14")]
        _14,

        /// <summary>
        /// stick, military
        /// </summary>
        [EnumStringValue("15")]
        _15,

        /// <summary>
        /// twenty foot container
        /// </summary>
        [EnumStringValue("20")]
        _20,

        /// <summary>
        /// forty foot container
        /// </summary>
        [EnumStringValue("21")]
        _21,

        /// <summary>
        /// decilitre per gram
        /// </summary>
        [EnumStringValue("22")]
        _22,

        /// <summary>
        /// gram per cubic centimetre
        /// </summary>
        [EnumStringValue("23")]
        _23,

        /// <summary>
        /// theoretical pound
        /// </summary>
        [EnumStringValue("24")]
        _24,

        /// <summary>
        /// gram per square centimetre
        /// </summary>
        [EnumStringValue("25")]
        _25,

        /// <summary>
        /// theoretical ton
        /// </summary>
        [EnumStringValue("27")]
        _27,

        /// <summary>
        /// kilogram per square metre
        /// </summary>
        [EnumStringValue("28")]
        _28,

        /// <summary>
        /// kilopascal square metre per gram
        /// </summary>
        [EnumStringValue("33")]
        _33,

        /// <summary>
        /// kilopascal per millimetre
        /// </summary>
        [EnumStringValue("34")]
        _34,

        /// <summary>
        /// millilitre per square centimetre second
        /// </summary>
        [EnumStringValue("35")]
        _35,

        /// <summary>
        /// ounce per square foot
        /// </summary>
        [EnumStringValue("37")]
        _37,

        /// <summary>
        /// ounce per square foot per 0,01inch
        /// </summary>
        [EnumStringValue("38")]
        _38,

        /// <summary>
        /// millilitre per second
        /// </summary>
        [EnumStringValue("40")]
        _40,

        /// <summary>
        /// millilitre per minute
        /// </summary>
        [EnumStringValue("41")]
        _41,

        /// <summary>
        /// sitas
        /// </summary>
        [EnumStringValue("56")]
        _56,

        /// <summary>
        /// mesh
        /// </summary>
        [EnumStringValue("57")]
        _57,

        /// <summary>
        /// net kilogram
        /// </summary>
        [EnumStringValue("58")]
        _58,

        /// <summary>
        /// percent weight
        /// </summary>
        [EnumStringValue("60")]
        _60,

        /// <summary>
        /// part per billion (US)
        /// </summary>
        [EnumStringValue("61")]
        _61,

        /// <summary>
        /// millipascal
        /// </summary>
        [EnumStringValue("74")]
        _74,

        /// <summary>
        /// milli-inch
        /// </summary>
        [EnumStringValue("77")]
        _77,

        /// <summary>
        /// pound per square inch absolute
        /// </summary>
        [EnumStringValue("80")]
        _80,

        /// <summary>
        /// henry
        /// </summary>
        [EnumStringValue("81")]
        _81,

        /// <summary>
        /// foot pound-force
        /// </summary>
        [EnumStringValue("85")]
        _85,

        /// <summary>
        /// pound per cubic foot
        /// </summary>
        [EnumStringValue("87")]
        _87,

        /// <summary>
        /// poise
        /// </summary>
        [EnumStringValue("89")]
        _89,

        /// <summary>
        /// stokes
        /// </summary>
        [EnumStringValue("91")]
        _91,

        /// <summary>
        /// fixed rate
        /// </summary>
        [EnumStringValue("1I")]
        _1I,

        /// <summary>
        /// radian per second
        /// </summary>
        [EnumStringValue("2A")]
        _2A,

        /// <summary>
        /// radian per second squared
        /// </summary>
        [EnumStringValue("2B")]
        _2B,

        /// <summary>
        /// roentgen
        /// </summary>
        [EnumStringValue("2C")]
        _2C,

        /// <summary>
        /// volt AC
        /// </summary>
        [EnumStringValue("2G")]
        _2G,

        /// <summary>
        /// volt DC
        /// </summary>
        [EnumStringValue("2H")]
        _2H,

        /// <summary>
        /// British thermal unit (international table) per hour
        /// </summary>
        [EnumStringValue("2I")]
        _2I,

        /// <summary>
        /// cubic centimetre per second
        /// </summary>
        [EnumStringValue("2J")]
        _2J,

        /// <summary>
        /// cubic foot per hour
        /// </summary>
        [EnumStringValue("2K")]
        _2K,

        /// <summary>
        /// cubic foot per minute
        /// </summary>
        [EnumStringValue("2L")]
        _2L,

        /// <summary>
        /// centimetre per second
        /// </summary>
        [EnumStringValue("2M")]
        _2M,

        /// <summary>
        /// decibel
        /// </summary>
        [EnumStringValue("2N")]
        _2N,

        /// <summary>
        /// kilobyte
        /// </summary>
        [EnumStringValue("2P")]
        _2P,

        /// <summary>
        /// kilobecquerel
        /// </summary>
        [EnumStringValue("2Q")]
        _2Q,

        /// <summary>
        /// kilocurie
        /// </summary>
        [EnumStringValue("2R")]
        _2R,

        /// <summary>
        /// megagram
        /// </summary>
        [EnumStringValue("2U")]
        _2U,

        /// <summary>
        /// metre per minute
        /// </summary>
        [EnumStringValue("2X")]
        _2X,

        /// <summary>
        /// milliroentgen
        /// </summary>
        [EnumStringValue("2Y")]
        _2Y,

        /// <summary>
        /// millivolt
        /// </summary>
        [EnumStringValue("2Z")]
        _2Z,

        /// <summary>
        /// manmonth
        /// </summary>
        [EnumStringValue("3C")]
        _3C,

        /// <summary>
        /// centistokes
        /// </summary>
        [EnumStringValue("4C")]
        _4C,

        /// <summary>
        /// micrometre (micron)
        /// </summary>
        [EnumStringValue("4H")]
        _4H,

        /// <summary>
        /// milliampere
        /// </summary>
        [EnumStringValue("4K")]
        _4K,

        /// <summary>
        /// megabyte
        /// </summary>
        [EnumStringValue("4L")]
        _4L,

        /// <summary>
        /// milligram per hour
        /// </summary>
        [EnumStringValue("4M")]
        _4M,

        /// <summary>
        /// microfarad
        /// </summary>
        [EnumStringValue("4O")]
        _4O,

        /// <summary>
        /// newton per metre
        /// </summary>
        [EnumStringValue("4P")]
        _4P,

        /// <summary>
        /// ounce inch
        /// </summary>
        [EnumStringValue("4Q")]
        _4Q,

        /// <summary>
        /// ounce foot
        /// </summary>
        [EnumStringValue("4R")]
        _4R,

        /// <summary>
        /// picofarad
        /// </summary>
        [EnumStringValue("4T")]
        _4T,

        /// <summary>
        /// pound per hour
        /// </summary>
        [EnumStringValue("4U")]
        _4U,

        /// <summary>
        /// ton (US) per hour
        /// </summary>
        [EnumStringValue("4W")]
        _4W,

        /// <summary>
        /// kilolitre per hour
        /// </summary>
        [EnumStringValue("4X")]
        _4X,

        /// <summary>
        /// barrel (US) per minute
        /// </summary>
        [EnumStringValue("5A")]
        _5A,

        /// <summary>
        /// MMSCF/day
        /// </summary>
        [EnumStringValue("5E")]
        _5E,

        /// <summary>
        /// hydraulic horse power
        /// </summary>
        [EnumStringValue("5J")]
        _5J,

        /// <summary>
        /// ampere square metre per joule second
        /// </summary>
        [EnumStringValue("A10")]
        A10,

        /// <summary>
        /// angstrom
        /// </summary>
        [EnumStringValue("A11")]
        A11,

        /// <summary>
        /// astronomical unit
        /// </summary>
        [EnumStringValue("A12")]
        A12,

        /// <summary>
        /// attojoule
        /// </summary>
        [EnumStringValue("A13")]
        A13,

        /// <summary>
        /// barn
        /// </summary>
        [EnumStringValue("A14")]
        A14,

        /// <summary>
        /// barn per electronvolt
        /// </summary>
        [EnumStringValue("A15")]
        A15,

        /// <summary>
        /// barn per steradian electronvolt
        /// </summary>
        [EnumStringValue("A16")]
        A16,

        /// <summary>
        /// barn per steradian
        /// </summary>
        [EnumStringValue("A17")]
        A17,

        /// <summary>
        /// becquerel per kilogram
        /// </summary>
        [EnumStringValue("A18")]
        A18,

        /// <summary>
        /// becquerel per cubic metre
        /// </summary>
        [EnumStringValue("A19")]
        A19,

        /// <summary>
        /// ampere per centimetre
        /// </summary>
        [EnumStringValue("A2")]
        A2,

        /// <summary>
        /// British thermal unit (international table) per second square foot degree Rankine
        /// </summary>
        [EnumStringValue("A20")]
        A20,

        /// <summary>
        /// British thermal unit (international table) per pound degree Rankine
        /// </summary>
        [EnumStringValue("A21")]
        A21,

        /// <summary>
        /// British thermal unit (international table) per second foot degree Rankine
        /// </summary>
        [EnumStringValue("A22")]
        A22,

        /// <summary>
        /// British thermal unit (international table) per hour square foot degree Rankine
        /// </summary>
        [EnumStringValue("A23")]
        A23,

        /// <summary>
        /// candela per square metre
        /// </summary>
        [EnumStringValue("A24")]
        A24,

        /// <summary>
        /// coulomb metre
        /// </summary>
        [EnumStringValue("A26")]
        A26,

        /// <summary>
        /// coulomb metre squared per volt
        /// </summary>
        [EnumStringValue("A27")]
        A27,

        /// <summary>
        /// coulomb per cubic centimetre
        /// </summary>
        [EnumStringValue("A28")]
        A28,

        /// <summary>
        /// coulomb per cubic metre
        /// </summary>
        [EnumStringValue("A29")]
        A29,

        /// <summary>
        /// ampere per millimetre
        /// </summary>
        [EnumStringValue("A3")]
        A3,

        /// <summary>
        /// coulomb per cubic millimetre
        /// </summary>
        [EnumStringValue("A30")]
        A30,

        /// <summary>
        /// coulomb per kilogram second
        /// </summary>
        [EnumStringValue("A31")]
        A31,

        /// <summary>
        /// coulomb per mole
        /// </summary>
        [EnumStringValue("A32")]
        A32,

        /// <summary>
        /// coulomb per square centimetre
        /// </summary>
        [EnumStringValue("A33")]
        A33,

        /// <summary>
        /// coulomb per square metre
        /// </summary>
        [EnumStringValue("A34")]
        A34,

        /// <summary>
        /// coulomb per square millimetre
        /// </summary>
        [EnumStringValue("A35")]
        A35,

        /// <summary>
        /// cubic centimetre per mole
        /// </summary>
        [EnumStringValue("A36")]
        A36,

        /// <summary>
        /// cubic decimetre per mole
        /// </summary>
        [EnumStringValue("A37")]
        A37,

        /// <summary>
        /// cubic metre per coulomb
        /// </summary>
        [EnumStringValue("A38")]
        A38,

        /// <summary>
        /// cubic metre per kilogram
        /// </summary>
        [EnumStringValue("A39")]
        A39,

        /// <summary>
        /// ampere per square centimetre
        /// </summary>
        [EnumStringValue("A4")]
        A4,

        /// <summary>
        /// cubic metre per mole
        /// </summary>
        [EnumStringValue("A40")]
        A40,

        /// <summary>
        /// ampere per square metre
        /// </summary>
        [EnumStringValue("A41")]
        A41,

        /// <summary>
        /// curie per kilogram
        /// </summary>
        [EnumStringValue("A42")]
        A42,

        /// <summary>
        /// deadweight tonnage
        /// </summary>
        [EnumStringValue("A43")]
        A43,

        /// <summary>
        /// decalitre
        /// </summary>
        [EnumStringValue("A44")]
        A44,

        /// <summary>
        /// decametre
        /// </summary>
        [EnumStringValue("A45")]
        A45,

        /// <summary>
        /// decitex
        /// </summary>
        [EnumStringValue("A47")]
        A47,

        /// <summary>
        /// degree Rankine
        /// </summary>
        [EnumStringValue("A48")]
        A48,

        /// <summary>
        /// denier
        /// </summary>
        [EnumStringValue("A49")]
        A49,

        /// <summary>
        /// ampere square metre
        /// </summary>
        [EnumStringValue("A5")]
        A5,

        /// <summary>
        /// electronvolt
        /// </summary>
        [EnumStringValue("A53")]
        A53,

        /// <summary>
        /// electronvolt per metre
        /// </summary>
        [EnumStringValue("A54")]
        A54,

        /// <summary>
        /// electronvolt square metre
        /// </summary>
        [EnumStringValue("A55")]
        A55,

        /// <summary>
        /// electronvolt square metre per kilogram
        /// </summary>
        [EnumStringValue("A56")]
        A56,

        /// <summary>
        /// 8-part cloud cover
        /// </summary>
        [EnumStringValue("A59")]
        A59,

        /// <summary>
        /// ampere per square metre kelvin squared
        /// </summary>
        [EnumStringValue("A6")]
        A6,

        /// <summary>
        /// exajoule
        /// </summary>
        [EnumStringValue("A68")]
        A68,

        /// <summary>
        /// farad per metre
        /// </summary>
        [EnumStringValue("A69")]
        A69,

        /// <summary>
        /// ampere per square millimetre
        /// </summary>
        [EnumStringValue("A7")]
        A7,

        /// <summary>
        /// femtojoule
        /// </summary>
        [EnumStringValue("A70")]
        A70,

        /// <summary>
        /// femtometre
        /// </summary>
        [EnumStringValue("A71")]
        A71,

        /// <summary>
        /// foot per second squared
        /// </summary>
        [EnumStringValue("A73")]
        A73,

        /// <summary>
        /// foot pound-force per second
        /// </summary>
        [EnumStringValue("A74")]
        A74,

        /// <summary>
        /// freight ton
        /// </summary>
        [EnumStringValue("A75")]
        A75,

        /// <summary>
        /// gal
        /// </summary>
        [EnumStringValue("A76")]
        A76,

        /// <summary>
        /// ampere second
        /// </summary>
        [EnumStringValue("A8")]
        A8,

        /// <summary>
        /// gigacoulomb per cubic metre
        /// </summary>
        [EnumStringValue("A84")]
        A84,

        /// <summary>
        /// gigaelectronvolt
        /// </summary>
        [EnumStringValue("A85")]
        A85,

        /// <summary>
        /// gigahertz
        /// </summary>
        [EnumStringValue("A86")]
        A86,

        /// <summary>
        /// gigaohm
        /// </summary>
        [EnumStringValue("A87")]
        A87,

        /// <summary>
        /// gigaohm metre
        /// </summary>
        [EnumStringValue("A88")]
        A88,

        /// <summary>
        /// gigapascal
        /// </summary>
        [EnumStringValue("A89")]
        A89,

        /// <summary>
        /// rate
        /// </summary>
        [EnumStringValue("A9")]
        A9,

        /// <summary>
        /// gigawatt
        /// </summary>
        [EnumStringValue("A90")]
        A90,

        /// <summary>
        /// gon
        /// </summary>
        [EnumStringValue("A91")]
        A91,

        /// <summary>
        /// gram per cubic metre
        /// </summary>
        [EnumStringValue("A93")]
        A93,

        /// <summary>
        /// gram per mole
        /// </summary>
        [EnumStringValue("A94")]
        A94,

        /// <summary>
        /// gray
        /// </summary>
        [EnumStringValue("A95")]
        A95,

        /// <summary>
        /// gray per second
        /// </summary>
        [EnumStringValue("A96")]
        A96,

        /// <summary>
        /// hectopascal
        /// </summary>
        [EnumStringValue("A97")]
        A97,

        /// <summary>
        /// henry per metre
        /// </summary>
        [EnumStringValue("A98")]
        A98,

        /// <summary>
        /// bit
        /// </summary>
        [EnumStringValue("A99")]
        A99,

        /// <summary>
        /// ball
        /// </summary>
        [EnumStringValue("AA")]
        AA,

        /// <summary>
        /// acre
        /// </summary>
        [EnumStringValue("ACR")]
        ACR,

        /// <summary>
        /// byte
        /// </summary>
        [EnumStringValue("AD")]
        AD,

        /// <summary>
        /// ampere per metre
        /// </summary>
        [EnumStringValue("AE")]
        AE,

        /// <summary>
        /// additional minute
        /// </summary>
        [EnumStringValue("AH")]
        AH,

        /// <summary>
        /// average minute per call
        /// </summary>
        [EnumStringValue("AI")]
        AI,

        /// <summary>
        /// fathom
        /// </summary>
        [EnumStringValue("AK")]
        AK,

        /// <summary>
        /// access line
        /// </summary>
        [EnumStringValue("AL")]
        AL,

        /// <summary>
        /// ampere hour
        /// </summary>
        [EnumStringValue("AMH")]
        AMH,

        /// <summary>
        /// ampere
        /// </summary>
        [EnumStringValue("AMP")]
        AMP,

        /// <summary>
        /// troy ounce or apothecary ounce
        /// </summary>
        [EnumStringValue("APZ")]
        APZ,

        /// <summary>
        /// anti-hemophilic factor (AHF) unit
        /// </summary>
        [EnumStringValue("AQ")]
        AQ,

        /// <summary>
        /// assortment
        /// </summary>
        [EnumStringValue("AS")]
        AS,

        /// <summary>
        /// alcoholic strength by mass
        /// </summary>
        [EnumStringValue("ASM")]
        ASM,

        /// <summary>
        /// alcoholic strength by volume
        /// </summary>
        [EnumStringValue("ASU")]
        ASU,

        /// <summary>
        /// standard atmosphere
        /// </summary>
        [EnumStringValue("ATM")]
        ATM,

        /// <summary>
        /// american wire gauge
        /// </summary>
        [EnumStringValue("AWG")]
        AWG,

        /// <summary>
        /// assembly
        /// </summary>
        [EnumStringValue("AY")]
        AY,

        /// <summary>
        /// British thermal unit (international table) per pound
        /// </summary>
        [EnumStringValue("AZ")]
        AZ,

        /// <summary>
        /// barrel (US) per day
        /// </summary>
        [EnumStringValue("B1")]
        B1,

        /// <summary>
        /// bit per second
        /// </summary>
        [EnumStringValue("B10")]
        B10,

        /// <summary>
        /// joule per kilogram kelvin
        /// </summary>
        [EnumStringValue("B11")]
        B11,

        /// <summary>
        /// joule per metre
        /// </summary>
        [EnumStringValue("B12")]
        B12,

        /// <summary>
        /// joule per square metre
        /// </summary>
        [EnumStringValue("B13")]
        B13,

        /// <summary>
        /// joule per metre to the fourth power
        /// </summary>
        [EnumStringValue("B14")]
        B14,

        /// <summary>
        /// joule per mole
        /// </summary>
        [EnumStringValue("B15")]
        B15,

        /// <summary>
        /// joule per mole kelvin
        /// </summary>
        [EnumStringValue("B16")]
        B16,

        /// <summary>
        /// credit
        /// </summary>
        [EnumStringValue("B17")]
        B17,

        /// <summary>
        /// joule second
        /// </summary>
        [EnumStringValue("B18")]
        B18,

        /// <summary>
        /// digit
        /// </summary>
        [EnumStringValue("B19")]
        B19,

        /// <summary>
        /// joule square metre per kilogram
        /// </summary>
        [EnumStringValue("B20")]
        B20,

        /// <summary>
        /// kelvin per watt
        /// </summary>
        [EnumStringValue("B21")]
        B21,

        /// <summary>
        /// kiloampere
        /// </summary>
        [EnumStringValue("B22")]
        B22,

        /// <summary>
        /// kiloampere per square metre
        /// </summary>
        [EnumStringValue("B23")]
        B23,

        /// <summary>
        /// kiloampere per metre
        /// </summary>
        [EnumStringValue("B24")]
        B24,

        /// <summary>
        /// kilobecquerel per kilogram
        /// </summary>
        [EnumStringValue("B25")]
        B25,

        /// <summary>
        /// kilocoulomb
        /// </summary>
        [EnumStringValue("B26")]
        B26,

        /// <summary>
        /// kilocoulomb per cubic metre
        /// </summary>
        [EnumStringValue("B27")]
        B27,

        /// <summary>
        /// kilocoulomb per square metre
        /// </summary>
        [EnumStringValue("B28")]
        B28,

        /// <summary>
        /// kiloelectronvolt
        /// </summary>
        [EnumStringValue("B29")]
        B29,

        /// <summary>
        /// batting pound
        /// </summary>
        [EnumStringValue("B3")]
        B3,

        /// <summary>
        /// gibibit
        /// </summary>
        [EnumStringValue("B30")]
        B30,

        /// <summary>
        /// kilogram metre per second
        /// </summary>
        [EnumStringValue("B31")]
        B31,

        /// <summary>
        /// kilogram metre squared
        /// </summary>
        [EnumStringValue("B32")]
        B32,

        /// <summary>
        /// kilogram metre squared per second
        /// </summary>
        [EnumStringValue("B33")]
        B33,

        /// <summary>
        /// kilogram per cubic decimetre
        /// </summary>
        [EnumStringValue("B34")]
        B34,

        /// <summary>
        /// kilogram per litre
        /// </summary>
        [EnumStringValue("B35")]
        B35,

        /// <summary>
        /// barrel, imperial
        /// </summary>
        [EnumStringValue("B4")]
        B4,

        /// <summary>
        /// kilojoule per kelvin
        /// </summary>
        [EnumStringValue("B41")]
        B41,

        /// <summary>
        /// kilojoule per kilogram
        /// </summary>
        [EnumStringValue("B42")]
        B42,

        /// <summary>
        /// kilojoule per kilogram kelvin
        /// </summary>
        [EnumStringValue("B43")]
        B43,

        /// <summary>
        /// kilojoule per mole
        /// </summary>
        [EnumStringValue("B44")]
        B44,

        /// <summary>
        /// kilomole
        /// </summary>
        [EnumStringValue("B45")]
        B45,

        /// <summary>
        /// kilomole per cubic metre
        /// </summary>
        [EnumStringValue("B46")]
        B46,

        /// <summary>
        /// kilonewton
        /// </summary>
        [EnumStringValue("B47")]
        B47,

        /// <summary>
        /// kilonewton metre
        /// </summary>
        [EnumStringValue("B48")]
        B48,

        /// <summary>
        /// kiloohm
        /// </summary>
        [EnumStringValue("B49")]
        B49,

        /// <summary>
        /// kiloohm metre
        /// </summary>
        [EnumStringValue("B50")]
        B50,

        /// <summary>
        /// kilosecond
        /// </summary>
        [EnumStringValue("B52")]
        B52,

        /// <summary>
        /// kilosiemens
        /// </summary>
        [EnumStringValue("B53")]
        B53,

        /// <summary>
        /// kilosiemens per metre
        /// </summary>
        [EnumStringValue("B54")]
        B54,

        /// <summary>
        /// kilovolt per metre
        /// </summary>
        [EnumStringValue("B55")]
        B55,

        /// <summary>
        /// kiloweber per metre
        /// </summary>
        [EnumStringValue("B56")]
        B56,

        /// <summary>
        /// light year
        /// </summary>
        [EnumStringValue("B57")]
        B57,

        /// <summary>
        /// litre per mole
        /// </summary>
        [EnumStringValue("B58")]
        B58,

        /// <summary>
        /// lumen hour
        /// </summary>
        [EnumStringValue("B59")]
        B59,

        /// <summary>
        /// lumen per square metre
        /// </summary>
        [EnumStringValue("B60")]
        B60,

        /// <summary>
        /// lumen per watt
        /// </summary>
        [EnumStringValue("B61")]
        B61,

        /// <summary>
        /// lumen second
        /// </summary>
        [EnumStringValue("B62")]
        B62,

        /// <summary>
        /// lux hour
        /// </summary>
        [EnumStringValue("B63")]
        B63,

        /// <summary>
        /// lux second
        /// </summary>
        [EnumStringValue("B64")]
        B64,

        /// <summary>
        /// megaampere per square metre
        /// </summary>
        [EnumStringValue("B66")]
        B66,

        /// <summary>
        /// megabecquerel per kilogram
        /// </summary>
        [EnumStringValue("B67")]
        B67,

        /// <summary>
        /// gigabit
        /// </summary>
        [EnumStringValue("B68")]
        B68,

        /// <summary>
        /// megacoulomb per cubic metre
        /// </summary>
        [EnumStringValue("B69")]
        B69,

        /// <summary>
        /// cycle
        /// </summary>
        [EnumStringValue("B7")]
        B7,

        /// <summary>
        /// megacoulomb per square metre
        /// </summary>
        [EnumStringValue("B70")]
        B70,

        /// <summary>
        /// megaelectronvolt
        /// </summary>
        [EnumStringValue("B71")]
        B71,

        /// <summary>
        /// megagram per cubic metre
        /// </summary>
        [EnumStringValue("B72")]
        B72,

        /// <summary>
        /// meganewton
        /// </summary>
        [EnumStringValue("B73")]
        B73,

        /// <summary>
        /// meganewton metre
        /// </summary>
        [EnumStringValue("B74")]
        B74,

        /// <summary>
        /// megaohm
        /// </summary>
        [EnumStringValue("B75")]
        B75,

        /// <summary>
        /// megaohm metre
        /// </summary>
        [EnumStringValue("B76")]
        B76,

        /// <summary>
        /// megasiemens per metre
        /// </summary>
        [EnumStringValue("B77")]
        B77,

        /// <summary>
        /// megavolt
        /// </summary>
        [EnumStringValue("B78")]
        B78,

        /// <summary>
        /// megavolt per metre
        /// </summary>
        [EnumStringValue("B79")]
        B79,

        /// <summary>
        /// joule per cubic metre
        /// </summary>
        [EnumStringValue("B8")]
        B8,

        /// <summary>
        /// gigabit per second
        /// </summary>
        [EnumStringValue("B80")]
        B80,

        /// <summary>
        /// reciprocal metre squared reciprocal second
        /// </summary>
        [EnumStringValue("B81")]
        B81,

        /// <summary>
        /// inch per linear foot
        /// </summary>
        [EnumStringValue("B82")]
        B82,

        /// <summary>
        /// metre to the fourth power
        /// </summary>
        [EnumStringValue("B83")]
        B83,

        /// <summary>
        /// microampere
        /// </summary>
        [EnumStringValue("B84")]
        B84,

        /// <summary>
        /// microbar
        /// </summary>
        [EnumStringValue("B85")]
        B85,

        /// <summary>
        /// microcoulomb
        /// </summary>
        [EnumStringValue("B86")]
        B86,

        /// <summary>
        /// microcoulomb per cubic metre
        /// </summary>
        [EnumStringValue("B87")]
        B87,

        /// <summary>
        /// microcoulomb per square metre
        /// </summary>
        [EnumStringValue("B88")]
        B88,

        /// <summary>
        /// microfarad per metre
        /// </summary>
        [EnumStringValue("B89")]
        B89,

        /// <summary>
        /// microhenry
        /// </summary>
        [EnumStringValue("B90")]
        B90,

        /// <summary>
        /// microhenry per metre
        /// </summary>
        [EnumStringValue("B91")]
        B91,

        /// <summary>
        /// micronewton
        /// </summary>
        [EnumStringValue("B92")]
        B92,

        /// <summary>
        /// micronewton metre
        /// </summary>
        [EnumStringValue("B93")]
        B93,

        /// <summary>
        /// microohm
        /// </summary>
        [EnumStringValue("B94")]
        B94,

        /// <summary>
        /// microohm metre
        /// </summary>
        [EnumStringValue("B95")]
        B95,

        /// <summary>
        /// micropascal
        /// </summary>
        [EnumStringValue("B96")]
        B96,

        /// <summary>
        /// microradian
        /// </summary>
        [EnumStringValue("B97")]
        B97,

        /// <summary>
        /// microsecond
        /// </summary>
        [EnumStringValue("B98")]
        B98,

        /// <summary>
        /// microsiemens
        /// </summary>
        [EnumStringValue("B99")]
        B99,

        /// <summary>
        /// base box
        /// </summary>
        [EnumStringValue("BB")]
        BB,

        /// <summary>
        /// board foot
        /// </summary>
        [EnumStringValue("BFT")]
        BFT,

        /// <summary>
        /// brake horse power
        /// </summary>
        [EnumStringValue("BHP")]
        BHP,

        /// <summary>
        /// billion (EUR)
        /// </summary>
        [EnumStringValue("BIL")]
        BIL,

        /// <summary>
        /// dry barrel (US)
        /// </summary>
        [EnumStringValue("BLD")]
        BLD,

        /// <summary>
        /// barrel (US)
        /// </summary>
        [EnumStringValue("BLL")]
        BLL,

        /// <summary>
        /// hundred board foot
        /// </summary>
        [EnumStringValue("BP")]
        BP,

        /// <summary>
        /// beats per minute
        /// </summary>
        [EnumStringValue("BPM")]
        BPM,

        /// <summary>
        /// British thermal unit (international table)
        /// </summary>
        [EnumStringValue("BTU")]
        BTU,

        /// <summary>
        /// bushel (US)
        /// </summary>
        [EnumStringValue("BUA")]
        BUA,

        /// <summary>
        /// bushel (UK)
        /// </summary>
        [EnumStringValue("BUI")]
        BUI,

        /// <summary>
        /// call
        /// </summary>
        [EnumStringValue("C0")]
        C0,

        /// <summary>
        /// millifarad
        /// </summary>
        [EnumStringValue("C10")]
        C10,

        /// <summary>
        /// milligal
        /// </summary>
        [EnumStringValue("C11")]
        C11,

        /// <summary>
        /// milligram per metre
        /// </summary>
        [EnumStringValue("C12")]
        C12,

        /// <summary>
        /// milligray
        /// </summary>
        [EnumStringValue("C13")]
        C13,

        /// <summary>
        /// millihenry
        /// </summary>
        [EnumStringValue("C14")]
        C14,

        /// <summary>
        /// millijoule
        /// </summary>
        [EnumStringValue("C15")]
        C15,

        /// <summary>
        /// millimetre per second
        /// </summary>
        [EnumStringValue("C16")]
        C16,

        /// <summary>
        /// millimetre squared per second
        /// </summary>
        [EnumStringValue("C17")]
        C17,

        /// <summary>
        /// millimole
        /// </summary>
        [EnumStringValue("C18")]
        C18,

        /// <summary>
        /// mole per kilogram
        /// </summary>
        [EnumStringValue("C19")]
        C19,

        /// <summary>
        /// millinewton
        /// </summary>
        [EnumStringValue("C20")]
        C20,

        /// <summary>
        /// kibibit
        /// </summary>
        [EnumStringValue("C21")]
        C21,

        /// <summary>
        /// millinewton per metre
        /// </summary>
        [EnumStringValue("C22")]
        C22,

        /// <summary>
        /// milliohm metre
        /// </summary>
        [EnumStringValue("C23")]
        C23,

        /// <summary>
        /// millipascal second
        /// </summary>
        [EnumStringValue("C24")]
        C24,

        /// <summary>
        /// milliradian
        /// </summary>
        [EnumStringValue("C25")]
        C25,

        /// <summary>
        /// millisiemens
        /// </summary>
        [EnumStringValue("C27")]
        C27,

        /// <summary>
        /// millisievert
        /// </summary>
        [EnumStringValue("C28")]
        C28,

        /// <summary>
        /// millitesla
        /// </summary>
        [EnumStringValue("C29")]
        C29,

        /// <summary>
        /// microvolt per metre
        /// </summary>
        [EnumStringValue("C3")]
        C3,

        /// <summary>
        /// millivolt per metre
        /// </summary>
        [EnumStringValue("C30")]
        C30,

        /// <summary>
        /// milliwatt
        /// </summary>
        [EnumStringValue("C31")]
        C31,

        /// <summary>
        /// milliwatt per square metre
        /// </summary>
        [EnumStringValue("C32")]
        C32,

        /// <summary>
        /// milliweber
        /// </summary>
        [EnumStringValue("C33")]
        C33,

        /// <summary>
        /// mole
        /// </summary>
        [EnumStringValue("C34")]
        C34,

        /// <summary>
        /// mole per cubic decimetre
        /// </summary>
        [EnumStringValue("C35")]
        C35,

        /// <summary>
        /// mole per cubic metre
        /// </summary>
        [EnumStringValue("C36")]
        C36,

        /// <summary>
        /// kilobit
        /// </summary>
        [EnumStringValue("C37")]
        C37,

        /// <summary>
        /// mole per litre
        /// </summary>
        [EnumStringValue("C38")]
        C38,

        /// <summary>
        /// nanoampere
        /// </summary>
        [EnumStringValue("C39")]
        C39,

        /// <summary>
        /// nanocoulomb
        /// </summary>
        [EnumStringValue("C40")]
        C40,

        /// <summary>
        /// nanofarad
        /// </summary>
        [EnumStringValue("C41")]
        C41,

        /// <summary>
        /// nanofarad per metre
        /// </summary>
        [EnumStringValue("C42")]
        C42,

        /// <summary>
        /// nanohenry
        /// </summary>
        [EnumStringValue("C43")]
        C43,

        /// <summary>
        /// nanohenry per metre
        /// </summary>
        [EnumStringValue("C44")]
        C44,

        /// <summary>
        /// nanometre
        /// </summary>
        [EnumStringValue("C45")]
        C45,

        /// <summary>
        /// nanoohm metre
        /// </summary>
        [EnumStringValue("C46")]
        C46,

        /// <summary>
        /// nanosecond
        /// </summary>
        [EnumStringValue("C47")]
        C47,

        /// <summary>
        /// nanotesla
        /// </summary>
        [EnumStringValue("C48")]
        C48,

        /// <summary>
        /// nanowatt
        /// </summary>
        [EnumStringValue("C49")]
        C49,

        /// <summary>
        /// neper
        /// </summary>
        [EnumStringValue("C50")]
        C50,

        /// <summary>
        /// neper per second
        /// </summary>
        [EnumStringValue("C51")]
        C51,

        /// <summary>
        /// picometre
        /// </summary>
        [EnumStringValue("C52")]
        C52,

        /// <summary>
        /// newton metre second
        /// </summary>
        [EnumStringValue("C53")]
        C53,

        /// <summary>
        /// newton metre squared per kilogram squared
        /// </summary>
        [EnumStringValue("C54")]
        C54,

        /// <summary>
        /// newton per square metre
        /// </summary>
        [EnumStringValue("C55")]
        C55,

        /// <summary>
        /// newton per square millimetre
        /// </summary>
        [EnumStringValue("C56")]
        C56,

        /// <summary>
        /// newton second
        /// </summary>
        [EnumStringValue("C57")]
        C57,

        /// <summary>
        /// newton second per metre
        /// </summary>
        [EnumStringValue("C58")]
        C58,

        /// <summary>
        /// octave
        /// </summary>
        [EnumStringValue("C59")]
        C59,

        /// <summary>
        /// ohm centimetre
        /// </summary>
        [EnumStringValue("C60")]
        C60,

        /// <summary>
        /// ohm metre
        /// </summary>
        [EnumStringValue("C61")]
        C61,

        /// <summary>
        /// parsec
        /// </summary>
        [EnumStringValue("C63")]
        C63,

        /// <summary>
        /// pascal per kelvin
        /// </summary>
        [EnumStringValue("C64")]
        C64,

        /// <summary>
        /// pascal second
        /// </summary>
        [EnumStringValue("C65")]
        C65,

        /// <summary>
        /// pascal second per cubic metre
        /// </summary>
        [EnumStringValue("C66")]
        C66,

        /// <summary>
        /// pascal second per metre
        /// </summary>
        [EnumStringValue("C67")]
        C67,

        /// <summary>
        /// petajoule
        /// </summary>
        [EnumStringValue("C68")]
        C68,

        /// <summary>
        /// phon
        /// </summary>
        [EnumStringValue("C69")]
        C69,

        /// <summary>
        /// centipoise
        /// </summary>
        [EnumStringValue("C7")]
        C7,

        /// <summary>
        /// picoampere
        /// </summary>
        [EnumStringValue("C70")]
        C70,

        /// <summary>
        /// picocoulomb
        /// </summary>
        [EnumStringValue("C71")]
        C71,

        /// <summary>
        /// picofarad per metre
        /// </summary>
        [EnumStringValue("C72")]
        C72,

        /// <summary>
        /// picohenry
        /// </summary>
        [EnumStringValue("C73")]
        C73,

        /// <summary>
        /// kilobit per second
        /// </summary>
        [EnumStringValue("C74")]
        C74,

        /// <summary>
        /// picowatt
        /// </summary>
        [EnumStringValue("C75")]
        C75,

        /// <summary>
        /// picowatt per square metre
        /// </summary>
        [EnumStringValue("C76")]
        C76,

        /// <summary>
        /// pound-force
        /// </summary>
        [EnumStringValue("C78")]
        C78,

        /// <summary>
        /// kilovolt ampere hour
        /// </summary>
        [EnumStringValue("C79")]
        C79,

        /// <summary>
        /// millicoulomb per kilogram
        /// </summary>
        [EnumStringValue("C8")]
        C8,

        /// <summary>
        /// rad
        /// </summary>
        [EnumStringValue("C80")]
        C80,

        /// <summary>
        /// radian
        /// </summary>
        [EnumStringValue("C81")]
        C81,

        /// <summary>
        /// radian square metre per mole
        /// </summary>
        [EnumStringValue("C82")]
        C82,

        /// <summary>
        /// radian square metre per kilogram
        /// </summary>
        [EnumStringValue("C83")]
        C83,

        /// <summary>
        /// radian per metre
        /// </summary>
        [EnumStringValue("C84")]
        C84,

        /// <summary>
        /// reciprocal angstrom
        /// </summary>
        [EnumStringValue("C85")]
        C85,

        /// <summary>
        /// reciprocal cubic metre
        /// </summary>
        [EnumStringValue("C86")]
        C86,

        /// <summary>
        /// reciprocal cubic metre per second
        /// </summary>
        [EnumStringValue("C87")]
        C87,

        /// <summary>
        /// reciprocal electron volt per cubic metre
        /// </summary>
        [EnumStringValue("C88")]
        C88,

        /// <summary>
        /// reciprocal henry
        /// </summary>
        [EnumStringValue("C89")]
        C89,

        /// <summary>
        /// coil group
        /// </summary>
        [EnumStringValue("C9")]
        C9,

        /// <summary>
        /// reciprocal joule per cubic metre
        /// </summary>
        [EnumStringValue("C90")]
        C90,

        /// <summary>
        /// reciprocal kelvin or kelvin to the power minus one
        /// </summary>
        [EnumStringValue("C91")]
        C91,

        /// <summary>
        /// reciprocal metre
        /// </summary>
        [EnumStringValue("C92")]
        C92,

        /// <summary>
        /// reciprocal square metre
        /// </summary>
        [EnumStringValue("C93")]
        C93,

        /// <summary>
        /// reciprocal minute
        /// </summary>
        [EnumStringValue("C94")]
        C94,

        /// <summary>
        /// reciprocal mole
        /// </summary>
        [EnumStringValue("C95")]
        C95,

        /// <summary>
        /// reciprocal pascal or pascal to the power minus one
        /// </summary>
        [EnumStringValue("C96")]
        C96,

        /// <summary>
        /// reciprocal second
        /// </summary>
        [EnumStringValue("C97")]
        C97,

        /// <summary>
        /// reciprocal second per metre squared
        /// </summary>
        [EnumStringValue("C99")]
        C99,

        /// <summary>
        /// carrying capacity in metric ton
        /// </summary>
        [EnumStringValue("CCT")]
        CCT,

        /// <summary>
        /// candela
        /// </summary>
        [EnumStringValue("CDL")]
        CDL,

        /// <summary>
        /// card
        /// </summary>
        [EnumStringValue("CG")]
        CG,

        /// <summary>
        /// coulomb per kilogram
        /// </summary>
        [EnumStringValue("CKG")]
        CKG,

        /// <summary>
        /// cental (UK)
        /// </summary>
        [EnumStringValue("CNT")]
        CNT,

        /// <summary>
        /// coulomb
        /// </summary>
        [EnumStringValue("COU")]
        COU,

        /// <summary>
        /// content gram
        /// </summary>
        [EnumStringValue("CTG")]
        CTG,

        /// <summary>
        /// content ton (metric)
        /// </summary>
        [EnumStringValue("CTN")]
        CTN,

        /// <summary>
        /// hundred pound (cwt) / hundred weight (US)
        /// </summary>
        [EnumStringValue("CWA")]
        CWA,

        /// <summary>
        /// hundred weight (UK)
        /// </summary>
        [EnumStringValue("CWI")]
        CWI,

        /// <summary>
        /// kilowatt hour per hour
        /// </summary>
        [EnumStringValue("D03")]
        D03,

        /// <summary>
        /// lot  [unit of weight]
        /// </summary>
        [EnumStringValue("D04")]
        D04,

        /// <summary>
        /// reciprocal second per steradian
        /// </summary>
        [EnumStringValue("D1")]
        D1,

        /// <summary>
        /// siemens per metre
        /// </summary>
        [EnumStringValue("D10")]
        D10,

        /// <summary>
        /// mebibit
        /// </summary>
        [EnumStringValue("D11")]
        D11,

        /// <summary>
        /// siemens square metre per mole
        /// </summary>
        [EnumStringValue("D12")]
        D12,

        /// <summary>
        /// sievert
        /// </summary>
        [EnumStringValue("D13")]
        D13,

        /// <summary>
        /// sone
        /// </summary>
        [EnumStringValue("D15")]
        D15,

        /// <summary>
        /// square centimetre per erg
        /// </summary>
        [EnumStringValue("D16")]
        D16,

        /// <summary>
        /// square centimetre per steradian erg
        /// </summary>
        [EnumStringValue("D17")]
        D17,

        /// <summary>
        /// metre kelvin
        /// </summary>
        [EnumStringValue("D18")]
        D18,

        /// <summary>
        /// square metre kelvin per watt
        /// </summary>
        [EnumStringValue("D19")]
        D19,

        /// <summary>
        /// reciprocal second per steradian metre squared
        /// </summary>
        [EnumStringValue("D2")]
        D2,

        /// <summary>
        /// square metre per joule
        /// </summary>
        [EnumStringValue("D20")]
        D20,

        /// <summary>
        /// square metre per kilogram
        /// </summary>
        [EnumStringValue("D21")]
        D21,

        /// <summary>
        /// square metre per mole
        /// </summary>
        [EnumStringValue("D22")]
        D22,

        /// <summary>
        /// pen gram (protein)
        /// </summary>
        [EnumStringValue("D23")]
        D23,

        /// <summary>
        /// square metre per steradian
        /// </summary>
        [EnumStringValue("D24")]
        D24,

        /// <summary>
        /// square metre per steradian joule
        /// </summary>
        [EnumStringValue("D25")]
        D25,

        /// <summary>
        /// square metre per volt second
        /// </summary>
        [EnumStringValue("D26")]
        D26,

        /// <summary>
        /// steradian
        /// </summary>
        [EnumStringValue("D27")]
        D27,

        /// <summary>
        /// terahertz
        /// </summary>
        [EnumStringValue("D29")]
        D29,

        /// <summary>
        /// terajoule
        /// </summary>
        [EnumStringValue("D30")]
        D30,

        /// <summary>
        /// terawatt
        /// </summary>
        [EnumStringValue("D31")]
        D31,

        /// <summary>
        /// terawatt hour
        /// </summary>
        [EnumStringValue("D32")]
        D32,

        /// <summary>
        /// tesla
        /// </summary>
        [EnumStringValue("D33")]
        D33,

        /// <summary>
        /// tex
        /// </summary>
        [EnumStringValue("D34")]
        D34,

        /// <summary>
        /// megabit
        /// </summary>
        [EnumStringValue("D36")]
        D36,

        /// <summary>
        /// tonne per cubic metre
        /// </summary>
        [EnumStringValue("D41")]
        D41,

        /// <summary>
        /// tropical year
        /// </summary>
        [EnumStringValue("D42")]
        D42,

        /// <summary>
        /// unified atomic mass unit
        /// </summary>
        [EnumStringValue("D43")]
        D43,

        /// <summary>
        /// var
        /// </summary>
        [EnumStringValue("D44")]
        D44,

        /// <summary>
        /// volt squared per kelvin squared
        /// </summary>
        [EnumStringValue("D45")]
        D45,

        /// <summary>
        /// volt per centimetre
        /// </summary>
        [EnumStringValue("D47")]
        D47,

        /// <summary>
        /// volt per kelvin
        /// </summary>
        [EnumStringValue("D48")]
        D48,

        /// <summary>
        /// millivolt per kelvin
        /// </summary>
        [EnumStringValue("D49")]
        D49,

        /// <summary>
        /// kilogram per square centimetre
        /// </summary>
        [EnumStringValue("D5")]
        D5,

        /// <summary>
        /// volt per metre
        /// </summary>
        [EnumStringValue("D50")]
        D50,

        /// <summary>
        /// volt per millimetre
        /// </summary>
        [EnumStringValue("D51")]
        D51,

        /// <summary>
        /// watt per kelvin
        /// </summary>
        [EnumStringValue("D52")]
        D52,

        /// <summary>
        /// watt per metre kelvin
        /// </summary>
        [EnumStringValue("D53")]
        D53,

        /// <summary>
        /// watt per square metre
        /// </summary>
        [EnumStringValue("D54")]
        D54,

        /// <summary>
        /// watt per square metre kelvin
        /// </summary>
        [EnumStringValue("D55")]
        D55,

        /// <summary>
        /// watt per square metre kelvin to the fourth power
        /// </summary>
        [EnumStringValue("D56")]
        D56,

        /// <summary>
        /// watt per steradian
        /// </summary>
        [EnumStringValue("D57")]
        D57,

        /// <summary>
        /// watt per steradian square metre
        /// </summary>
        [EnumStringValue("D58")]
        D58,

        /// <summary>
        /// weber per metre
        /// </summary>
        [EnumStringValue("D59")]
        D59,

        /// <summary>
        /// roentgen per second
        /// </summary>
        [EnumStringValue("D6")]
        D6,

        /// <summary>
        /// weber per millimetre
        /// </summary>
        [EnumStringValue("D60")]
        D60,

        /// <summary>
        /// minute [unit of angle]
        /// </summary>
        [EnumStringValue("D61")]
        D61,

        /// <summary>
        /// second [unit of angle]
        /// </summary>
        [EnumStringValue("D62")]
        D62,

        /// <summary>
        /// book
        /// </summary>
        [EnumStringValue("D63")]
        D63,

        /// <summary>
        /// round
        /// </summary>
        [EnumStringValue("D65")]
        D65,

        /// <summary>
        /// number of words
        /// </summary>
        [EnumStringValue("D68")]
        D68,

        /// <summary>
        /// inch to the fourth power
        /// </summary>
        [EnumStringValue("D69")]
        D69,

        /// <summary>
        /// joule square metre
        /// </summary>
        [EnumStringValue("D73")]
        D73,

        /// <summary>
        /// kilogram per mole
        /// </summary>
        [EnumStringValue("D74")]
        D74,

        /// <summary>
        /// megacoulomb
        /// </summary>
        [EnumStringValue("D77")]
        D77,

        /// <summary>
        /// megajoule per second
        /// </summary>
        [EnumStringValue("D78")]
        D78,

        /// <summary>
        /// microwatt
        /// </summary>
        [EnumStringValue("D80")]
        D80,

        /// <summary>
        /// microtesla
        /// </summary>
        [EnumStringValue("D81")]
        D81,

        /// <summary>
        /// microvolt
        /// </summary>
        [EnumStringValue("D82")]
        D82,

        /// <summary>
        /// millinewton metre
        /// </summary>
        [EnumStringValue("D83")]
        D83,

        /// <summary>
        /// microwatt per square metre
        /// </summary>
        [EnumStringValue("D85")]
        D85,

        /// <summary>
        /// millicoulomb
        /// </summary>
        [EnumStringValue("D86")]
        D86,

        /// <summary>
        /// millimole per kilogram
        /// </summary>
        [EnumStringValue("D87")]
        D87,

        /// <summary>
        /// millicoulomb per cubic metre
        /// </summary>
        [EnumStringValue("D88")]
        D88,

        /// <summary>
        /// millicoulomb per square metre
        /// </summary>
        [EnumStringValue("D89")]
        D89,

        /// <summary>
        /// rem
        /// </summary>
        [EnumStringValue("D91")]
        D91,

        /// <summary>
        /// second per cubic metre
        /// </summary>
        [EnumStringValue("D93")]
        D93,

        /// <summary>
        /// second per cubic metre radian
        /// </summary>
        [EnumStringValue("D94")]
        D94,

        /// <summary>
        /// joule per gram
        /// </summary>
        [EnumStringValue("D95")]
        D95,

        /// <summary>
        /// decare
        /// </summary>
        [EnumStringValue("DAA")]
        DAA,

        /// <summary>
        /// ten day
        /// </summary>
        [EnumStringValue("DAD")]
        DAD,

        /// <summary>
        /// dry pound
        /// </summary>
        [EnumStringValue("DB")]
        DB,

        /// <summary>
        /// Decibel-milliwatts
        /// </summary>
        [EnumStringValue("DBM")]
        DBM,

        /// <summary>
        /// Decibel watt
        /// </summary>
        [EnumStringValue("DBW")]
        DBW,

        /// <summary>
        /// degree [unit of angle]
        /// </summary>
        [EnumStringValue("DD")]
        DD,

        /// <summary>
        /// decade
        /// </summary>
        [EnumStringValue("DEC")]
        DEC,

        /// <summary>
        /// decigram
        /// </summary>
        [EnumStringValue("DG")]
        DG,

        /// <summary>
        /// decagram
        /// </summary>
        [EnumStringValue("DJ")]
        DJ,

        /// <summary>
        /// cubic decametre
        /// </summary>
        [EnumStringValue("DMA")]
        DMA,

        /// <summary>
        /// standard kilolitre
        /// </summary>
        [EnumStringValue("DMO")]
        DMO,

        /// <summary>
        /// decinewton metre
        /// </summary>
        [EnumStringValue("DN")]
        DN,

        /// <summary>
        /// dozen piece
        /// </summary>
        [EnumStringValue("DPC")]
        DPC,

        /// <summary>
        /// dozen pair
        /// </summary>
        [EnumStringValue("DPR")]
        DPR,

        /// <summary>
        /// displacement tonnage
        /// </summary>
        [EnumStringValue("DPT")]
        DPT,

        /// <summary>
        /// dram (US)
        /// </summary>
        [EnumStringValue("DRA")]
        DRA,

        /// <summary>
        /// dram (UK)
        /// </summary>
        [EnumStringValue("DRI")]
        DRI,

        /// <summary>
        /// dozen roll
        /// </summary>
        [EnumStringValue("DRL")]
        DRL,

        /// <summary>
        /// dry ton
        /// </summary>
        [EnumStringValue("DT")]
        DT,

        /// <summary>
        /// pennyweight
        /// </summary>
        [EnumStringValue("DWT")]
        DWT,

        /// <summary>
        /// dozen
        /// </summary>
        [EnumStringValue("DZN")]
        DZN,

        /// <summary>
        /// dozen pack
        /// </summary>
        [EnumStringValue("DZP")]
        DZP,

        /// <summary>
        /// newton per square centimetre
        /// </summary>
        [EnumStringValue("E01")]
        E01,

        /// <summary>
        /// megawatt hour per hour
        /// </summary>
        [EnumStringValue("E07")]
        E07,

        /// <summary>
        /// megawatt per hertz
        /// </summary>
        [EnumStringValue("E08")]
        E08,

        /// <summary>
        /// milliampere hour
        /// </summary>
        [EnumStringValue("E09")]
        E09,

        /// <summary>
        /// degree day
        /// </summary>
        [EnumStringValue("E10")]
        E10,

        /// <summary>
        /// mille
        /// </summary>
        [EnumStringValue("E12")]
        E12,

        /// <summary>
        /// kilocalorie (international table)
        /// </summary>
        [EnumStringValue("E14")]
        E14,

        /// <summary>
        /// kilocalorie (thermochemical) per hour
        /// </summary>
        [EnumStringValue("E15")]
        E15,

        /// <summary>
        /// million Btu(IT) per hour
        /// </summary>
        [EnumStringValue("E16")]
        E16,

        /// <summary>
        /// cubic foot per second
        /// </summary>
        [EnumStringValue("E17")]
        E17,

        /// <summary>
        /// tonne per hour
        /// </summary>
        [EnumStringValue("E18")]
        E18,

        /// <summary>
        /// ping
        /// </summary>
        [EnumStringValue("E19")]
        E19,

        /// <summary>
        /// megabit per second
        /// </summary>
        [EnumStringValue("E20")]
        E20,

        /// <summary>
        /// shares
        /// </summary>
        [EnumStringValue("E21")]
        E21,

        /// <summary>
        /// TEU
        /// </summary>
        [EnumStringValue("E22")]
        E22,

        /// <summary>
        /// tyre
        /// </summary>
        [EnumStringValue("E23")]
        E23,

        /// <summary>
        /// active unit
        /// </summary>
        [EnumStringValue("E25")]
        E25,

        /// <summary>
        /// dose
        /// </summary>
        [EnumStringValue("E27")]
        E27,

        /// <summary>
        /// air dry ton
        /// </summary>
        [EnumStringValue("E28")]
        E28,

        /// <summary>
        /// strand
        /// </summary>
        [EnumStringValue("E30")]
        E30,

        /// <summary>
        /// square metre per litre
        /// </summary>
        [EnumStringValue("E31")]
        E31,

        /// <summary>
        /// litre per hour
        /// </summary>
        [EnumStringValue("E32")]
        E32,

        /// <summary>
        /// foot per thousand
        /// </summary>
        [EnumStringValue("E33")]
        E33,

        /// <summary>
        /// gigabyte
        /// </summary>
        [EnumStringValue("E34")]
        E34,

        /// <summary>
        /// terabyte
        /// </summary>
        [EnumStringValue("E35")]
        E35,

        /// <summary>
        /// petabyte
        /// </summary>
        [EnumStringValue("E36")]
        E36,

        /// <summary>
        /// pixel
        /// </summary>
        [EnumStringValue("E37")]
        E37,

        /// <summary>
        /// megapixel
        /// </summary>
        [EnumStringValue("E38")]
        E38,

        /// <summary>
        /// dots per inch
        /// </summary>
        [EnumStringValue("E39")]
        E39,

        /// <summary>
        /// gross kilogram
        /// </summary>
        [EnumStringValue("E4")]
        E4,

        /// <summary>
        /// part per hundred thousand
        /// </summary>
        [EnumStringValue("E40")]
        E40,

        /// <summary>
        /// kilogram-force per square millimetre
        /// </summary>
        [EnumStringValue("E41")]
        E41,

        /// <summary>
        /// kilogram-force per square centimetre
        /// </summary>
        [EnumStringValue("E42")]
        E42,

        /// <summary>
        /// joule per square centimetre
        /// </summary>
        [EnumStringValue("E43")]
        E43,

        /// <summary>
        /// kilogram-force metre per square centimetre
        /// </summary>
        [EnumStringValue("E44")]
        E44,

        /// <summary>
        /// milliohm
        /// </summary>
        [EnumStringValue("E45")]
        E45,

        /// <summary>
        /// kilowatt hour per cubic metre
        /// </summary>
        [EnumStringValue("E46")]
        E46,

        /// <summary>
        /// kilowatt hour per kelvin
        /// </summary>
        [EnumStringValue("E47")]
        E47,

        /// <summary>
        /// working day
        /// </summary>
        [EnumStringValue("E49")]
        E49,

        /// <summary>
        /// accounting unit
        /// </summary>
        [EnumStringValue("E50")]
        E50,

        /// <summary>
        /// job
        /// </summary>
        [EnumStringValue("E51")]
        E51,

        /// <summary>
        /// run foot
        /// </summary>
        [EnumStringValue("E52")]
        E52,

        /// <summary>
        /// test
        /// </summary>
        [EnumStringValue("E53")]
        E53,

        /// <summary>
        /// trip
        /// </summary>
        [EnumStringValue("E54")]
        E54,

        /// <summary>
        /// use
        /// </summary>
        [EnumStringValue("E55")]
        E55,

        /// <summary>
        /// well
        /// </summary>
        [EnumStringValue("E56")]
        E56,

        /// <summary>
        /// zone
        /// </summary>
        [EnumStringValue("E57")]
        E57,

        /// <summary>
        /// exabit per second
        /// </summary>
        [EnumStringValue("E58")]
        E58,

        /// <summary>
        /// exbibyte
        /// </summary>
        [EnumStringValue("E59")]
        E59,

        /// <summary>
        /// pebibyte
        /// </summary>
        [EnumStringValue("E60")]
        E60,

        /// <summary>
        /// tebibyte
        /// </summary>
        [EnumStringValue("E61")]
        E61,

        /// <summary>
        /// gibibyte
        /// </summary>
        [EnumStringValue("E62")]
        E62,

        /// <summary>
        /// mebibyte
        /// </summary>
        [EnumStringValue("E63")]
        E63,

        /// <summary>
        /// kibibyte
        /// </summary>
        [EnumStringValue("E64")]
        E64,

        /// <summary>
        /// exbibit per metre
        /// </summary>
        [EnumStringValue("E65")]
        E65,

        /// <summary>
        /// exbibit per square metre
        /// </summary>
        [EnumStringValue("E66")]
        E66,

        /// <summary>
        /// exbibit per cubic metre
        /// </summary>
        [EnumStringValue("E67")]
        E67,

        /// <summary>
        /// gigabyte per second
        /// </summary>
        [EnumStringValue("E68")]
        E68,

        /// <summary>
        /// gibibit per metre
        /// </summary>
        [EnumStringValue("E69")]
        E69,

        /// <summary>
        /// gibibit per square metre
        /// </summary>
        [EnumStringValue("E70")]
        E70,

        /// <summary>
        /// gibibit per cubic metre
        /// </summary>
        [EnumStringValue("E71")]
        E71,

        /// <summary>
        /// kibibit per metre
        /// </summary>
        [EnumStringValue("E72")]
        E72,

        /// <summary>
        /// kibibit per square metre
        /// </summary>
        [EnumStringValue("E73")]
        E73,

        /// <summary>
        /// kibibit per cubic metre
        /// </summary>
        [EnumStringValue("E74")]
        E74,

        /// <summary>
        /// mebibit per metre
        /// </summary>
        [EnumStringValue("E75")]
        E75,

        /// <summary>
        /// mebibit per square metre
        /// </summary>
        [EnumStringValue("E76")]
        E76,

        /// <summary>
        /// mebibit per cubic metre
        /// </summary>
        [EnumStringValue("E77")]
        E77,

        /// <summary>
        /// petabit
        /// </summary>
        [EnumStringValue("E78")]
        E78,

        /// <summary>
        /// petabit per second
        /// </summary>
        [EnumStringValue("E79")]
        E79,

        /// <summary>
        /// pebibit per metre
        /// </summary>
        [EnumStringValue("E80")]
        E80,

        /// <summary>
        /// pebibit per square metre
        /// </summary>
        [EnumStringValue("E81")]
        E81,

        /// <summary>
        /// pebibit per cubic metre
        /// </summary>
        [EnumStringValue("E82")]
        E82,

        /// <summary>
        /// terabit
        /// </summary>
        [EnumStringValue("E83")]
        E83,

        /// <summary>
        /// terabit per second
        /// </summary>
        [EnumStringValue("E84")]
        E84,

        /// <summary>
        /// tebibit per metre
        /// </summary>
        [EnumStringValue("E85")]
        E85,

        /// <summary>
        /// tebibit per cubic metre
        /// </summary>
        [EnumStringValue("E86")]
        E86,

        /// <summary>
        /// tebibit per square metre
        /// </summary>
        [EnumStringValue("E87")]
        E87,

        /// <summary>
        /// bit per metre
        /// </summary>
        [EnumStringValue("E88")]
        E88,

        /// <summary>
        /// bit per square metre
        /// </summary>
        [EnumStringValue("E89")]
        E89,

        /// <summary>
        /// reciprocal centimetre
        /// </summary>
        [EnumStringValue("E90")]
        E90,

        /// <summary>
        /// reciprocal day
        /// </summary>
        [EnumStringValue("E91")]
        E91,

        /// <summary>
        /// cubic decimetre per hour
        /// </summary>
        [EnumStringValue("E92")]
        E92,

        /// <summary>
        /// kilogram per hour
        /// </summary>
        [EnumStringValue("E93")]
        E93,

        /// <summary>
        /// kilomole per second
        /// </summary>
        [EnumStringValue("E94")]
        E94,

        /// <summary>
        /// mole per second
        /// </summary>
        [EnumStringValue("E95")]
        E95,

        /// <summary>
        /// degree per second
        /// </summary>
        [EnumStringValue("E96")]
        E96,

        /// <summary>
        /// millimetre per degree Celcius metre
        /// </summary>
        [EnumStringValue("E97")]
        E97,

        /// <summary>
        /// degree Celsius per kelvin
        /// </summary>
        [EnumStringValue("E98")]
        E98,

        /// <summary>
        /// hectopascal per bar
        /// </summary>
        [EnumStringValue("E99")]
        E99,

        /// <summary>
        /// electronic mail box
        /// </summary>
        [EnumStringValue("EB")]
        EB,

        /// <summary>
        /// equivalent gallon
        /// </summary>
        [EnumStringValue("EQ")]
        EQ,

        /// <summary>
        /// bit per cubic metre
        /// </summary>
        [EnumStringValue("F01")]
        F01,

        /// <summary>
        /// kelvin per kelvin
        /// </summary>
        [EnumStringValue("F02")]
        F02,

        /// <summary>
        /// kilopascal per bar
        /// </summary>
        [EnumStringValue("F03")]
        F03,

        /// <summary>
        /// millibar per bar
        /// </summary>
        [EnumStringValue("F04")]
        F04,

        /// <summary>
        /// megapascal per bar
        /// </summary>
        [EnumStringValue("F05")]
        F05,

        /// <summary>
        /// poise per bar
        /// </summary>
        [EnumStringValue("F06")]
        F06,

        /// <summary>
        /// pascal per bar
        /// </summary>
        [EnumStringValue("F07")]
        F07,

        /// <summary>
        /// milliampere per inch
        /// </summary>
        [EnumStringValue("F08")]
        F08,

        /// <summary>
        /// kelvin per hour
        /// </summary>
        [EnumStringValue("F10")]
        F10,

        /// <summary>
        /// kelvin per minute
        /// </summary>
        [EnumStringValue("F11")]
        F11,

        /// <summary>
        /// kelvin per second
        /// </summary>
        [EnumStringValue("F12")]
        F12,

        /// <summary>
        /// slug
        /// </summary>
        [EnumStringValue("F13")]
        F13,

        /// <summary>
        /// gram per kelvin
        /// </summary>
        [EnumStringValue("F14")]
        F14,

        /// <summary>
        /// kilogram per kelvin
        /// </summary>
        [EnumStringValue("F15")]
        F15,

        /// <summary>
        /// milligram per kelvin
        /// </summary>
        [EnumStringValue("F16")]
        F16,

        /// <summary>
        /// pound-force per foot
        /// </summary>
        [EnumStringValue("F17")]
        F17,

        /// <summary>
        /// kilogram square centimetre
        /// </summary>
        [EnumStringValue("F18")]
        F18,

        /// <summary>
        /// kilogram square millimetre
        /// </summary>
        [EnumStringValue("F19")]
        F19,

        /// <summary>
        /// pound inch squared
        /// </summary>
        [EnumStringValue("F20")]
        F20,

        /// <summary>
        /// pound-force inch
        /// </summary>
        [EnumStringValue("F21")]
        F21,

        /// <summary>
        /// pound-force foot per ampere
        /// </summary>
        [EnumStringValue("F22")]
        F22,

        /// <summary>
        /// gram per cubic decimetre
        /// </summary>
        [EnumStringValue("F23")]
        F23,

        /// <summary>
        /// kilogram per kilomol
        /// </summary>
        [EnumStringValue("F24")]
        F24,

        /// <summary>
        /// gram per hertz
        /// </summary>
        [EnumStringValue("F25")]
        F25,

        /// <summary>
        /// gram per day
        /// </summary>
        [EnumStringValue("F26")]
        F26,

        /// <summary>
        /// gram per hour
        /// </summary>
        [EnumStringValue("F27")]
        F27,

        /// <summary>
        /// gram per minute
        /// </summary>
        [EnumStringValue("F28")]
        F28,

        /// <summary>
        /// gram per second
        /// </summary>
        [EnumStringValue("F29")]
        F29,

        /// <summary>
        /// kilogram per day
        /// </summary>
        [EnumStringValue("F30")]
        F30,

        /// <summary>
        /// kilogram per minute
        /// </summary>
        [EnumStringValue("F31")]
        F31,

        /// <summary>
        /// milligram per day
        /// </summary>
        [EnumStringValue("F32")]
        F32,

        /// <summary>
        /// milligram per minute
        /// </summary>
        [EnumStringValue("F33")]
        F33,

        /// <summary>
        /// milligram per second
        /// </summary>
        [EnumStringValue("F34")]
        F34,

        /// <summary>
        /// gram per day kelvin
        /// </summary>
        [EnumStringValue("F35")]
        F35,

        /// <summary>
        /// gram per hour kelvin
        /// </summary>
        [EnumStringValue("F36")]
        F36,

        /// <summary>
        /// gram per minute kelvin
        /// </summary>
        [EnumStringValue("F37")]
        F37,

        /// <summary>
        /// gram per second kelvin
        /// </summary>
        [EnumStringValue("F38")]
        F38,

        /// <summary>
        /// kilogram per day kelvin
        /// </summary>
        [EnumStringValue("F39")]
        F39,

        /// <summary>
        /// kilogram per hour kelvin
        /// </summary>
        [EnumStringValue("F40")]
        F40,

        /// <summary>
        /// kilogram per minute kelvin
        /// </summary>
        [EnumStringValue("F41")]
        F41,

        /// <summary>
        /// kilogram per second kelvin
        /// </summary>
        [EnumStringValue("F42")]
        F42,

        /// <summary>
        /// milligram per day kelvin
        /// </summary>
        [EnumStringValue("F43")]
        F43,

        /// <summary>
        /// milligram per hour kelvin
        /// </summary>
        [EnumStringValue("F44")]
        F44,

        /// <summary>
        /// milligram per minute kelvin
        /// </summary>
        [EnumStringValue("F45")]
        F45,

        /// <summary>
        /// milligram per second kelvin
        /// </summary>
        [EnumStringValue("F46")]
        F46,

        /// <summary>
        /// newton per millimetre
        /// </summary>
        [EnumStringValue("F47")]
        F47,

        /// <summary>
        /// pound-force per inch
        /// </summary>
        [EnumStringValue("F48")]
        F48,

        /// <summary>
        /// rod [unit of distance]
        /// </summary>
        [EnumStringValue("F49")]
        F49,

        /// <summary>
        /// micrometre per kelvin
        /// </summary>
        [EnumStringValue("F50")]
        F50,

        /// <summary>
        /// centimetre per kelvin
        /// </summary>
        [EnumStringValue("F51")]
        F51,

        /// <summary>
        /// metre per kelvin
        /// </summary>
        [EnumStringValue("F52")]
        F52,

        /// <summary>
        /// millimetre per kelvin
        /// </summary>
        [EnumStringValue("F53")]
        F53,

        /// <summary>
        /// milliohm per metre
        /// </summary>
        [EnumStringValue("F54")]
        F54,

        /// <summary>
        /// ohm per mile (statute mile)
        /// </summary>
        [EnumStringValue("F55")]
        F55,

        /// <summary>
        /// ohm per kilometre
        /// </summary>
        [EnumStringValue("F56")]
        F56,

        /// <summary>
        /// milliampere per pound-force per square inch
        /// </summary>
        [EnumStringValue("F57")]
        F57,

        /// <summary>
        /// reciprocal bar
        /// </summary>
        [EnumStringValue("F58")]
        F58,

        /// <summary>
        /// milliampere per bar
        /// </summary>
        [EnumStringValue("F59")]
        F59,

        /// <summary>
        /// degree Celsius per bar
        /// </summary>
        [EnumStringValue("F60")]
        F60,

        /// <summary>
        /// kelvin per bar
        /// </summary>
        [EnumStringValue("F61")]
        F61,

        /// <summary>
        /// gram per day bar
        /// </summary>
        [EnumStringValue("F62")]
        F62,

        /// <summary>
        /// gram per hour bar
        /// </summary>
        [EnumStringValue("F63")]
        F63,

        /// <summary>
        /// gram per minute bar
        /// </summary>
        [EnumStringValue("F64")]
        F64,

        /// <summary>
        /// gram per second bar
        /// </summary>
        [EnumStringValue("F65")]
        F65,

        /// <summary>
        /// kilogram per day bar
        /// </summary>
        [EnumStringValue("F66")]
        F66,

        /// <summary>
        /// kilogram per hour bar
        /// </summary>
        [EnumStringValue("F67")]
        F67,

        /// <summary>
        /// kilogram per minute bar
        /// </summary>
        [EnumStringValue("F68")]
        F68,

        /// <summary>
        /// kilogram per second bar
        /// </summary>
        [EnumStringValue("F69")]
        F69,

        /// <summary>
        /// milligram per day bar
        /// </summary>
        [EnumStringValue("F70")]
        F70,

        /// <summary>
        /// milligram per hour bar
        /// </summary>
        [EnumStringValue("F71")]
        F71,

        /// <summary>
        /// milligram per minute bar
        /// </summary>
        [EnumStringValue("F72")]
        F72,

        /// <summary>
        /// milligram per second bar
        /// </summary>
        [EnumStringValue("F73")]
        F73,

        /// <summary>
        /// gram per bar
        /// </summary>
        [EnumStringValue("F74")]
        F74,

        /// <summary>
        /// milligram per bar
        /// </summary>
        [EnumStringValue("F75")]
        F75,

        /// <summary>
        /// milliampere per millimetre
        /// </summary>
        [EnumStringValue("F76")]
        F76,

        /// <summary>
        /// pascal second per kelvin
        /// </summary>
        [EnumStringValue("F77")]
        F77,

        /// <summary>
        /// inch of water
        /// </summary>
        [EnumStringValue("F78")]
        F78,

        /// <summary>
        /// inch of mercury
        /// </summary>
        [EnumStringValue("F79")]
        F79,

        /// <summary>
        /// water horse power
        /// </summary>
        [EnumStringValue("F80")]
        F80,

        /// <summary>
        /// bar per kelvin
        /// </summary>
        [EnumStringValue("F81")]
        F81,

        /// <summary>
        /// hectopascal per kelvin
        /// </summary>
        [EnumStringValue("F82")]
        F82,

        /// <summary>
        /// kilopascal per kelvin
        /// </summary>
        [EnumStringValue("F83")]
        F83,

        /// <summary>
        /// millibar per kelvin
        /// </summary>
        [EnumStringValue("F84")]
        F84,

        /// <summary>
        /// megapascal per kelvin
        /// </summary>
        [EnumStringValue("F85")]
        F85,

        /// <summary>
        /// poise per kelvin
        /// </summary>
        [EnumStringValue("F86")]
        F86,

        /// <summary>
        /// volt per litre minute
        /// </summary>
        [EnumStringValue("F87")]
        F87,

        /// <summary>
        /// newton centimetre
        /// </summary>
        [EnumStringValue("F88")]
        F88,

        /// <summary>
        /// newton metre per degree
        /// </summary>
        [EnumStringValue("F89")]
        F89,

        /// <summary>
        /// newton metre per ampere
        /// </summary>
        [EnumStringValue("F90")]
        F90,

        /// <summary>
        /// bar litre per second
        /// </summary>
        [EnumStringValue("F91")]
        F91,

        /// <summary>
        /// bar cubic metre per second
        /// </summary>
        [EnumStringValue("F92")]
        F92,

        /// <summary>
        /// hectopascal litre per second
        /// </summary>
        [EnumStringValue("F93")]
        F93,

        /// <summary>
        /// hectopascal cubic metre per second
        /// </summary>
        [EnumStringValue("F94")]
        F94,

        /// <summary>
        /// millibar litre per second
        /// </summary>
        [EnumStringValue("F95")]
        F95,

        /// <summary>
        /// millibar cubic metre per second
        /// </summary>
        [EnumStringValue("F96")]
        F96,

        /// <summary>
        /// megapascal litre per second
        /// </summary>
        [EnumStringValue("F97")]
        F97,

        /// <summary>
        /// megapascal cubic metre per second
        /// </summary>
        [EnumStringValue("F98")]
        F98,

        /// <summary>
        /// pascal litre per second
        /// </summary>
        [EnumStringValue("F99")]
        F99,

        /// <summary>
        /// degree Fahrenheit
        /// </summary>
        [EnumStringValue("FAH")]
        FAH,

        /// <summary>
        /// farad
        /// </summary>
        [EnumStringValue("FAR")]
        FAR,

        /// <summary>
        /// fibre metre
        /// </summary>
        [EnumStringValue("FBM")]
        FBM,

        /// <summary>
        /// thousand cubic foot
        /// </summary>
        [EnumStringValue("FC")]
        FC,

        /// <summary>
        /// failures in time
        /// </summary>
        [EnumStringValue("FIT")]
        FIT,

        /// <summary>
        /// flake ton
        /// </summary>
        [EnumStringValue("FL")]
        FL,

        /// <summary>
        /// Formazin nephelometric unit
        /// </summary>
        [EnumStringValue("FNU")]
        FNU,

        /// <summary>
        /// pound per square foot
        /// </summary>
        [EnumStringValue("FP")]
        FP,

        /// <summary>
        /// foot per minute
        /// </summary>
        [EnumStringValue("FR")]
        FR,

        /// <summary>
        /// foot per second
        /// </summary>
        [EnumStringValue("FS")]
        FS,

        /// <summary>
        /// square foot
        /// </summary>
        [EnumStringValue("FTK")]
        FTK,

        /// <summary>
        /// cubic foot
        /// </summary>
        [EnumStringValue("FTQ")]
        FTQ,

        /// <summary>
        /// pascal cubic metre per second
        /// </summary>
        [EnumStringValue("G01")]
        G01,

        /// <summary>
        /// centimetre per bar
        /// </summary>
        [EnumStringValue("G04")]
        G04,

        /// <summary>
        /// metre per bar
        /// </summary>
        [EnumStringValue("G05")]
        G05,

        /// <summary>
        /// millimetre per bar
        /// </summary>
        [EnumStringValue("G06")]
        G06,

        /// <summary>
        /// square inch per second
        /// </summary>
        [EnumStringValue("G08")]
        G08,

        /// <summary>
        /// square metre per second kelvin
        /// </summary>
        [EnumStringValue("G09")]
        G09,

        /// <summary>
        /// stokes per kelvin
        /// </summary>
        [EnumStringValue("G10")]
        G10,

        /// <summary>
        /// gram per cubic centimetre bar
        /// </summary>
        [EnumStringValue("G11")]
        G11,

        /// <summary>
        /// gram per cubic decimetre bar
        /// </summary>
        [EnumStringValue("G12")]
        G12,

        /// <summary>
        /// gram per litre bar
        /// </summary>
        [EnumStringValue("G13")]
        G13,

        /// <summary>
        /// gram per cubic metre bar
        /// </summary>
        [EnumStringValue("G14")]
        G14,

        /// <summary>
        /// gram per millilitre bar
        /// </summary>
        [EnumStringValue("G15")]
        G15,

        /// <summary>
        /// kilogram per cubic centimetre bar
        /// </summary>
        [EnumStringValue("G16")]
        G16,

        /// <summary>
        /// kilogram per litre bar
        /// </summary>
        [EnumStringValue("G17")]
        G17,

        /// <summary>
        /// kilogram per cubic metre bar
        /// </summary>
        [EnumStringValue("G18")]
        G18,

        /// <summary>
        /// newton metre per kilogram
        /// </summary>
        [EnumStringValue("G19")]
        G19,

        /// <summary>
        /// US gallon per minute
        /// </summary>
        [EnumStringValue("G2")]
        G2,

        /// <summary>
        /// pound-force foot per pound
        /// </summary>
        [EnumStringValue("G20")]
        G20,

        /// <summary>
        /// cup [unit of volume]
        /// </summary>
        [EnumStringValue("G21")]
        G21,

        /// <summary>
        /// peck
        /// </summary>
        [EnumStringValue("G23")]
        G23,

        /// <summary>
        /// tablespoon (US)
        /// </summary>
        [EnumStringValue("G24")]
        G24,

        /// <summary>
        /// teaspoon (US)
        /// </summary>
        [EnumStringValue("G25")]
        G25,

        /// <summary>
        /// stere
        /// </summary>
        [EnumStringValue("G26")]
        G26,

        /// <summary>
        /// cubic centimetre per kelvin
        /// </summary>
        [EnumStringValue("G27")]
        G27,

        /// <summary>
        /// litre per kelvin
        /// </summary>
        [EnumStringValue("G28")]
        G28,

        /// <summary>
        /// cubic metre per kelvin
        /// </summary>
        [EnumStringValue("G29")]
        G29,

        /// <summary>
        /// Imperial gallon per minute
        /// </summary>
        [EnumStringValue("G3")]
        G3,

        /// <summary>
        /// millilitre per kelvin
        /// </summary>
        [EnumStringValue("G30")]
        G30,

        /// <summary>
        /// kilogram per cubic centimetre
        /// </summary>
        [EnumStringValue("G31")]
        G31,

        /// <summary>
        /// ounce (avoirdupois) per cubic yard
        /// </summary>
        [EnumStringValue("G32")]
        G32,

        /// <summary>
        /// gram per cubic centimetre kelvin
        /// </summary>
        [EnumStringValue("G33")]
        G33,

        /// <summary>
        /// gram per cubic decimetre kelvin
        /// </summary>
        [EnumStringValue("G34")]
        G34,

        /// <summary>
        /// gram per litre kelvin
        /// </summary>
        [EnumStringValue("G35")]
        G35,

        /// <summary>
        /// gram per cubic metre kelvin
        /// </summary>
        [EnumStringValue("G36")]
        G36,

        /// <summary>
        /// gram per millilitre kelvin
        /// </summary>
        [EnumStringValue("G37")]
        G37,

        /// <summary>
        /// kilogram per cubic centimetre kelvin
        /// </summary>
        [EnumStringValue("G38")]
        G38,

        /// <summary>
        /// kilogram per litre kelvin
        /// </summary>
        [EnumStringValue("G39")]
        G39,

        /// <summary>
        /// kilogram per cubic metre kelvin
        /// </summary>
        [EnumStringValue("G40")]
        G40,

        /// <summary>
        /// square metre per second bar
        /// </summary>
        [EnumStringValue("G41")]
        G41,

        /// <summary>
        /// microsiemens per centimetre
        /// </summary>
        [EnumStringValue("G42")]
        G42,

        /// <summary>
        /// microsiemens per metre
        /// </summary>
        [EnumStringValue("G43")]
        G43,

        /// <summary>
        /// nanosiemens per centimetre
        /// </summary>
        [EnumStringValue("G44")]
        G44,

        /// <summary>
        /// nanosiemens per metre
        /// </summary>
        [EnumStringValue("G45")]
        G45,

        /// <summary>
        /// stokes per bar
        /// </summary>
        [EnumStringValue("G46")]
        G46,

        /// <summary>
        /// cubic centimetre per day
        /// </summary>
        [EnumStringValue("G47")]
        G47,

        /// <summary>
        /// cubic centimetre per hour
        /// </summary>
        [EnumStringValue("G48")]
        G48,

        /// <summary>
        /// cubic centimetre per minute
        /// </summary>
        [EnumStringValue("G49")]
        G49,

        /// <summary>
        /// gallon (US) per hour
        /// </summary>
        [EnumStringValue("G50")]
        G50,

        /// <summary>
        /// litre per second
        /// </summary>
        [EnumStringValue("G51")]
        G51,

        /// <summary>
        /// cubic metre per day
        /// </summary>
        [EnumStringValue("G52")]
        G52,

        /// <summary>
        /// cubic metre per minute
        /// </summary>
        [EnumStringValue("G53")]
        G53,

        /// <summary>
        /// millilitre per day
        /// </summary>
        [EnumStringValue("G54")]
        G54,

        /// <summary>
        /// millilitre per hour
        /// </summary>
        [EnumStringValue("G55")]
        G55,

        /// <summary>
        /// cubic inch per hour
        /// </summary>
        [EnumStringValue("G56")]
        G56,

        /// <summary>
        /// cubic inch per minute
        /// </summary>
        [EnumStringValue("G57")]
        G57,

        /// <summary>
        /// cubic inch per second
        /// </summary>
        [EnumStringValue("G58")]
        G58,

        /// <summary>
        /// milliampere per litre minute
        /// </summary>
        [EnumStringValue("G59")]
        G59,

        /// <summary>
        /// volt per bar
        /// </summary>
        [EnumStringValue("G60")]
        G60,

        /// <summary>
        /// cubic centimetre per day kelvin
        /// </summary>
        [EnumStringValue("G61")]
        G61,

        /// <summary>
        /// cubic centimetre per hour kelvin
        /// </summary>
        [EnumStringValue("G62")]
        G62,

        /// <summary>
        /// cubic centimetre per minute kelvin
        /// </summary>
        [EnumStringValue("G63")]
        G63,

        /// <summary>
        /// cubic centimetre per second kelvin
        /// </summary>
        [EnumStringValue("G64")]
        G64,

        /// <summary>
        /// litre per day kelvin
        /// </summary>
        [EnumStringValue("G65")]
        G65,

        /// <summary>
        /// litre per hour kelvin
        /// </summary>
        [EnumStringValue("G66")]
        G66,

        /// <summary>
        /// litre per minute kelvin
        /// </summary>
        [EnumStringValue("G67")]
        G67,

        /// <summary>
        /// litre per second kelvin
        /// </summary>
        [EnumStringValue("G68")]
        G68,

        /// <summary>
        /// cubic metre per day kelvin
        /// </summary>
        [EnumStringValue("G69")]
        G69,

        /// <summary>
        /// cubic metre per hour kelvin
        /// </summary>
        [EnumStringValue("G70")]
        G70,

        /// <summary>
        /// cubic metre per minute kelvin
        /// </summary>
        [EnumStringValue("G71")]
        G71,

        /// <summary>
        /// cubic metre per second kelvin
        /// </summary>
        [EnumStringValue("G72")]
        G72,

        /// <summary>
        /// millilitre per day kelvin
        /// </summary>
        [EnumStringValue("G73")]
        G73,

        /// <summary>
        /// millilitre per hour kelvin
        /// </summary>
        [EnumStringValue("G74")]
        G74,

        /// <summary>
        /// millilitre per minute kelvin
        /// </summary>
        [EnumStringValue("G75")]
        G75,

        /// <summary>
        /// millilitre per second kelvin
        /// </summary>
        [EnumStringValue("G76")]
        G76,

        /// <summary>
        /// millimetre to the fourth power
        /// </summary>
        [EnumStringValue("G77")]
        G77,

        /// <summary>
        /// cubic centimetre per day bar
        /// </summary>
        [EnumStringValue("G78")]
        G78,

        /// <summary>
        /// cubic centimetre per hour bar
        /// </summary>
        [EnumStringValue("G79")]
        G79,

        /// <summary>
        /// cubic centimetre per minute bar
        /// </summary>
        [EnumStringValue("G80")]
        G80,

        /// <summary>
        /// cubic centimetre per second bar
        /// </summary>
        [EnumStringValue("G81")]
        G81,

        /// <summary>
        /// litre per day bar
        /// </summary>
        [EnumStringValue("G82")]
        G82,

        /// <summary>
        /// litre per hour bar
        /// </summary>
        [EnumStringValue("G83")]
        G83,

        /// <summary>
        /// litre per minute bar
        /// </summary>
        [EnumStringValue("G84")]
        G84,

        /// <summary>
        /// litre per second bar
        /// </summary>
        [EnumStringValue("G85")]
        G85,

        /// <summary>
        /// cubic metre per day bar
        /// </summary>
        [EnumStringValue("G86")]
        G86,

        /// <summary>
        /// cubic metre per hour bar
        /// </summary>
        [EnumStringValue("G87")]
        G87,

        /// <summary>
        /// cubic metre per minute bar
        /// </summary>
        [EnumStringValue("G88")]
        G88,

        /// <summary>
        /// cubic metre per second bar
        /// </summary>
        [EnumStringValue("G89")]
        G89,

        /// <summary>
        /// millilitre per day bar
        /// </summary>
        [EnumStringValue("G90")]
        G90,

        /// <summary>
        /// millilitre per hour bar
        /// </summary>
        [EnumStringValue("G91")]
        G91,

        /// <summary>
        /// millilitre per minute bar
        /// </summary>
        [EnumStringValue("G92")]
        G92,

        /// <summary>
        /// millilitre per second bar
        /// </summary>
        [EnumStringValue("G93")]
        G93,

        /// <summary>
        /// cubic centimetre per bar
        /// </summary>
        [EnumStringValue("G94")]
        G94,

        /// <summary>
        /// litre per bar
        /// </summary>
        [EnumStringValue("G95")]
        G95,

        /// <summary>
        /// cubic metre per bar
        /// </summary>
        [EnumStringValue("G96")]
        G96,

        /// <summary>
        /// millilitre per bar
        /// </summary>
        [EnumStringValue("G97")]
        G97,

        /// <summary>
        /// microhenry per kiloohm
        /// </summary>
        [EnumStringValue("G98")]
        G98,

        /// <summary>
        /// microhenry per ohm
        /// </summary>
        [EnumStringValue("G99")]
        G99,

        /// <summary>
        /// gallon (US) per day
        /// </summary>
        [EnumStringValue("GB")]
        GB,

        /// <summary>
        /// gigabecquerel
        /// </summary>
        [EnumStringValue("GBQ")]
        GBQ,

        /// <summary>
        /// gram, dry weight
        /// </summary>
        [EnumStringValue("GDW")]
        GDW,

        /// <summary>
        /// pound per gallon (US)
        /// </summary>
        [EnumStringValue("GE")]
        GE,

        /// <summary>
        /// gram per metre (gram per 100 centimetres)
        /// </summary>
        [EnumStringValue("GF")]
        GF,

        /// <summary>
        /// gram of fissile isotope
        /// </summary>
        [EnumStringValue("GFI")]
        GFI,

        /// <summary>
        /// great gross
        /// </summary>
        [EnumStringValue("GGR")]
        GGR,

        /// <summary>
        /// gill (US)
        /// </summary>
        [EnumStringValue("GIA")]
        GIA,

        /// <summary>
        /// gram, including container
        /// </summary>
        [EnumStringValue("GIC")]
        GIC,

        /// <summary>
        /// gill (UK)
        /// </summary>
        [EnumStringValue("GII")]
        GII,

        /// <summary>
        /// gram, including inner packaging
        /// </summary>
        [EnumStringValue("GIP")]
        GIP,

        /// <summary>
        /// gram per millilitre
        /// </summary>
        [EnumStringValue("GJ")]
        GJ,

        /// <summary>
        /// gram per litre
        /// </summary>
        [EnumStringValue("GL")]
        GL,

        /// <summary>
        /// dry gallon (US)
        /// </summary>
        [EnumStringValue("GLD")]
        GLD,

        /// <summary>
        /// gallon (UK)
        /// </summary>
        [EnumStringValue("GLI")]
        GLI,

        /// <summary>
        /// gallon (US)
        /// </summary>
        [EnumStringValue("GLL")]
        GLL,

        /// <summary>
        /// gram per square metre
        /// </summary>
        [EnumStringValue("GM")]
        GM,

        /// <summary>
        /// milligram per square metre
        /// </summary>
        [EnumStringValue("GO")]
        GO,

        /// <summary>
        /// milligram per cubic metre
        /// </summary>
        [EnumStringValue("GP")]
        GP,

        /// <summary>
        /// microgram per cubic metre
        /// </summary>
        [EnumStringValue("GQ")]
        GQ,

        /// <summary>
        /// grain
        /// </summary>
        [EnumStringValue("GRN")]
        GRN,

        /// <summary>
        /// gross
        /// </summary>
        [EnumStringValue("GRO")]
        GRO,

        /// <summary>
        /// henry per kiloohm
        /// </summary>
        [EnumStringValue("H03")]
        H03,

        /// <summary>
        /// henry per ohm
        /// </summary>
        [EnumStringValue("H04")]
        H04,

        /// <summary>
        /// millihenry per kiloohm
        /// </summary>
        [EnumStringValue("H05")]
        H05,

        /// <summary>
        /// millihenry per ohm
        /// </summary>
        [EnumStringValue("H06")]
        H06,

        /// <summary>
        /// pascal second per bar
        /// </summary>
        [EnumStringValue("H07")]
        H07,

        /// <summary>
        /// microbecquerel
        /// </summary>
        [EnumStringValue("H08")]
        H08,

        /// <summary>
        /// reciprocal year
        /// </summary>
        [EnumStringValue("H09")]
        H09,

        /// <summary>
        /// reciprocal hour
        /// </summary>
        [EnumStringValue("H10")]
        H10,

        /// <summary>
        /// reciprocal month
        /// </summary>
        [EnumStringValue("H11")]
        H11,

        /// <summary>
        /// degree Celsius per hour
        /// </summary>
        [EnumStringValue("H12")]
        H12,

        /// <summary>
        /// degree Celsius per minute
        /// </summary>
        [EnumStringValue("H13")]
        H13,

        /// <summary>
        /// degree Celsius per second
        /// </summary>
        [EnumStringValue("H14")]
        H14,

        /// <summary>
        /// square centimetre per gram
        /// </summary>
        [EnumStringValue("H15")]
        H15,

        /// <summary>
        /// square decametre
        /// </summary>
        [EnumStringValue("H16")]
        H16,

        /// <summary>
        /// cubic hectometre
        /// </summary>
        [EnumStringValue("H19")]
        H19,

        /// <summary>
        /// cubic kilometre
        /// </summary>
        [EnumStringValue("H20")]
        H20,

        /// <summary>
        /// blank
        /// </summary>
        [EnumStringValue("H21")]
        H21,

        /// <summary>
        /// volt square inch per pound-force
        /// </summary>
        [EnumStringValue("H22")]
        H22,

        /// <summary>
        /// volt per inch
        /// </summary>
        [EnumStringValue("H23")]
        H23,

        /// <summary>
        /// volt per microsecond
        /// </summary>
        [EnumStringValue("H24")]
        H24,

        /// <summary>
        /// percent per kelvin
        /// </summary>
        [EnumStringValue("H25")]
        H25,

        /// <summary>
        /// ohm per metre
        /// </summary>
        [EnumStringValue("H26")]
        H26,

        /// <summary>
        /// degree per metre
        /// </summary>
        [EnumStringValue("H27")]
        H27,

        /// <summary>
        /// microfarad per kilometre
        /// </summary>
        [EnumStringValue("H28")]
        H28,

        /// <summary>
        /// microgram per litre
        /// </summary>
        [EnumStringValue("H29")]
        H29,

        /// <summary>
        /// square micrometre (square micron)
        /// </summary>
        [EnumStringValue("H30")]
        H30,

        /// <summary>
        /// ampere per kilogram
        /// </summary>
        [EnumStringValue("H31")]
        H31,

        /// <summary>
        /// ampere squared second
        /// </summary>
        [EnumStringValue("H32")]
        H32,

        /// <summary>
        /// farad per kilometre
        /// </summary>
        [EnumStringValue("H33")]
        H33,

        /// <summary>
        /// hertz metre
        /// </summary>
        [EnumStringValue("H34")]
        H34,

        /// <summary>
        /// kelvin metre per watt
        /// </summary>
        [EnumStringValue("H35")]
        H35,

        /// <summary>
        /// megaohm per kilometre
        /// </summary>
        [EnumStringValue("H36")]
        H36,

        /// <summary>
        /// megaohm per metre
        /// </summary>
        [EnumStringValue("H37")]
        H37,

        /// <summary>
        /// megaampere
        /// </summary>
        [EnumStringValue("H38")]
        H38,

        /// <summary>
        /// megahertz kilometre
        /// </summary>
        [EnumStringValue("H39")]
        H39,

        /// <summary>
        /// newton per ampere
        /// </summary>
        [EnumStringValue("H40")]
        H40,

        /// <summary>
        /// newton metre watt to the power minus 0,5
        /// </summary>
        [EnumStringValue("H41")]
        H41,

        /// <summary>
        /// pascal per metre
        /// </summary>
        [EnumStringValue("H42")]
        H42,

        /// <summary>
        /// siemens per centimetre
        /// </summary>
        [EnumStringValue("H43")]
        H43,

        /// <summary>
        /// teraohm
        /// </summary>
        [EnumStringValue("H44")]
        H44,

        /// <summary>
        /// volt second per metre
        /// </summary>
        [EnumStringValue("H45")]
        H45,

        /// <summary>
        /// volt per second
        /// </summary>
        [EnumStringValue("H46")]
        H46,

        /// <summary>
        /// watt per cubic metre
        /// </summary>
        [EnumStringValue("H47")]
        H47,

        /// <summary>
        /// attofarad
        /// </summary>
        [EnumStringValue("H48")]
        H48,

        /// <summary>
        /// centimetre per hour
        /// </summary>
        [EnumStringValue("H49")]
        H49,

        /// <summary>
        /// reciprocal cubic centimetre
        /// </summary>
        [EnumStringValue("H50")]
        H50,

        /// <summary>
        /// decibel per kilometre
        /// </summary>
        [EnumStringValue("H51")]
        H51,

        /// <summary>
        /// decibel per metre
        /// </summary>
        [EnumStringValue("H52")]
        H52,

        /// <summary>
        /// kilogram per bar
        /// </summary>
        [EnumStringValue("H53")]
        H53,

        /// <summary>
        /// kilogram per cubic decimetre kelvin
        /// </summary>
        [EnumStringValue("H54")]
        H54,

        /// <summary>
        /// kilogram per cubic decimetre bar
        /// </summary>
        [EnumStringValue("H55")]
        H55,

        /// <summary>
        /// kilogram per square metre second
        /// </summary>
        [EnumStringValue("H56")]
        H56,

        /// <summary>
        /// inch per two pi radiant
        /// </summary>
        [EnumStringValue("H57")]
        H57,

        /// <summary>
        /// metre per volt second
        /// </summary>
        [EnumStringValue("H58")]
        H58,

        /// <summary>
        /// square metre per newton
        /// </summary>
        [EnumStringValue("H59")]
        H59,

        /// <summary>
        /// cubic metre per cubic metre
        /// </summary>
        [EnumStringValue("H60")]
        H60,

        /// <summary>
        /// millisiemens per centimetre
        /// </summary>
        [EnumStringValue("H61")]
        H61,

        /// <summary>
        /// millivolt per minute
        /// </summary>
        [EnumStringValue("H62")]
        H62,

        /// <summary>
        /// milligram per square centimetre
        /// </summary>
        [EnumStringValue("H63")]
        H63,

        /// <summary>
        /// milligram per gram
        /// </summary>
        [EnumStringValue("H64")]
        H64,

        /// <summary>
        /// millilitre per cubic metre
        /// </summary>
        [EnumStringValue("H65")]
        H65,

        /// <summary>
        /// millimetre per year
        /// </summary>
        [EnumStringValue("H66")]
        H66,

        /// <summary>
        /// millimetre per hour
        /// </summary>
        [EnumStringValue("H67")]
        H67,

        /// <summary>
        /// millimole per gram
        /// </summary>
        [EnumStringValue("H68")]
        H68,

        /// <summary>
        /// picopascal per kilometre
        /// </summary>
        [EnumStringValue("H69")]
        H69,

        /// <summary>
        /// picosecond
        /// </summary>
        [EnumStringValue("H70")]
        H70,

        /// <summary>
        /// percent per month
        /// </summary>
        [EnumStringValue("H71")]
        H71,

        /// <summary>
        /// percent per hectobar
        /// </summary>
        [EnumStringValue("H72")]
        H72,

        /// <summary>
        /// percent per decakelvin
        /// </summary>
        [EnumStringValue("H73")]
        H73,

        /// <summary>
        /// watt per metre
        /// </summary>
        [EnumStringValue("H74")]
        H74,

        /// <summary>
        /// decapascal
        /// </summary>
        [EnumStringValue("H75")]
        H75,

        /// <summary>
        /// gram per millimetre
        /// </summary>
        [EnumStringValue("H76")]
        H76,

        /// <summary>
        /// module width
        /// </summary>
        [EnumStringValue("H77")]
        H77,

        /// <summary>
        /// French gauge
        /// </summary>
        [EnumStringValue("H79")]
        H79,

        /// <summary>
        /// rack unit
        /// </summary>
        [EnumStringValue("H80")]
        H80,

        /// <summary>
        /// millimetre per minute
        /// </summary>
        [EnumStringValue("H81")]
        H81,

        /// <summary>
        /// big point
        /// </summary>
        [EnumStringValue("H82")]
        H82,

        /// <summary>
        /// litre per kilogram
        /// </summary>
        [EnumStringValue("H83")]
        H83,

        /// <summary>
        /// gram millimetre
        /// </summary>
        [EnumStringValue("H84")]
        H84,

        /// <summary>
        /// reciprocal week
        /// </summary>
        [EnumStringValue("H85")]
        H85,

        /// <summary>
        /// megaohm kilometre
        /// </summary>
        [EnumStringValue("H88")]
        H88,

        /// <summary>
        /// percent per ohm
        /// </summary>
        [EnumStringValue("H89")]
        H89,

        /// <summary>
        /// percent per degree
        /// </summary>
        [EnumStringValue("H90")]
        H90,

        /// <summary>
        /// percent per ten thousand
        /// </summary>
        [EnumStringValue("H91")]
        H91,

        /// <summary>
        /// percent per one hundred thousand
        /// </summary>
        [EnumStringValue("H92")]
        H92,

        /// <summary>
        /// percent per hundred
        /// </summary>
        [EnumStringValue("H93")]
        H93,

        /// <summary>
        /// percent per thousand
        /// </summary>
        [EnumStringValue("H94")]
        H94,

        /// <summary>
        /// percent per volt
        /// </summary>
        [EnumStringValue("H95")]
        H95,

        /// <summary>
        /// percent per bar
        /// </summary>
        [EnumStringValue("H96")]
        H96,

        /// <summary>
        /// percent per inch
        /// </summary>
        [EnumStringValue("H98")]
        H98,

        /// <summary>
        /// percent per metre
        /// </summary>
        [EnumStringValue("H99")]
        H99,

        /// <summary>
        /// hank
        /// </summary>
        [EnumStringValue("HA")]
        HA,

        /// <summary>
        /// Piece Day
        /// </summary>
        [EnumStringValue("HAD")]
        HAD,

        /// <summary>
        /// hectobar
        /// </summary>
        [EnumStringValue("HBA")]
        HBA,

        /// <summary>
        /// hundred boxes
        /// </summary>
        [EnumStringValue("HBX")]
        HBX,

        /// <summary>
        /// hundred count
        /// </summary>
        [EnumStringValue("HC")]
        HC,

        /// <summary>
        /// hundred kilogram, dry weight
        /// </summary>
        [EnumStringValue("HDW")]
        HDW,

        /// <summary>
        /// head
        /// </summary>
        [EnumStringValue("HEA")]
        HEA,

        /// <summary>
        /// hectogram
        /// </summary>
        [EnumStringValue("HGM")]
        HGM,

        /// <summary>
        /// hundred cubic foot
        /// </summary>
        [EnumStringValue("HH")]
        HH,

        /// <summary>
        /// hundred international unit
        /// </summary>
        [EnumStringValue("HIU")]
        HIU,

        /// <summary>
        /// hundred kilogram, net mass
        /// </summary>
        [EnumStringValue("HKM")]
        HKM,

        /// <summary>
        /// mile per hour (statute mile)
        /// </summary>
        [EnumStringValue("HM")]
        HM,

        /// <summary>
        /// Piece Month
        /// </summary>
        [EnumStringValue("HMO")]
        HMO,

        /// <summary>
        /// million cubic metre
        /// </summary>
        [EnumStringValue("HMQ")]
        HMQ,

        /// <summary>
        /// hectometre
        /// </summary>
        [EnumStringValue("HMT")]
        HMT,

        /// <summary>
        /// hectolitre of pure alcohol
        /// </summary>
        [EnumStringValue("HPA")]
        HPA,

        /// <summary>
        /// hertz
        /// </summary>
        [EnumStringValue("HTZ")]
        HTZ,

        /// <summary>
        /// Piece Week
        /// </summary>
        [EnumStringValue("HWE")]
        HWE,

        /// <summary>
        /// inch pound (pound inch)
        /// </summary>
        [EnumStringValue("IA")]
        IA,

        /// <summary>
        /// international sugar degree
        /// </summary>
        [EnumStringValue("ISD")]
        ISD,

        /// <summary>
        /// inch per second
        /// </summary>
        [EnumStringValue("IU")]
        IU,

        /// <summary>
        /// international unit per gram
        /// </summary>
        [EnumStringValue("IUG")]
        IUG,

        /// <summary>
        /// inch per second squared
        /// </summary>
        [EnumStringValue("IV")]
        IV,

        /// <summary>
        /// percent per millimetre
        /// </summary>
        [EnumStringValue("J10")]
        J10,

        /// <summary>
        /// per mille per psi
        /// </summary>
        [EnumStringValue("J12")]
        J12,

        /// <summary>
        /// degree API
        /// </summary>
        [EnumStringValue("J13")]
        J13,

        /// <summary>
        /// degree Baume (origin scale)
        /// </summary>
        [EnumStringValue("J14")]
        J14,

        /// <summary>
        /// degree Baume (US heavy)
        /// </summary>
        [EnumStringValue("J15")]
        J15,

        /// <summary>
        /// degree Baume (US light)
        /// </summary>
        [EnumStringValue("J16")]
        J16,

        /// <summary>
        /// degree Balling
        /// </summary>
        [EnumStringValue("J17")]
        J17,

        /// <summary>
        /// degree Brix
        /// </summary>
        [EnumStringValue("J18")]
        J18,

        /// <summary>
        /// degree Fahrenheit hour square foot per British thermal unit (thermochemical)
        /// </summary>
        [EnumStringValue("J19")]
        J19,

        /// <summary>
        /// joule per kilogram
        /// </summary>
        [EnumStringValue("J2")]
        J2,

        /// <summary>
        /// degree Fahrenheit per kelvin
        /// </summary>
        [EnumStringValue("J20")]
        J20,

        /// <summary>
        /// degree Fahrenheit per bar
        /// </summary>
        [EnumStringValue("J21")]
        J21,

        /// <summary>
        /// degree Fahrenheit hour square foot per British thermal unit (international table)
        /// </summary>
        [EnumStringValue("J22")]
        J22,

        /// <summary>
        /// degree Fahrenheit per hour
        /// </summary>
        [EnumStringValue("J23")]
        J23,

        /// <summary>
        /// degree Fahrenheit per minute
        /// </summary>
        [EnumStringValue("J24")]
        J24,

        /// <summary>
        /// degree Fahrenheit per second
        /// </summary>
        [EnumStringValue("J25")]
        J25,

        /// <summary>
        /// reciprocal degree Fahrenheit
        /// </summary>
        [EnumStringValue("J26")]
        J26,

        /// <summary>
        /// degree Oechsle
        /// </summary>
        [EnumStringValue("J27")]
        J27,

        /// <summary>
        /// degree Rankine per hour
        /// </summary>
        [EnumStringValue("J28")]
        J28,

        /// <summary>
        /// degree Rankine per minute
        /// </summary>
        [EnumStringValue("J29")]
        J29,

        /// <summary>
        /// degree Rankine per second
        /// </summary>
        [EnumStringValue("J30")]
        J30,

        /// <summary>
        /// degree Twaddell
        /// </summary>
        [EnumStringValue("J31")]
        J31,

        /// <summary>
        /// micropoise
        /// </summary>
        [EnumStringValue("J32")]
        J32,

        /// <summary>
        /// microgram per kilogram
        /// </summary>
        [EnumStringValue("J33")]
        J33,

        /// <summary>
        /// microgram per cubic metre kelvin
        /// </summary>
        [EnumStringValue("J34")]
        J34,

        /// <summary>
        /// microgram per cubic metre bar
        /// </summary>
        [EnumStringValue("J35")]
        J35,

        /// <summary>
        /// microlitre per litre
        /// </summary>
        [EnumStringValue("J36")]
        J36,

        /// <summary>
        /// baud
        /// </summary>
        [EnumStringValue("J38")]
        J38,

        /// <summary>
        /// British thermal unit (mean)
        /// </summary>
        [EnumStringValue("J39")]
        J39,

        /// <summary>
        /// British thermal unit (international table) foot per hour square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("J40")]
        J40,

        /// <summary>
        /// British thermal unit (international table) inch per hour square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("J41")]
        J41,

        /// <summary>
        /// British thermal unit (international table) inch per second square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("J42")]
        J42,

        /// <summary>
        /// British thermal unit (international table) per pound degree Fahrenheit
        /// </summary>
        [EnumStringValue("J43")]
        J43,

        /// <summary>
        /// British thermal unit (international table) per minute
        /// </summary>
        [EnumStringValue("J44")]
        J44,

        /// <summary>
        /// British thermal unit (international table) per second
        /// </summary>
        [EnumStringValue("J45")]
        J45,

        /// <summary>
        /// British thermal unit (thermochemical) foot per hour square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("J46")]
        J46,

        /// <summary>
        /// British thermal unit (thermochemical) per hour
        /// </summary>
        [EnumStringValue("J47")]
        J47,

        /// <summary>
        /// British thermal unit (thermochemical) inch per hour square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("J48")]
        J48,

        /// <summary>
        /// British thermal unit (thermochemical) inch per second square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("J49")]
        J49,

        /// <summary>
        /// British thermal unit (thermochemical) per pound degree Fahrenheit
        /// </summary>
        [EnumStringValue("J50")]
        J50,

        /// <summary>
        /// British thermal unit (thermochemical) per minute
        /// </summary>
        [EnumStringValue("J51")]
        J51,

        /// <summary>
        /// British thermal unit (thermochemical) per second
        /// </summary>
        [EnumStringValue("J52")]
        J52,

        /// <summary>
        /// coulomb square metre per kilogram
        /// </summary>
        [EnumStringValue("J53")]
        J53,

        /// <summary>
        /// megabaud
        /// </summary>
        [EnumStringValue("J54")]
        J54,

        /// <summary>
        /// watt second
        /// </summary>
        [EnumStringValue("J55")]
        J55,

        /// <summary>
        /// bar per bar
        /// </summary>
        [EnumStringValue("J56")]
        J56,

        /// <summary>
        /// barrel (UK petroleum)
        /// </summary>
        [EnumStringValue("J57")]
        J57,

        /// <summary>
        /// barrel (UK petroleum) per minute
        /// </summary>
        [EnumStringValue("J58")]
        J58,

        /// <summary>
        /// barrel (UK petroleum) per day
        /// </summary>
        [EnumStringValue("J59")]
        J59,

        /// <summary>
        /// barrel (UK petroleum) per hour
        /// </summary>
        [EnumStringValue("J60")]
        J60,

        /// <summary>
        /// barrel (UK petroleum) per second
        /// </summary>
        [EnumStringValue("J61")]
        J61,

        /// <summary>
        /// barrel (US petroleum) per hour
        /// </summary>
        [EnumStringValue("J62")]
        J62,

        /// <summary>
        /// barrel (US petroleum) per second
        /// </summary>
        [EnumStringValue("J63")]
        J63,

        /// <summary>
        /// bushel (UK) per day
        /// </summary>
        [EnumStringValue("J64")]
        J64,

        /// <summary>
        /// bushel (UK) per hour
        /// </summary>
        [EnumStringValue("J65")]
        J65,

        /// <summary>
        /// bushel (UK) per minute
        /// </summary>
        [EnumStringValue("J66")]
        J66,

        /// <summary>
        /// bushel (UK) per second
        /// </summary>
        [EnumStringValue("J67")]
        J67,

        /// <summary>
        /// bushel (US dry) per day
        /// </summary>
        [EnumStringValue("J68")]
        J68,

        /// <summary>
        /// bushel (US dry) per hour
        /// </summary>
        [EnumStringValue("J69")]
        J69,

        /// <summary>
        /// bushel (US dry) per minute
        /// </summary>
        [EnumStringValue("J70")]
        J70,

        /// <summary>
        /// bushel (US dry) per second
        /// </summary>
        [EnumStringValue("J71")]
        J71,

        /// <summary>
        /// centinewton metre
        /// </summary>
        [EnumStringValue("J72")]
        J72,

        /// <summary>
        /// centipoise per kelvin
        /// </summary>
        [EnumStringValue("J73")]
        J73,

        /// <summary>
        /// centipoise per bar
        /// </summary>
        [EnumStringValue("J74")]
        J74,

        /// <summary>
        /// calorie (mean)
        /// </summary>
        [EnumStringValue("J75")]
        J75,

        /// <summary>
        /// calorie (international table) per gram degree Celsius
        /// </summary>
        [EnumStringValue("J76")]
        J76,

        /// <summary>
        /// calorie (thermochemical) per centimetre second degree Celsius
        /// </summary>
        [EnumStringValue("J78")]
        J78,

        /// <summary>
        /// calorie (thermochemical) per gram degree Celsius
        /// </summary>
        [EnumStringValue("J79")]
        J79,

        /// <summary>
        /// calorie (thermochemical) per minute
        /// </summary>
        [EnumStringValue("J81")]
        J81,

        /// <summary>
        /// calorie (thermochemical) per second
        /// </summary>
        [EnumStringValue("J82")]
        J82,

        /// <summary>
        /// clo
        /// </summary>
        [EnumStringValue("J83")]
        J83,

        /// <summary>
        /// centimetre per second kelvin
        /// </summary>
        [EnumStringValue("J84")]
        J84,

        /// <summary>
        /// centimetre per second bar
        /// </summary>
        [EnumStringValue("J85")]
        J85,

        /// <summary>
        /// cubic centimetre per cubic metre
        /// </summary>
        [EnumStringValue("J87")]
        J87,

        /// <summary>
        /// cubic decimetre per day
        /// </summary>
        [EnumStringValue("J90")]
        J90,

        /// <summary>
        /// cubic decimetre per cubic metre
        /// </summary>
        [EnumStringValue("J91")]
        J91,

        /// <summary>
        /// cubic decimetre per minute
        /// </summary>
        [EnumStringValue("J92")]
        J92,

        /// <summary>
        /// cubic decimetre per second
        /// </summary>
        [EnumStringValue("J93")]
        J93,

        /// <summary>
        /// ounce (UK fluid) per day
        /// </summary>
        [EnumStringValue("J95")]
        J95,

        /// <summary>
        /// ounce (UK fluid) per hour
        /// </summary>
        [EnumStringValue("J96")]
        J96,

        /// <summary>
        /// ounce (UK fluid) per minute
        /// </summary>
        [EnumStringValue("J97")]
        J97,

        /// <summary>
        /// ounce (UK fluid) per second
        /// </summary>
        [EnumStringValue("J98")]
        J98,

        /// <summary>
        /// ounce (US fluid) per day
        /// </summary>
        [EnumStringValue("J99")]
        J99,

        /// <summary>
        /// joule per kelvin
        /// </summary>
        [EnumStringValue("JE")]
        JE,

        /// <summary>
        /// megajoule per kilogram
        /// </summary>
        [EnumStringValue("JK")]
        JK,

        /// <summary>
        /// megajoule per cubic metre
        /// </summary>
        [EnumStringValue("JM")]
        JM,

        /// <summary>
        /// pipeline joint
        /// </summary>
        [EnumStringValue("JNT")]
        JNT,

        /// <summary>
        /// joule
        /// </summary>
        [EnumStringValue("JOU")]
        JOU,

        /// <summary>
        /// number of jewels
        /// </summary>
        [EnumStringValue("JWL")]
        JWL,

        /// <summary>
        /// ounce (US fluid) per hour
        /// </summary>
        [EnumStringValue("K10")]
        K10,

        /// <summary>
        /// ounce (US fluid) per minute
        /// </summary>
        [EnumStringValue("K11")]
        K11,

        /// <summary>
        /// ounce (US fluid) per second
        /// </summary>
        [EnumStringValue("K12")]
        K12,

        /// <summary>
        /// foot per degree Fahrenheit
        /// </summary>
        [EnumStringValue("K13")]
        K13,

        /// <summary>
        /// foot per hour
        /// </summary>
        [EnumStringValue("K14")]
        K14,

        /// <summary>
        /// foot pound-force per hour
        /// </summary>
        [EnumStringValue("K15")]
        K15,

        /// <summary>
        /// foot pound-force per minute
        /// </summary>
        [EnumStringValue("K16")]
        K16,

        /// <summary>
        /// foot per psi
        /// </summary>
        [EnumStringValue("K17")]
        K17,

        /// <summary>
        /// foot per second degree Fahrenheit
        /// </summary>
        [EnumStringValue("K18")]
        K18,

        /// <summary>
        /// foot per second psi
        /// </summary>
        [EnumStringValue("K19")]
        K19,

        /// <summary>
        /// kilovolt ampere reactive demand
        /// </summary>
        [EnumStringValue("K2")]
        K2,

        /// <summary>
        /// reciprocal cubic foot
        /// </summary>
        [EnumStringValue("K20")]
        K20,

        /// <summary>
        /// cubic foot per degree Fahrenheit
        /// </summary>
        [EnumStringValue("K21")]
        K21,

        /// <summary>
        /// cubic foot per day
        /// </summary>
        [EnumStringValue("K22")]
        K22,

        /// <summary>
        /// cubic foot per psi
        /// </summary>
        [EnumStringValue("K23")]
        K23,

        /// <summary>
        /// gallon (UK) per day
        /// </summary>
        [EnumStringValue("K26")]
        K26,

        /// <summary>
        /// gallon (UK) per hour
        /// </summary>
        [EnumStringValue("K27")]
        K27,

        /// <summary>
        /// gallon (UK) per second
        /// </summary>
        [EnumStringValue("K28")]
        K28,

        /// <summary>
        /// gallon (US liquid) per second
        /// </summary>
        [EnumStringValue("K30")]
        K30,

        /// <summary>
        /// gram-force per square centimetre
        /// </summary>
        [EnumStringValue("K31")]
        K31,

        /// <summary>
        /// gill (UK) per day
        /// </summary>
        [EnumStringValue("K32")]
        K32,

        /// <summary>
        /// gill (UK) per hour
        /// </summary>
        [EnumStringValue("K33")]
        K33,

        /// <summary>
        /// gill (UK) per minute
        /// </summary>
        [EnumStringValue("K34")]
        K34,

        /// <summary>
        /// gill (UK) per second
        /// </summary>
        [EnumStringValue("K35")]
        K35,

        /// <summary>
        /// gill (US) per day
        /// </summary>
        [EnumStringValue("K36")]
        K36,

        /// <summary>
        /// gill (US) per hour
        /// </summary>
        [EnumStringValue("K37")]
        K37,

        /// <summary>
        /// gill (US) per minute
        /// </summary>
        [EnumStringValue("K38")]
        K38,

        /// <summary>
        /// gill (US) per second
        /// </summary>
        [EnumStringValue("K39")]
        K39,

        /// <summary>
        /// grain per gallon (US)
        /// </summary>
        [EnumStringValue("K41")]
        K41,

        /// <summary>
        /// horsepower (boiler)
        /// </summary>
        [EnumStringValue("K42")]
        K42,

        /// <summary>
        /// horsepower (electric)
        /// </summary>
        [EnumStringValue("K43")]
        K43,

        /// <summary>
        /// inch per degree Fahrenheit
        /// </summary>
        [EnumStringValue("K45")]
        K45,

        /// <summary>
        /// inch per psi
        /// </summary>
        [EnumStringValue("K46")]
        K46,

        /// <summary>
        /// inch per second degree Fahrenheit
        /// </summary>
        [EnumStringValue("K47")]
        K47,

        /// <summary>
        /// inch per second psi
        /// </summary>
        [EnumStringValue("K48")]
        K48,

        /// <summary>
        /// reciprocal cubic inch
        /// </summary>
        [EnumStringValue("K49")]
        K49,

        /// <summary>
        /// kilobaud
        /// </summary>
        [EnumStringValue("K50")]
        K50,

        /// <summary>
        /// kilocalorie (mean)
        /// </summary>
        [EnumStringValue("K51")]
        K51,

        /// <summary>
        /// kilocalorie (international table) per hour metre degree Celsius
        /// </summary>
        [EnumStringValue("K52")]
        K52,

        /// <summary>
        /// kilocalorie (thermochemical)
        /// </summary>
        [EnumStringValue("K53")]
        K53,

        /// <summary>
        /// kilocalorie (thermochemical) per minute
        /// </summary>
        [EnumStringValue("K54")]
        K54,

        /// <summary>
        /// kilocalorie (thermochemical) per second
        /// </summary>
        [EnumStringValue("K55")]
        K55,

        /// <summary>
        /// kilomole per hour
        /// </summary>
        [EnumStringValue("K58")]
        K58,

        /// <summary>
        /// kilomole per cubic metre kelvin
        /// </summary>
        [EnumStringValue("K59")]
        K59,

        /// <summary>
        /// kilomole per cubic metre bar
        /// </summary>
        [EnumStringValue("K60")]
        K60,

        /// <summary>
        /// kilomole per minute
        /// </summary>
        [EnumStringValue("K61")]
        K61,

        /// <summary>
        /// litre per litre
        /// </summary>
        [EnumStringValue("K62")]
        K62,

        /// <summary>
        /// reciprocal litre
        /// </summary>
        [EnumStringValue("K63")]
        K63,

        /// <summary>
        /// pound (avoirdupois) per degree Fahrenheit
        /// </summary>
        [EnumStringValue("K64")]
        K64,

        /// <summary>
        /// pound (avoirdupois) square foot
        /// </summary>
        [EnumStringValue("K65")]
        K65,

        /// <summary>
        /// pound (avoirdupois) per day
        /// </summary>
        [EnumStringValue("K66")]
        K66,

        /// <summary>
        /// pound per foot hour
        /// </summary>
        [EnumStringValue("K67")]
        K67,

        /// <summary>
        /// pound per foot second
        /// </summary>
        [EnumStringValue("K68")]
        K68,

        /// <summary>
        /// pound (avoirdupois) per cubic foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("K69")]
        K69,

        /// <summary>
        /// pound (avoirdupois) per cubic foot psi
        /// </summary>
        [EnumStringValue("K70")]
        K70,

        /// <summary>
        /// pound (avoirdupois) per gallon (UK)
        /// </summary>
        [EnumStringValue("K71")]
        K71,

        /// <summary>
        /// pound (avoirdupois) per hour degree Fahrenheit
        /// </summary>
        [EnumStringValue("K73")]
        K73,

        /// <summary>
        /// pound (avoirdupois) per hour psi
        /// </summary>
        [EnumStringValue("K74")]
        K74,

        /// <summary>
        /// pound (avoirdupois) per cubic inch degree Fahrenheit
        /// </summary>
        [EnumStringValue("K75")]
        K75,

        /// <summary>
        /// pound (avoirdupois) per cubic inch psi
        /// </summary>
        [EnumStringValue("K76")]
        K76,

        /// <summary>
        /// pound (avoirdupois) per psi
        /// </summary>
        [EnumStringValue("K77")]
        K77,

        /// <summary>
        /// pound (avoirdupois) per minute
        /// </summary>
        [EnumStringValue("K78")]
        K78,

        /// <summary>
        /// pound (avoirdupois) per minute degree Fahrenheit
        /// </summary>
        [EnumStringValue("K79")]
        K79,

        /// <summary>
        /// pound (avoirdupois) per minute psi
        /// </summary>
        [EnumStringValue("K80")]
        K80,

        /// <summary>
        /// pound (avoirdupois) per second
        /// </summary>
        [EnumStringValue("K81")]
        K81,

        /// <summary>
        /// pound (avoirdupois) per second degree Fahrenheit
        /// </summary>
        [EnumStringValue("K82")]
        K82,

        /// <summary>
        /// pound (avoirdupois) per second psi
        /// </summary>
        [EnumStringValue("K83")]
        K83,

        /// <summary>
        /// pound per cubic yard
        /// </summary>
        [EnumStringValue("K84")]
        K84,

        /// <summary>
        /// pound-force per square foot
        /// </summary>
        [EnumStringValue("K85")]
        K85,

        /// <summary>
        /// pound-force per square inch degree Fahrenheit
        /// </summary>
        [EnumStringValue("K86")]
        K86,

        /// <summary>
        /// psi cubic inch per second
        /// </summary>
        [EnumStringValue("K87")]
        K87,

        /// <summary>
        /// psi litre per second
        /// </summary>
        [EnumStringValue("K88")]
        K88,

        /// <summary>
        /// psi cubic metre per second
        /// </summary>
        [EnumStringValue("K89")]
        K89,

        /// <summary>
        /// psi cubic yard per second
        /// </summary>
        [EnumStringValue("K90")]
        K90,

        /// <summary>
        /// pound-force second per square foot
        /// </summary>
        [EnumStringValue("K91")]
        K91,

        /// <summary>
        /// pound-force second per square inch
        /// </summary>
        [EnumStringValue("K92")]
        K92,

        /// <summary>
        /// reciprocal psi
        /// </summary>
        [EnumStringValue("K93")]
        K93,

        /// <summary>
        /// quart (UK liquid) per day
        /// </summary>
        [EnumStringValue("K94")]
        K94,

        /// <summary>
        /// quart (UK liquid) per hour
        /// </summary>
        [EnumStringValue("K95")]
        K95,

        /// <summary>
        /// quart (UK liquid) per minute
        /// </summary>
        [EnumStringValue("K96")]
        K96,

        /// <summary>
        /// quart (UK liquid) per second
        /// </summary>
        [EnumStringValue("K97")]
        K97,

        /// <summary>
        /// quart (US liquid) per day
        /// </summary>
        [EnumStringValue("K98")]
        K98,

        /// <summary>
        /// quart (US liquid) per hour
        /// </summary>
        [EnumStringValue("K99")]
        K99,

        /// <summary>
        /// cake
        /// </summary>
        [EnumStringValue("KA")]
        KA,

        /// <summary>
        /// katal
        /// </summary>
        [EnumStringValue("KAT")]
        KAT,

        /// <summary>
        /// kilocharacter
        /// </summary>
        [EnumStringValue("KB")]
        KB,

        /// <summary>
        /// kilobar
        /// </summary>
        [EnumStringValue("KBA")]
        KBA,

        /// <summary>
        /// kilogram of choline chloride
        /// </summary>
        [EnumStringValue("KCC")]
        KCC,

        /// <summary>
        /// kilogram drained net weight
        /// </summary>
        [EnumStringValue("KDW")]
        KDW,

        /// <summary>
        /// kelvin
        /// </summary>
        [EnumStringValue("KEL")]
        KEL,

        /// <summary>
        /// kilogram per second
        /// </summary>
        [EnumStringValue("KGS")]
        KGS,

        /// <summary>
        /// kilogram of hydrogen peroxide
        /// </summary>
        [EnumStringValue("KHY")]
        KHY,

        /// <summary>
        /// kilohertz
        /// </summary>
        [EnumStringValue("KHZ")]
        KHZ,

        /// <summary>
        /// kilogram per millimetre width
        /// </summary>
        [EnumStringValue("KI")]
        KI,

        /// <summary>
        /// kilogram, including container
        /// </summary>
        [EnumStringValue("KIC")]
        KIC,

        /// <summary>
        /// kilogram, including inner packaging
        /// </summary>
        [EnumStringValue("KIP")]
        KIP,

        /// <summary>
        /// kilosegment
        /// </summary>
        [EnumStringValue("KJ")]
        KJ,

        /// <summary>
        /// kilogram per metre
        /// </summary>
        [EnumStringValue("KL")]
        KL,

        /// <summary>
        /// lactic dry material percentage
        /// </summary>
        [EnumStringValue("KLK")]
        KLK,

        /// <summary>
        /// kilolux
        /// </summary>
        [EnumStringValue("KLX")]
        KLX,

        /// <summary>
        /// kilogram of methylamine
        /// </summary>
        [EnumStringValue("KMA")]
        KMA,

        /// <summary>
        /// kilometre per hour
        /// </summary>
        [EnumStringValue("KMH")]
        KMH,

        /// <summary>
        /// square kilometre
        /// </summary>
        [EnumStringValue("KMK")]
        KMK,

        /// <summary>
        /// kilogram per cubic metre
        /// </summary>
        [EnumStringValue("KMQ")]
        KMQ,

        /// <summary>
        /// kilogram of nitrogen
        /// </summary>
        [EnumStringValue("KNI")]
        KNI,

        /// <summary>
        /// kilonewton per square metre
        /// </summary>
        [EnumStringValue("KNM")]
        KNM,

        /// <summary>
        /// kilogram named substance
        /// </summary>
        [EnumStringValue("KNS")]
        KNS,

        /// <summary>
        /// knot
        /// </summary>
        [EnumStringValue("KNT")]
        KNT,

        /// <summary>
        /// milliequivalence caustic potash per gram of product
        /// </summary>
        [EnumStringValue("KO")]
        KO,

        /// <summary>
        /// kilopascal
        /// </summary>
        [EnumStringValue("KPA")]
        KPA,

        /// <summary>
        /// kilogram of potassium hydroxide (caustic potash)
        /// </summary>
        [EnumStringValue("KPH")]
        KPH,

        /// <summary>
        /// kilogram of potassium oxide
        /// </summary>
        [EnumStringValue("KPO")]
        KPO,

        /// <summary>
        /// kilogram of phosphorus pentoxide (phosphoric anhydride)
        /// </summary>
        [EnumStringValue("KPP")]
        KPP,

        /// <summary>
        /// kiloroentgen
        /// </summary>
        [EnumStringValue("KR")]
        KR,

        /// <summary>
        /// kilogram of substance 90 % dry
        /// </summary>
        [EnumStringValue("KSD")]
        KSD,

        /// <summary>
        /// kilogram of sodium hydroxide (caustic soda)
        /// </summary>
        [EnumStringValue("KSH")]
        KSH,

        /// <summary>
        /// kilotonne
        /// </summary>
        [EnumStringValue("KTN")]
        KTN,

        /// <summary>
        /// kilogram of uranium
        /// </summary>
        [EnumStringValue("KUR")]
        KUR,

        /// <summary>
        /// kilovolt - ampere
        /// </summary>
        [EnumStringValue("KVA")]
        KVA,

        /// <summary>
        /// kilovolt
        /// </summary>
        [EnumStringValue("KVT")]
        KVT,

        /// <summary>
        /// kilogram per millimetre
        /// </summary>
        [EnumStringValue("KW")]
        KW,

        /// <summary>
        /// Kilowatt hour per normalized cubic metre
        /// </summary>
        [EnumStringValue("KWN")]
        KWN,

        /// <summary>
        /// kilogram of tungsten trioxide
        /// </summary>
        [EnumStringValue("KWO")]
        KWO,

        /// <summary>
        /// Kilowatt hour per standard cubic metre
        /// </summary>
        [EnumStringValue("KWS")]
        KWS,

        /// <summary>
        /// kilowatt year
        /// </summary>
        [EnumStringValue("KWY")]
        KWY,

        /// <summary>
        /// millilitre per kilogram
        /// </summary>
        [EnumStringValue("KX")]
        KX,

        /// <summary>
        /// quart (US liquid) per minute
        /// </summary>
        [EnumStringValue("L10")]
        L10,

        /// <summary>
        /// quart (US liquid) per second
        /// </summary>
        [EnumStringValue("L11")]
        L11,

        /// <summary>
        /// metre per second kelvin
        /// </summary>
        [EnumStringValue("L12")]
        L12,

        /// <summary>
        /// metre per second bar
        /// </summary>
        [EnumStringValue("L13")]
        L13,

        /// <summary>
        /// square metre hour degree Celsius per kilocalorie (international table)
        /// </summary>
        [EnumStringValue("L14")]
        L14,

        /// <summary>
        /// millipascal second per kelvin
        /// </summary>
        [EnumStringValue("L15")]
        L15,

        /// <summary>
        /// millipascal second per bar
        /// </summary>
        [EnumStringValue("L16")]
        L16,

        /// <summary>
        /// milligram per cubic metre kelvin
        /// </summary>
        [EnumStringValue("L17")]
        L17,

        /// <summary>
        /// milligram per cubic metre bar
        /// </summary>
        [EnumStringValue("L18")]
        L18,

        /// <summary>
        /// millilitre per litre
        /// </summary>
        [EnumStringValue("L19")]
        L19,

        /// <summary>
        /// litre per minute
        /// </summary>
        [EnumStringValue("L2")]
        L2,

        /// <summary>
        /// reciprocal cubic millimetre
        /// </summary>
        [EnumStringValue("L20")]
        L20,

        /// <summary>
        /// cubic millimetre per cubic metre
        /// </summary>
        [EnumStringValue("L21")]
        L21,

        /// <summary>
        /// mole per hour
        /// </summary>
        [EnumStringValue("L23")]
        L23,

        /// <summary>
        /// mole per kilogram kelvin
        /// </summary>
        [EnumStringValue("L24")]
        L24,

        /// <summary>
        /// mole per kilogram bar
        /// </summary>
        [EnumStringValue("L25")]
        L25,

        /// <summary>
        /// mole per litre kelvin
        /// </summary>
        [EnumStringValue("L26")]
        L26,

        /// <summary>
        /// mole per litre bar
        /// </summary>
        [EnumStringValue("L27")]
        L27,

        /// <summary>
        /// mole per cubic metre kelvin
        /// </summary>
        [EnumStringValue("L28")]
        L28,

        /// <summary>
        /// mole per cubic metre bar
        /// </summary>
        [EnumStringValue("L29")]
        L29,

        /// <summary>
        /// mole per minute
        /// </summary>
        [EnumStringValue("L30")]
        L30,

        /// <summary>
        /// milliroentgen aequivalent men
        /// </summary>
        [EnumStringValue("L31")]
        L31,

        /// <summary>
        /// nanogram per kilogram
        /// </summary>
        [EnumStringValue("L32")]
        L32,

        /// <summary>
        /// ounce (avoirdupois) per day
        /// </summary>
        [EnumStringValue("L33")]
        L33,

        /// <summary>
        /// ounce (avoirdupois) per hour
        /// </summary>
        [EnumStringValue("L34")]
        L34,

        /// <summary>
        /// ounce (avoirdupois) per minute
        /// </summary>
        [EnumStringValue("L35")]
        L35,

        /// <summary>
        /// ounce (avoirdupois) per second
        /// </summary>
        [EnumStringValue("L36")]
        L36,

        /// <summary>
        /// ounce (avoirdupois) per gallon (UK)
        /// </summary>
        [EnumStringValue("L37")]
        L37,

        /// <summary>
        /// ounce (avoirdupois) per gallon (US)
        /// </summary>
        [EnumStringValue("L38")]
        L38,

        /// <summary>
        /// ounce (avoirdupois) per cubic inch
        /// </summary>
        [EnumStringValue("L39")]
        L39,

        /// <summary>
        /// ounce (avoirdupois)-force
        /// </summary>
        [EnumStringValue("L40")]
        L40,

        /// <summary>
        /// ounce (avoirdupois)-force inch
        /// </summary>
        [EnumStringValue("L41")]
        L41,

        /// <summary>
        /// picosiemens per metre
        /// </summary>
        [EnumStringValue("L42")]
        L42,

        /// <summary>
        /// peck (UK)
        /// </summary>
        [EnumStringValue("L43")]
        L43,

        /// <summary>
        /// peck (UK) per day
        /// </summary>
        [EnumStringValue("L44")]
        L44,

        /// <summary>
        /// peck (UK) per hour
        /// </summary>
        [EnumStringValue("L45")]
        L45,

        /// <summary>
        /// peck (UK) per minute
        /// </summary>
        [EnumStringValue("L46")]
        L46,

        /// <summary>
        /// peck (UK) per second
        /// </summary>
        [EnumStringValue("L47")]
        L47,

        /// <summary>
        /// peck (US dry) per day
        /// </summary>
        [EnumStringValue("L48")]
        L48,

        /// <summary>
        /// peck (US dry) per hour
        /// </summary>
        [EnumStringValue("L49")]
        L49,

        /// <summary>
        /// peck (US dry) per minute
        /// </summary>
        [EnumStringValue("L50")]
        L50,

        /// <summary>
        /// peck (US dry) per second
        /// </summary>
        [EnumStringValue("L51")]
        L51,

        /// <summary>
        /// psi per psi
        /// </summary>
        [EnumStringValue("L52")]
        L52,

        /// <summary>
        /// pint (UK) per day
        /// </summary>
        [EnumStringValue("L53")]
        L53,

        /// <summary>
        /// pint (UK) per hour
        /// </summary>
        [EnumStringValue("L54")]
        L54,

        /// <summary>
        /// pint (UK) per minute
        /// </summary>
        [EnumStringValue("L55")]
        L55,

        /// <summary>
        /// pint (UK) per second
        /// </summary>
        [EnumStringValue("L56")]
        L56,

        /// <summary>
        /// pint (US liquid) per day
        /// </summary>
        [EnumStringValue("L57")]
        L57,

        /// <summary>
        /// pint (US liquid) per hour
        /// </summary>
        [EnumStringValue("L58")]
        L58,

        /// <summary>
        /// pint (US liquid) per minute
        /// </summary>
        [EnumStringValue("L59")]
        L59,

        /// <summary>
        /// pint (US liquid) per second
        /// </summary>
        [EnumStringValue("L60")]
        L60,

        /// <summary>
        /// slug per day
        /// </summary>
        [EnumStringValue("L63")]
        L63,

        /// <summary>
        /// slug per foot second
        /// </summary>
        [EnumStringValue("L64")]
        L64,

        /// <summary>
        /// slug per cubic foot
        /// </summary>
        [EnumStringValue("L65")]
        L65,

        /// <summary>
        /// slug per hour
        /// </summary>
        [EnumStringValue("L66")]
        L66,

        /// <summary>
        /// slug per minute
        /// </summary>
        [EnumStringValue("L67")]
        L67,

        /// <summary>
        /// slug per second
        /// </summary>
        [EnumStringValue("L68")]
        L68,

        /// <summary>
        /// tonne per kelvin
        /// </summary>
        [EnumStringValue("L69")]
        L69,

        /// <summary>
        /// tonne per bar
        /// </summary>
        [EnumStringValue("L70")]
        L70,

        /// <summary>
        /// tonne per day
        /// </summary>
        [EnumStringValue("L71")]
        L71,

        /// <summary>
        /// tonne per day kelvin
        /// </summary>
        [EnumStringValue("L72")]
        L72,

        /// <summary>
        /// tonne per day bar
        /// </summary>
        [EnumStringValue("L73")]
        L73,

        /// <summary>
        /// tonne per hour kelvin
        /// </summary>
        [EnumStringValue("L74")]
        L74,

        /// <summary>
        /// tonne per hour bar
        /// </summary>
        [EnumStringValue("L75")]
        L75,

        /// <summary>
        /// tonne per cubic metre kelvin
        /// </summary>
        [EnumStringValue("L76")]
        L76,

        /// <summary>
        /// tonne per cubic metre bar
        /// </summary>
        [EnumStringValue("L77")]
        L77,

        /// <summary>
        /// tonne per minute
        /// </summary>
        [EnumStringValue("L78")]
        L78,

        /// <summary>
        /// tonne per minute kelvin
        /// </summary>
        [EnumStringValue("L79")]
        L79,

        /// <summary>
        /// tonne per minute bar
        /// </summary>
        [EnumStringValue("L80")]
        L80,

        /// <summary>
        /// tonne per second
        /// </summary>
        [EnumStringValue("L81")]
        L81,

        /// <summary>
        /// tonne per second kelvin
        /// </summary>
        [EnumStringValue("L82")]
        L82,

        /// <summary>
        /// tonne per second bar
        /// </summary>
        [EnumStringValue("L83")]
        L83,

        /// <summary>
        /// ton (UK shipping)
        /// </summary>
        [EnumStringValue("L84")]
        L84,

        /// <summary>
        /// ton long per day
        /// </summary>
        [EnumStringValue("L85")]
        L85,

        /// <summary>
        /// ton (US shipping)
        /// </summary>
        [EnumStringValue("L86")]
        L86,

        /// <summary>
        /// ton short per degree Fahrenheit
        /// </summary>
        [EnumStringValue("L87")]
        L87,

        /// <summary>
        /// ton short per day
        /// </summary>
        [EnumStringValue("L88")]
        L88,

        /// <summary>
        /// ton short per hour degree Fahrenheit
        /// </summary>
        [EnumStringValue("L89")]
        L89,

        /// <summary>
        /// ton short per hour psi
        /// </summary>
        [EnumStringValue("L90")]
        L90,

        /// <summary>
        /// ton short per psi
        /// </summary>
        [EnumStringValue("L91")]
        L91,

        /// <summary>
        /// ton (UK long) per cubic yard
        /// </summary>
        [EnumStringValue("L92")]
        L92,

        /// <summary>
        /// ton (US short) per cubic yard
        /// </summary>
        [EnumStringValue("L93")]
        L93,

        /// <summary>
        /// common year
        /// </summary>
        [EnumStringValue("L95")]
        L95,

        /// <summary>
        /// sidereal year
        /// </summary>
        [EnumStringValue("L96")]
        L96,

        /// <summary>
        /// yard per degree Fahrenheit
        /// </summary>
        [EnumStringValue("L98")]
        L98,

        /// <summary>
        /// yard per psi
        /// </summary>
        [EnumStringValue("L99")]
        L99,

        /// <summary>
        /// pound per cubic inch
        /// </summary>
        [EnumStringValue("LA")]
        LA,

        /// <summary>
        /// lactose excess percentage
        /// </summary>
        [EnumStringValue("LAC")]
        LAC,

        /// <summary>
        /// troy pound (US)
        /// </summary>
        [EnumStringValue("LBT")]
        LBT,

        /// <summary>
        /// litre per day
        /// </summary>
        [EnumStringValue("LD")]
        LD,

        /// <summary>
        /// leaf
        /// </summary>
        [EnumStringValue("LEF")]
        LEF,

        /// <summary>
        /// linear foot
        /// </summary>
        [EnumStringValue("LF")]
        LF,

        /// <summary>
        /// labour hour
        /// </summary>
        [EnumStringValue("LH")]
        LH,

        /// <summary>
        /// link
        /// </summary>
        [EnumStringValue("LK")]
        LK,

        /// <summary>
        /// linear metre
        /// </summary>
        [EnumStringValue("LM")]
        LM,

        /// <summary>
        /// lot  [unit of procurement]
        /// </summary>
        [EnumStringValue("LO")]
        LO,

        /// <summary>
        /// liquid pound
        /// </summary>
        [EnumStringValue("LP")]
        LP,

        /// <summary>
        /// litre of pure alcohol
        /// </summary>
        [EnumStringValue("LPA")]
        LPA,

        /// <summary>
        /// layer
        /// </summary>
        [EnumStringValue("LR")]
        LR,

        /// <summary>
        /// ton (UK) or long ton (US)
        /// </summary>
        [EnumStringValue("LTN")]
        LTN,

        /// <summary>
        /// metric ton, lubricating oil
        /// </summary>
        [EnumStringValue("LUB")]
        LUB,

        /// <summary>
        /// lumen
        /// </summary>
        [EnumStringValue("LUM")]
        LUM,

        /// <summary>
        /// linear yard
        /// </summary>
        [EnumStringValue("LY")]
        LY,

        /// <summary>
        /// milligram per litre
        /// </summary>
        [EnumStringValue("M1")]
        M1,

        /// <summary>
        /// reciprocal cubic yard
        /// </summary>
        [EnumStringValue("M10")]
        M10,

        /// <summary>
        /// cubic yard per degree Fahrenheit
        /// </summary>
        [EnumStringValue("M11")]
        M11,

        /// <summary>
        /// cubic yard per day
        /// </summary>
        [EnumStringValue("M12")]
        M12,

        /// <summary>
        /// cubic yard per hour
        /// </summary>
        [EnumStringValue("M13")]
        M13,

        /// <summary>
        /// cubic yard per psi
        /// </summary>
        [EnumStringValue("M14")]
        M14,

        /// <summary>
        /// cubic yard per minute
        /// </summary>
        [EnumStringValue("M15")]
        M15,

        /// <summary>
        /// cubic yard per second
        /// </summary>
        [EnumStringValue("M16")]
        M16,

        /// <summary>
        /// kilohertz metre
        /// </summary>
        [EnumStringValue("M17")]
        M17,

        /// <summary>
        /// gigahertz metre
        /// </summary>
        [EnumStringValue("M18")]
        M18,

        /// <summary>
        /// Beaufort
        /// </summary>
        [EnumStringValue("M19")]
        M19,

        /// <summary>
        /// reciprocal megakelvin or megakelvin to the power minus one
        /// </summary>
        [EnumStringValue("M20")]
        M20,

        /// <summary>
        /// reciprocal kilovolt - ampere reciprocal hour
        /// </summary>
        [EnumStringValue("M21")]
        M21,

        /// <summary>
        /// millilitre per square centimetre minute
        /// </summary>
        [EnumStringValue("M22")]
        M22,

        /// <summary>
        /// newton per centimetre
        /// </summary>
        [EnumStringValue("M23")]
        M23,

        /// <summary>
        /// ohm kilometre
        /// </summary>
        [EnumStringValue("M24")]
        M24,

        /// <summary>
        /// percent per degree Celsius
        /// </summary>
        [EnumStringValue("M25")]
        M25,

        /// <summary>
        /// gigaohm per metre
        /// </summary>
        [EnumStringValue("M26")]
        M26,

        /// <summary>
        /// megahertz metre
        /// </summary>
        [EnumStringValue("M27")]
        M27,

        /// <summary>
        /// kilogram per kilogram
        /// </summary>
        [EnumStringValue("M29")]
        M29,

        /// <summary>
        /// reciprocal volt - ampere reciprocal second
        /// </summary>
        [EnumStringValue("M30")]
        M30,

        /// <summary>
        /// kilogram per kilometre
        /// </summary>
        [EnumStringValue("M31")]
        M31,

        /// <summary>
        /// pascal second per litre
        /// </summary>
        [EnumStringValue("M32")]
        M32,

        /// <summary>
        /// millimole per litre
        /// </summary>
        [EnumStringValue("M33")]
        M33,

        /// <summary>
        /// newton metre per square metre
        /// </summary>
        [EnumStringValue("M34")]
        M34,

        /// <summary>
        /// millivolt - ampere
        /// </summary>
        [EnumStringValue("M35")]
        M35,

        /// <summary>
        /// 30-day month
        /// </summary>
        [EnumStringValue("M36")]
        M36,

        /// <summary>
        /// actual/360
        /// </summary>
        [EnumStringValue("M37")]
        M37,

        /// <summary>
        /// kilometre per second squared
        /// </summary>
        [EnumStringValue("M38")]
        M38,

        /// <summary>
        /// centimetre per second squared
        /// </summary>
        [EnumStringValue("M39")]
        M39,

        /// <summary>
        /// monetary value
        /// </summary>
        [EnumStringValue("M4")]
        M4,

        /// <summary>
        /// yard per second squared
        /// </summary>
        [EnumStringValue("M40")]
        M40,

        /// <summary>
        /// millimetre per second squared
        /// </summary>
        [EnumStringValue("M41")]
        M41,

        /// <summary>
        /// mile (statute mile) per second squared
        /// </summary>
        [EnumStringValue("M42")]
        M42,

        /// <summary>
        /// mil
        /// </summary>
        [EnumStringValue("M43")]
        M43,

        /// <summary>
        /// revolution
        /// </summary>
        [EnumStringValue("M44")]
        M44,

        /// <summary>
        /// degree [unit of angle] per second squared
        /// </summary>
        [EnumStringValue("M45")]
        M45,

        /// <summary>
        /// revolution per minute
        /// </summary>
        [EnumStringValue("M46")]
        M46,

        /// <summary>
        /// circular mil
        /// </summary>
        [EnumStringValue("M47")]
        M47,

        /// <summary>
        /// square mile (based on U.S. survey foot)
        /// </summary>
        [EnumStringValue("M48")]
        M48,

        /// <summary>
        /// chain (based on U.S. survey foot)
        /// </summary>
        [EnumStringValue("M49")]
        M49,

        /// <summary>
        /// furlong
        /// </summary>
        [EnumStringValue("M50")]
        M50,

        /// <summary>
        /// foot (U.S. survey)
        /// </summary>
        [EnumStringValue("M51")]
        M51,

        /// <summary>
        /// mile (based on U.S. survey foot)
        /// </summary>
        [EnumStringValue("M52")]
        M52,

        /// <summary>
        /// metre per pascal
        /// </summary>
        [EnumStringValue("M53")]
        M53,

        /// <summary>
        /// metre per radiant
        /// </summary>
        [EnumStringValue("M55")]
        M55,

        /// <summary>
        /// shake
        /// </summary>
        [EnumStringValue("M56")]
        M56,

        /// <summary>
        /// mile per minute
        /// </summary>
        [EnumStringValue("M57")]
        M57,

        /// <summary>
        /// mile per second
        /// </summary>
        [EnumStringValue("M58")]
        M58,

        /// <summary>
        /// metre per second pascal
        /// </summary>
        [EnumStringValue("M59")]
        M59,

        /// <summary>
        /// metre per hour
        /// </summary>
        [EnumStringValue("M60")]
        M60,

        /// <summary>
        /// inch per year
        /// </summary>
        [EnumStringValue("M61")]
        M61,

        /// <summary>
        /// kilometre per second
        /// </summary>
        [EnumStringValue("M62")]
        M62,

        /// <summary>
        /// inch per minute
        /// </summary>
        [EnumStringValue("M63")]
        M63,

        /// <summary>
        /// yard per second
        /// </summary>
        [EnumStringValue("M64")]
        M64,

        /// <summary>
        /// yard per minute
        /// </summary>
        [EnumStringValue("M65")]
        M65,

        /// <summary>
        /// yard per hour
        /// </summary>
        [EnumStringValue("M66")]
        M66,

        /// <summary>
        /// acre-foot (based on U.S. survey foot)
        /// </summary>
        [EnumStringValue("M67")]
        M67,

        /// <summary>
        /// cord (128 ft3)
        /// </summary>
        [EnumStringValue("M68")]
        M68,

        /// <summary>
        /// cubic mile (UK statute)
        /// </summary>
        [EnumStringValue("M69")]
        M69,

        /// <summary>
        /// micro-inch
        /// </summary>
        [EnumStringValue("M7")]
        M7,

        /// <summary>
        /// ton, register
        /// </summary>
        [EnumStringValue("M70")]
        M70,

        /// <summary>
        /// cubic metre per pascal
        /// </summary>
        [EnumStringValue("M71")]
        M71,

        /// <summary>
        /// bel
        /// </summary>
        [EnumStringValue("M72")]
        M72,

        /// <summary>
        /// kilogram per cubic metre pascal
        /// </summary>
        [EnumStringValue("M73")]
        M73,

        /// <summary>
        /// kilogram per pascal
        /// </summary>
        [EnumStringValue("M74")]
        M74,

        /// <summary>
        /// kilopound-force
        /// </summary>
        [EnumStringValue("M75")]
        M75,

        /// <summary>
        /// poundal
        /// </summary>
        [EnumStringValue("M76")]
        M76,

        /// <summary>
        /// kilogram metre per second squared
        /// </summary>
        [EnumStringValue("M77")]
        M77,

        /// <summary>
        /// pond
        /// </summary>
        [EnumStringValue("M78")]
        M78,

        /// <summary>
        /// square foot per hour
        /// </summary>
        [EnumStringValue("M79")]
        M79,

        /// <summary>
        /// stokes per pascal
        /// </summary>
        [EnumStringValue("M80")]
        M80,

        /// <summary>
        /// square centimetre per second
        /// </summary>
        [EnumStringValue("M81")]
        M81,

        /// <summary>
        /// square metre per second pascal
        /// </summary>
        [EnumStringValue("M82")]
        M82,

        /// <summary>
        /// denier
        /// </summary>
        [EnumStringValue("M83")]
        M83,

        /// <summary>
        /// pound per yard
        /// </summary>
        [EnumStringValue("M84")]
        M84,

        /// <summary>
        /// ton, assay
        /// </summary>
        [EnumStringValue("M85")]
        M85,

        /// <summary>
        /// pfund
        /// </summary>
        [EnumStringValue("M86")]
        M86,

        /// <summary>
        /// kilogram per second pascal
        /// </summary>
        [EnumStringValue("M87")]
        M87,

        /// <summary>
        /// tonne per month
        /// </summary>
        [EnumStringValue("M88")]
        M88,

        /// <summary>
        /// tonne per year
        /// </summary>
        [EnumStringValue("M89")]
        M89,

        /// <summary>
        /// million Btu per 1000 cubic foot
        /// </summary>
        [EnumStringValue("M9")]
        M9,

        /// <summary>
        /// kilopound per hour
        /// </summary>
        [EnumStringValue("M90")]
        M90,

        /// <summary>
        /// pound per pound
        /// </summary>
        [EnumStringValue("M91")]
        M91,

        /// <summary>
        /// pound-force foot
        /// </summary>
        [EnumStringValue("M92")]
        M92,

        /// <summary>
        /// newton metre per radian
        /// </summary>
        [EnumStringValue("M93")]
        M93,

        /// <summary>
        /// kilogram metre
        /// </summary>
        [EnumStringValue("M94")]
        M94,

        /// <summary>
        /// poundal foot
        /// </summary>
        [EnumStringValue("M95")]
        M95,

        /// <summary>
        /// poundal inch
        /// </summary>
        [EnumStringValue("M96")]
        M96,

        /// <summary>
        /// dyne metre
        /// </summary>
        [EnumStringValue("M97")]
        M97,

        /// <summary>
        /// kilogram centimetre per second
        /// </summary>
        [EnumStringValue("M98")]
        M98,

        /// <summary>
        /// gram centimetre per second
        /// </summary>
        [EnumStringValue("M99")]
        M99,

        /// <summary>
        /// megalitre
        /// </summary>
        [EnumStringValue("MAL")]
        MAL,

        /// <summary>
        /// megametre
        /// </summary>
        [EnumStringValue("MAM")]
        MAM,

        /// <summary>
        /// megavar
        /// </summary>
        [EnumStringValue("MAR")]
        MAR,

        /// <summary>
        /// thousand standard brick equivalent
        /// </summary>
        [EnumStringValue("MBE")]
        MBE,

        /// <summary>
        /// thousand board foot
        /// </summary>
        [EnumStringValue("MBF")]
        MBF,

        /// <summary>
        /// air dry metric ton
        /// </summary>
        [EnumStringValue("MD")]
        MD,

        /// <summary>
        /// megahertz
        /// </summary>
        [EnumStringValue("MHZ")]
        MHZ,

        /// <summary>
        /// square mile (statute mile)
        /// </summary>
        [EnumStringValue("MIK")]
        MIK,

        /// <summary>
        /// thousand
        /// </summary>
        [EnumStringValue("MIL")]
        MIL,

        /// <summary>
        /// million
        /// </summary>
        [EnumStringValue("MIO")]
        MIO,

        /// <summary>
        /// million international unit
        /// </summary>
        [EnumStringValue("MIU")]
        MIU,

        /// <summary>
        /// milliard
        /// </summary>
        [EnumStringValue("MLD")]
        MLD,

        /// <summary>
        /// kilogram, dry weight
        /// </summary>
        [EnumStringValue("MND")]
        MND,

        /// <summary>
        /// Mega Joule per Normalised cubic Metre
        /// </summary>
        [EnumStringValue("MNJ")]
        MNJ,

        /// <summary>
        /// megapascal
        /// </summary>
        [EnumStringValue("MPA")]
        MPA,

        /// <summary>
        /// Metre Day
        /// </summary>
        [EnumStringValue("MRD")]
        MRD,

        /// <summary>
        /// Metre Month
        /// </summary>
        [EnumStringValue("MRM")]
        MRM,

        /// <summary>
        /// Metre Week
        /// </summary>
        [EnumStringValue("MRW")]
        MRW,

        /// <summary>
        /// metre per second squared
        /// </summary>
        [EnumStringValue("MSK")]
        MSK,

        /// <summary>
        /// metre per second
        /// </summary>
        [EnumStringValue("MTS")]
        MTS,

        /// <summary>
        /// milihertz
        /// </summary>
        [EnumStringValue("MTZ")]
        MTZ,

        /// <summary>
        /// megavolt - ampere
        /// </summary>
        [EnumStringValue("MVA")]
        MVA,

        /// <summary>
        /// pen calorie
        /// </summary>
        [EnumStringValue("N1")]
        N1,

        /// <summary>
        /// pound foot per second
        /// </summary>
        [EnumStringValue("N10")]
        N10,

        /// <summary>
        /// pound inch per second
        /// </summary>
        [EnumStringValue("N11")]
        N11,

        /// <summary>
        /// Pferdestaerke
        /// </summary>
        [EnumStringValue("N12")]
        N12,

        /// <summary>
        /// centimetre of mercury (0 ºC)
        /// </summary>
        [EnumStringValue("N13")]
        N13,

        /// <summary>
        /// centimetre of water (4 ºC)
        /// </summary>
        [EnumStringValue("N14")]
        N14,

        /// <summary>
        /// foot of water (39.2 ºF)
        /// </summary>
        [EnumStringValue("N15")]
        N15,

        /// <summary>
        /// inch of mercury (32 ºF)
        /// </summary>
        [EnumStringValue("N16")]
        N16,

        /// <summary>
        /// inch of mercury (60 ºF)
        /// </summary>
        [EnumStringValue("N17")]
        N17,

        /// <summary>
        /// inch of water (39.2 ºF)
        /// </summary>
        [EnumStringValue("N18")]
        N18,

        /// <summary>
        /// inch of water (60 ºF)
        /// </summary>
        [EnumStringValue("N19")]
        N19,

        /// <summary>
        /// kip per square inch
        /// </summary>
        [EnumStringValue("N20")]
        N20,

        /// <summary>
        /// poundal per square foot
        /// </summary>
        [EnumStringValue("N21")]
        N21,

        /// <summary>
        /// ounce (avoirdupois) per square inch
        /// </summary>
        [EnumStringValue("N22")]
        N22,

        /// <summary>
        /// conventional metre of water
        /// </summary>
        [EnumStringValue("N23")]
        N23,

        /// <summary>
        /// gram per square millimetre
        /// </summary>
        [EnumStringValue("N24")]
        N24,

        /// <summary>
        /// pound per square yard
        /// </summary>
        [EnumStringValue("N25")]
        N25,

        /// <summary>
        /// poundal per square inch
        /// </summary>
        [EnumStringValue("N26")]
        N26,

        /// <summary>
        /// foot to the fourth power
        /// </summary>
        [EnumStringValue("N27")]
        N27,

        /// <summary>
        /// cubic decimetre per kilogram
        /// </summary>
        [EnumStringValue("N28")]
        N28,

        /// <summary>
        /// cubic foot per pound
        /// </summary>
        [EnumStringValue("N29")]
        N29,

        /// <summary>
        /// print point
        /// </summary>
        [EnumStringValue("N3")]
        N3,

        /// <summary>
        /// cubic inch per pound
        /// </summary>
        [EnumStringValue("N30")]
        N30,

        /// <summary>
        /// kilonewton per metre
        /// </summary>
        [EnumStringValue("N31")]
        N31,

        /// <summary>
        /// poundal per inch
        /// </summary>
        [EnumStringValue("N32")]
        N32,

        /// <summary>
        /// pound-force per yard
        /// </summary>
        [EnumStringValue("N33")]
        N33,

        /// <summary>
        /// poundal second per square foot
        /// </summary>
        [EnumStringValue("N34")]
        N34,

        /// <summary>
        /// poise per pascal
        /// </summary>
        [EnumStringValue("N35")]
        N35,

        /// <summary>
        /// newton second per square metre
        /// </summary>
        [EnumStringValue("N36")]
        N36,

        /// <summary>
        /// kilogram per metre second
        /// </summary>
        [EnumStringValue("N37")]
        N37,

        /// <summary>
        /// kilogram per metre minute
        /// </summary>
        [EnumStringValue("N38")]
        N38,

        /// <summary>
        /// kilogram per metre day
        /// </summary>
        [EnumStringValue("N39")]
        N39,

        /// <summary>
        /// kilogram per metre hour
        /// </summary>
        [EnumStringValue("N40")]
        N40,

        /// <summary>
        /// gram per centimetre second
        /// </summary>
        [EnumStringValue("N41")]
        N41,

        /// <summary>
        /// poundal second per square inch
        /// </summary>
        [EnumStringValue("N42")]
        N42,

        /// <summary>
        /// pound per foot minute
        /// </summary>
        [EnumStringValue("N43")]
        N43,

        /// <summary>
        /// pound per foot day
        /// </summary>
        [EnumStringValue("N44")]
        N44,

        /// <summary>
        /// cubic metre per second pascal
        /// </summary>
        [EnumStringValue("N45")]
        N45,

        /// <summary>
        /// foot poundal
        /// </summary>
        [EnumStringValue("N46")]
        N46,

        /// <summary>
        /// inch poundal
        /// </summary>
        [EnumStringValue("N47")]
        N47,

        /// <summary>
        /// watt per square centimetre
        /// </summary>
        [EnumStringValue("N48")]
        N48,

        /// <summary>
        /// watt per square inch
        /// </summary>
        [EnumStringValue("N49")]
        N49,

        /// <summary>
        /// British thermal unit (international table) per square foot hour
        /// </summary>
        [EnumStringValue("N50")]
        N50,

        /// <summary>
        /// British thermal unit (thermochemical) per square foot hour
        /// </summary>
        [EnumStringValue("N51")]
        N51,

        /// <summary>
        /// British thermal unit (thermochemical) per square foot minute
        /// </summary>
        [EnumStringValue("N52")]
        N52,

        /// <summary>
        /// British thermal unit (international table) per square foot second
        /// </summary>
        [EnumStringValue("N53")]
        N53,

        /// <summary>
        /// British thermal unit (thermochemical) per square foot second
        /// </summary>
        [EnumStringValue("N54")]
        N54,

        /// <summary>
        /// British thermal unit (international table) per square inch second
        /// </summary>
        [EnumStringValue("N55")]
        N55,

        /// <summary>
        /// calorie (thermochemical) per square centimetre minute
        /// </summary>
        [EnumStringValue("N56")]
        N56,

        /// <summary>
        /// calorie (thermochemical) per square centimetre second
        /// </summary>
        [EnumStringValue("N57")]
        N57,

        /// <summary>
        /// British thermal unit (international table) per cubic foot
        /// </summary>
        [EnumStringValue("N58")]
        N58,

        /// <summary>
        /// British thermal unit (thermochemical) per cubic foot
        /// </summary>
        [EnumStringValue("N59")]
        N59,

        /// <summary>
        /// British thermal unit (international table) per degree Fahrenheit
        /// </summary>
        [EnumStringValue("N60")]
        N60,

        /// <summary>
        /// British thermal unit (thermochemical) per degree Fahrenheit
        /// </summary>
        [EnumStringValue("N61")]
        N61,

        /// <summary>
        /// British thermal unit (international table) per degree Rankine
        /// </summary>
        [EnumStringValue("N62")]
        N62,

        /// <summary>
        /// British thermal unit (thermochemical) per degree Rankine
        /// </summary>
        [EnumStringValue("N63")]
        N63,

        /// <summary>
        /// British thermal unit (thermochemical) per pound degree Rankine
        /// </summary>
        [EnumStringValue("N64")]
        N64,

        /// <summary>
        /// kilocalorie (international table) per gram kelvin
        /// </summary>
        [EnumStringValue("N65")]
        N65,

        /// <summary>
        /// British thermal unit (39 ºF)
        /// </summary>
        [EnumStringValue("N66")]
        N66,

        /// <summary>
        /// British thermal unit (59 ºF)
        /// </summary>
        [EnumStringValue("N67")]
        N67,

        /// <summary>
        /// British thermal unit (60 ºF)
        /// </summary>
        [EnumStringValue("N68")]
        N68,

        /// <summary>
        /// calorie (20 ºC)
        /// </summary>
        [EnumStringValue("N69")]
        N69,

        /// <summary>
        /// quad (1015 BtuIT)
        /// </summary>
        [EnumStringValue("N70")]
        N70,

        /// <summary>
        /// therm (EC)
        /// </summary>
        [EnumStringValue("N71")]
        N71,

        /// <summary>
        /// therm (U.S.)
        /// </summary>
        [EnumStringValue("N72")]
        N72,

        /// <summary>
        /// British thermal unit (thermochemical) per pound
        /// </summary>
        [EnumStringValue("N73")]
        N73,

        /// <summary>
        /// British thermal unit (international table) per hour square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("N74")]
        N74,

        /// <summary>
        /// British thermal unit (thermochemical) per hour square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("N75")]
        N75,

        /// <summary>
        /// British thermal unit (international table) per second square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("N76")]
        N76,

        /// <summary>
        /// British thermal unit (thermochemical) per second square foot degree Fahrenheit
        /// </summary>
        [EnumStringValue("N77")]
        N77,

        /// <summary>
        /// kilowatt per square metre kelvin
        /// </summary>
        [EnumStringValue("N78")]
        N78,

        /// <summary>
        /// kelvin per pascal
        /// </summary>
        [EnumStringValue("N79")]
        N79,

        /// <summary>
        /// watt per metre degree Celsius
        /// </summary>
        [EnumStringValue("N80")]
        N80,

        /// <summary>
        /// kilowatt per metre kelvin
        /// </summary>
        [EnumStringValue("N81")]
        N81,

        /// <summary>
        /// kilowatt per metre degree Celsius
        /// </summary>
        [EnumStringValue("N82")]
        N82,

        /// <summary>
        /// metre per degree Celcius metre
        /// </summary>
        [EnumStringValue("N83")]
        N83,

        /// <summary>
        /// degree Fahrenheit hour per British thermal unit (international table)
        /// </summary>
        [EnumStringValue("N84")]
        N84,

        /// <summary>
        /// degree Fahrenheit hour per British thermal unit (thermochemical)
        /// </summary>
        [EnumStringValue("N85")]
        N85,

        /// <summary>
        /// degree Fahrenheit second per British thermal unit (international table)
        /// </summary>
        [EnumStringValue("N86")]
        N86,

        /// <summary>
        /// degree Fahrenheit second per British thermal unit (thermochemical)
        /// </summary>
        [EnumStringValue("N87")]
        N87,

        /// <summary>
        /// degree Fahrenheit hour square foot per British thermal unit (international table) inch
        /// </summary>
        [EnumStringValue("N88")]
        N88,

        /// <summary>
        /// degree Fahrenheit hour square foot per British thermal unit (thermochemical) inch
        /// </summary>
        [EnumStringValue("N89")]
        N89,

        /// <summary>
        /// kilofarad
        /// </summary>
        [EnumStringValue("N90")]
        N90,

        /// <summary>
        /// reciprocal joule
        /// </summary>
        [EnumStringValue("N91")]
        N91,

        /// <summary>
        /// picosiemens
        /// </summary>
        [EnumStringValue("N92")]
        N92,

        /// <summary>
        /// ampere per pascal
        /// </summary>
        [EnumStringValue("N93")]
        N93,

        /// <summary>
        /// franklin
        /// </summary>
        [EnumStringValue("N94")]
        N94,

        /// <summary>
        /// ampere minute
        /// </summary>
        [EnumStringValue("N95")]
        N95,

        /// <summary>
        /// biot
        /// </summary>
        [EnumStringValue("N96")]
        N96,

        /// <summary>
        /// gilbert
        /// </summary>
        [EnumStringValue("N97")]
        N97,

        /// <summary>
        /// volt per pascal
        /// </summary>
        [EnumStringValue("N98")]
        N98,

        /// <summary>
        /// picovolt
        /// </summary>
        [EnumStringValue("N99")]
        N99,

        /// <summary>
        /// milligram per kilogram
        /// </summary>
        [EnumStringValue("NA")]
        NA,

        /// <summary>
        /// number of cells
        /// </summary>
        [EnumStringValue("NCL")]
        NCL,

        /// <summary>
        /// newton
        /// </summary>
        [EnumStringValue("NEW")]
        NEW,

        /// <summary>
        /// message
        /// </summary>
        [EnumStringValue("NF")]
        NF,

        /// <summary>
        /// nil
        /// </summary>
        [EnumStringValue("NIL")]
        NIL,

        /// <summary>
        /// number of international units
        /// </summary>
        [EnumStringValue("NIU")]
        NIU,

        /// <summary>
        /// load
        /// </summary>
        [EnumStringValue("NL")]
        NL,

        /// <summary>
        /// Normalised cubic metre
        /// </summary>
        [EnumStringValue("NM3")]
        NM3,

        /// <summary>
        /// nautical mile
        /// </summary>
        [EnumStringValue("NMI")]
        NMI,

        /// <summary>
        /// number of parts
        /// </summary>
        [EnumStringValue("NPT")]
        NPT,

        /// <summary>
        /// net ton
        /// </summary>
        [EnumStringValue("NT")]
        NT,

        /// <summary>
        /// Nephelometric turbidity unit
        /// </summary>
        [EnumStringValue("NTU")]
        NTU,

        /// <summary>
        /// newton metre
        /// </summary>
        [EnumStringValue("NU")]
        NU,

        /// <summary>
        /// part per thousand
        /// </summary>
        [EnumStringValue("NX")]
        NX,

        /// <summary>
        /// panel
        /// </summary>
        [EnumStringValue("OA")]
        OA,

        /// <summary>
        /// ozone depletion equivalent
        /// </summary>
        [EnumStringValue("ODE")]
        ODE,

        /// <summary>
        /// ODS Grams
        /// </summary>
        [EnumStringValue("ODG")]
        ODG,

        /// <summary>
        /// ODS Kilograms
        /// </summary>
        [EnumStringValue("ODK")]
        ODK,

        /// <summary>
        /// ODS Milligrams
        /// </summary>
        [EnumStringValue("ODM")]
        ODM,

        /// <summary>
        /// ohm
        /// </summary>
        [EnumStringValue("OHM")]
        OHM,

        /// <summary>
        /// ounce per square yard
        /// </summary>
        [EnumStringValue("ON")]
        ON,

        /// <summary>
        /// ounce (avoirdupois)
        /// </summary>
        [EnumStringValue("ONZ")]
        ONZ,

        /// <summary>
        /// oscillations per minute
        /// </summary>
        [EnumStringValue("OPM")]
        OPM,

        /// <summary>
        /// overtime hour
        /// </summary>
        [EnumStringValue("OT")]
        OT,

        /// <summary>
        /// fluid ounce (US)
        /// </summary>
        [EnumStringValue("OZA")]
        OZA,

        /// <summary>
        /// fluid ounce (UK)
        /// </summary>
        [EnumStringValue("OZI")]
        OZI,

        /// <summary>
        /// coulomb per metre
        /// </summary>
        [EnumStringValue("P10")]
        P10,

        /// <summary>
        /// kiloweber
        /// </summary>
        [EnumStringValue("P11")]
        P11,

        /// <summary>
        /// gamma
        /// </summary>
        [EnumStringValue("P12")]
        P12,

        /// <summary>
        /// kilotesla
        /// </summary>
        [EnumStringValue("P13")]
        P13,

        /// <summary>
        /// joule per second
        /// </summary>
        [EnumStringValue("P14")]
        P14,

        /// <summary>
        /// joule per minute
        /// </summary>
        [EnumStringValue("P15")]
        P15,

        /// <summary>
        /// joule per hour
        /// </summary>
        [EnumStringValue("P16")]
        P16,

        /// <summary>
        /// joule per day
        /// </summary>
        [EnumStringValue("P17")]
        P17,

        /// <summary>
        /// kilojoule per second
        /// </summary>
        [EnumStringValue("P18")]
        P18,

        /// <summary>
        /// kilojoule per minute
        /// </summary>
        [EnumStringValue("P19")]
        P19,

        /// <summary>
        /// pound per foot
        /// </summary>
        [EnumStringValue("P2")]
        P2,

        /// <summary>
        /// kilojoule per hour
        /// </summary>
        [EnumStringValue("P20")]
        P20,

        /// <summary>
        /// kilojoule per day
        /// </summary>
        [EnumStringValue("P21")]
        P21,

        /// <summary>
        /// nanoohm
        /// </summary>
        [EnumStringValue("P22")]
        P22,

        /// <summary>
        /// ohm circular-mil per foot
        /// </summary>
        [EnumStringValue("P23")]
        P23,

        /// <summary>
        /// kilohenry
        /// </summary>
        [EnumStringValue("P24")]
        P24,

        /// <summary>
        /// lumen per square foot
        /// </summary>
        [EnumStringValue("P25")]
        P25,

        /// <summary>
        /// phot
        /// </summary>
        [EnumStringValue("P26")]
        P26,

        /// <summary>
        /// footcandle
        /// </summary>
        [EnumStringValue("P27")]
        P27,

        /// <summary>
        /// candela per square inch
        /// </summary>
        [EnumStringValue("P28")]
        P28,

        /// <summary>
        /// footlambert
        /// </summary>
        [EnumStringValue("P29")]
        P29,

        /// <summary>
        /// lambert
        /// </summary>
        [EnumStringValue("P30")]
        P30,

        /// <summary>
        /// stilb
        /// </summary>
        [EnumStringValue("P31")]
        P31,

        /// <summary>
        /// candela per square foot
        /// </summary>
        [EnumStringValue("P32")]
        P32,

        /// <summary>
        /// kilocandela
        /// </summary>
        [EnumStringValue("P33")]
        P33,

        /// <summary>
        /// millicandela
        /// </summary>
        [EnumStringValue("P34")]
        P34,

        /// <summary>
        /// Hefner-Kerze
        /// </summary>
        [EnumStringValue("P35")]
        P35,

        /// <summary>
        /// international candle
        /// </summary>
        [EnumStringValue("P36")]
        P36,

        /// <summary>
        /// British thermal unit (international table) per square foot
        /// </summary>
        [EnumStringValue("P37")]
        P37,

        /// <summary>
        /// British thermal unit (thermochemical) per square foot
        /// </summary>
        [EnumStringValue("P38")]
        P38,

        /// <summary>
        /// calorie (thermochemical) per square centimetre
        /// </summary>
        [EnumStringValue("P39")]
        P39,

        /// <summary>
        /// langley
        /// </summary>
        [EnumStringValue("P40")]
        P40,

        /// <summary>
        /// decade (logarithmic)
        /// </summary>
        [EnumStringValue("P41")]
        P41,

        /// <summary>
        /// pascal squared second
        /// </summary>
        [EnumStringValue("P42")]
        P42,

        /// <summary>
        /// bel per metre
        /// </summary>
        [EnumStringValue("P43")]
        P43,

        /// <summary>
        /// pound mole
        /// </summary>
        [EnumStringValue("P44")]
        P44,

        /// <summary>
        /// pound mole per second
        /// </summary>
        [EnumStringValue("P45")]
        P45,

        /// <summary>
        /// pound mole per minute
        /// </summary>
        [EnumStringValue("P46")]
        P46,

        /// <summary>
        /// kilomole per kilogram
        /// </summary>
        [EnumStringValue("P47")]
        P47,

        /// <summary>
        /// pound mole per pound
        /// </summary>
        [EnumStringValue("P48")]
        P48,

        /// <summary>
        /// newton square metre per ampere
        /// </summary>
        [EnumStringValue("P49")]
        P49,

        /// <summary>
        /// five pack
        /// </summary>
        [EnumStringValue("P5")]
        P5,

        /// <summary>
        /// weber metre
        /// </summary>
        [EnumStringValue("P50")]
        P50,

        /// <summary>
        /// mol per kilogram pascal
        /// </summary>
        [EnumStringValue("P51")]
        P51,

        /// <summary>
        /// mol per cubic metre pascal
        /// </summary>
        [EnumStringValue("P52")]
        P52,

        /// <summary>
        /// unit pole
        /// </summary>
        [EnumStringValue("P53")]
        P53,

        /// <summary>
        /// milligray per second
        /// </summary>
        [EnumStringValue("P54")]
        P54,

        /// <summary>
        /// microgray per second
        /// </summary>
        [EnumStringValue("P55")]
        P55,

        /// <summary>
        /// nanogray per second
        /// </summary>
        [EnumStringValue("P56")]
        P56,

        /// <summary>
        /// gray per minute
        /// </summary>
        [EnumStringValue("P57")]
        P57,

        /// <summary>
        /// milligray per minute
        /// </summary>
        [EnumStringValue("P58")]
        P58,

        /// <summary>
        /// microgray per minute
        /// </summary>
        [EnumStringValue("P59")]
        P59,

        /// <summary>
        /// nanogray per minute
        /// </summary>
        [EnumStringValue("P60")]
        P60,

        /// <summary>
        /// gray per hour
        /// </summary>
        [EnumStringValue("P61")]
        P61,

        /// <summary>
        /// milligray per hour
        /// </summary>
        [EnumStringValue("P62")]
        P62,

        /// <summary>
        /// microgray per hour
        /// </summary>
        [EnumStringValue("P63")]
        P63,

        /// <summary>
        /// nanogray per hour
        /// </summary>
        [EnumStringValue("P64")]
        P64,

        /// <summary>
        /// sievert per second
        /// </summary>
        [EnumStringValue("P65")]
        P65,

        /// <summary>
        /// millisievert per second
        /// </summary>
        [EnumStringValue("P66")]
        P66,

        /// <summary>
        /// microsievert per second
        /// </summary>
        [EnumStringValue("P67")]
        P67,

        /// <summary>
        /// nanosievert per second
        /// </summary>
        [EnumStringValue("P68")]
        P68,

        /// <summary>
        /// rem per second
        /// </summary>
        [EnumStringValue("P69")]
        P69,

        /// <summary>
        /// sievert per hour
        /// </summary>
        [EnumStringValue("P70")]
        P70,

        /// <summary>
        /// millisievert per hour
        /// </summary>
        [EnumStringValue("P71")]
        P71,

        /// <summary>
        /// microsievert per hour
        /// </summary>
        [EnumStringValue("P72")]
        P72,

        /// <summary>
        /// nanosievert per hour
        /// </summary>
        [EnumStringValue("P73")]
        P73,

        /// <summary>
        /// sievert per minute
        /// </summary>
        [EnumStringValue("P74")]
        P74,

        /// <summary>
        /// millisievert per minute
        /// </summary>
        [EnumStringValue("P75")]
        P75,

        /// <summary>
        /// microsievert per minute
        /// </summary>
        [EnumStringValue("P76")]
        P76,

        /// <summary>
        /// nanosievert per minute
        /// </summary>
        [EnumStringValue("P77")]
        P77,

        /// <summary>
        /// reciprocal square inch
        /// </summary>
        [EnumStringValue("P78")]
        P78,

        /// <summary>
        /// pascal square metre per kilogram
        /// </summary>
        [EnumStringValue("P79")]
        P79,

        /// <summary>
        /// millipascal per metre
        /// </summary>
        [EnumStringValue("P80")]
        P80,

        /// <summary>
        /// kilopascal per metre
        /// </summary>
        [EnumStringValue("P81")]
        P81,

        /// <summary>
        /// hectopascal per metre
        /// </summary>
        [EnumStringValue("P82")]
        P82,

        /// <summary>
        /// standard atmosphere per metre
        /// </summary>
        [EnumStringValue("P83")]
        P83,

        /// <summary>
        /// technical atmosphere per metre
        /// </summary>
        [EnumStringValue("P84")]
        P84,

        /// <summary>
        /// torr per metre
        /// </summary>
        [EnumStringValue("P85")]
        P85,

        /// <summary>
        /// psi per inch
        /// </summary>
        [EnumStringValue("P86")]
        P86,

        /// <summary>
        /// cubic metre per second square metre
        /// </summary>
        [EnumStringValue("P87")]
        P87,

        /// <summary>
        /// rhe
        /// </summary>
        [EnumStringValue("P88")]
        P88,

        /// <summary>
        /// pound-force foot per inch
        /// </summary>
        [EnumStringValue("P89")]
        P89,

        /// <summary>
        /// pound-force inch per inch
        /// </summary>
        [EnumStringValue("P90")]
        P90,

        /// <summary>
        /// perm (0 ºC)
        /// </summary>
        [EnumStringValue("P91")]
        P91,

        /// <summary>
        /// perm (23 ºC)
        /// </summary>
        [EnumStringValue("P92")]
        P92,

        /// <summary>
        /// byte per second
        /// </summary>
        [EnumStringValue("P93")]
        P93,

        /// <summary>
        /// kilobyte per second
        /// </summary>
        [EnumStringValue("P94")]
        P94,

        /// <summary>
        /// megabyte per second
        /// </summary>
        [EnumStringValue("P95")]
        P95,

        /// <summary>
        /// reciprocal volt
        /// </summary>
        [EnumStringValue("P96")]
        P96,

        /// <summary>
        /// reciprocal radian
        /// </summary>
        [EnumStringValue("P97")]
        P97,

        /// <summary>
        /// pascal to the power sum of stoichiometric numbers
        /// </summary>
        [EnumStringValue("P98")]
        P98,

        /// <summary>
        /// mole per cubiv metre to the power sum of stoichiometric numbers
        /// </summary>
        [EnumStringValue("P99")]
        P99,

        /// <summary>
        /// pascal
        /// </summary>
        [EnumStringValue("PAL")]
        PAL,

        /// <summary>
        /// pad
        /// </summary>
        [EnumStringValue("PD")]
        PD,

        /// <summary>
        /// proof litre
        /// </summary>
        [EnumStringValue("PFL")]
        PFL,

        /// <summary>
        /// proof gallon
        /// </summary>
        [EnumStringValue("PGL")]
        PGL,

        /// <summary>
        /// pitch
        /// </summary>
        [EnumStringValue("PI")]
        PI,

        /// <summary>
        /// degree Plato
        /// </summary>
        [EnumStringValue("PLA")]
        PLA,

        /// <summary>
        /// pound per inch of length
        /// </summary>
        [EnumStringValue("PO")]
        PO,

        /// <summary>
        /// page per inch
        /// </summary>
        [EnumStringValue("PQ")]
        PQ,

        /// <summary>
        /// pound-force per square inch
        /// </summary>
        [EnumStringValue("PS")]
        PS,

        /// <summary>
        /// dry pint (US)
        /// </summary>
        [EnumStringValue("PTD")]
        PTD,

        /// <summary>
        /// pint (UK)
        /// </summary>
        [EnumStringValue("PTI")]
        PTI,

        /// <summary>
        /// liquid pint (US)
        /// </summary>
        [EnumStringValue("PTL")]
        PTL,

        /// <summary>
        /// joule per tesla
        /// </summary>
        [EnumStringValue("Q10")]
        Q10,

        /// <summary>
        /// erlang
        /// </summary>
        [EnumStringValue("Q11")]
        Q11,

        /// <summary>
        /// octet
        /// </summary>
        [EnumStringValue("Q12")]
        Q12,

        /// <summary>
        /// octet per second
        /// </summary>
        [EnumStringValue("Q13")]
        Q13,

        /// <summary>
        /// shannon
        /// </summary>
        [EnumStringValue("Q14")]
        Q14,

        /// <summary>
        /// hartley
        /// </summary>
        [EnumStringValue("Q15")]
        Q15,

        /// <summary>
        /// natural unit of information
        /// </summary>
        [EnumStringValue("Q16")]
        Q16,

        /// <summary>
        /// shannon per second
        /// </summary>
        [EnumStringValue("Q17")]
        Q17,

        /// <summary>
        /// hartley per second
        /// </summary>
        [EnumStringValue("Q18")]
        Q18,

        /// <summary>
        /// natural unit of information per second
        /// </summary>
        [EnumStringValue("Q19")]
        Q19,

        /// <summary>
        /// second per kilogramm
        /// </summary>
        [EnumStringValue("Q20")]
        Q20,

        /// <summary>
        /// watt square metre
        /// </summary>
        [EnumStringValue("Q21")]
        Q21,

        /// <summary>
        /// second per radian cubic metre
        /// </summary>
        [EnumStringValue("Q22")]
        Q22,

        /// <summary>
        /// weber to the power minus one
        /// </summary>
        [EnumStringValue("Q23")]
        Q23,

        /// <summary>
        /// reciprocal inch
        /// </summary>
        [EnumStringValue("Q24")]
        Q24,

        /// <summary>
        /// dioptre
        /// </summary>
        [EnumStringValue("Q25")]
        Q25,

        /// <summary>
        /// one per one
        /// </summary>
        [EnumStringValue("Q26")]
        Q26,

        /// <summary>
        /// newton metre per metre
        /// </summary>
        [EnumStringValue("Q27")]
        Q27,

        /// <summary>
        /// kilogram per square metre pascal second
        /// </summary>
        [EnumStringValue("Q28")]
        Q28,

        /// <summary>
        /// microgram per hectogram
        /// </summary>
        [EnumStringValue("Q29")]
        Q29,

        /// <summary>
        /// meal
        /// </summary>
        [EnumStringValue("Q3")]
        Q3,

        /// <summary>
        /// pH (potential of Hydrogen)
        /// </summary>
        [EnumStringValue("Q30")]
        Q30,

        /// <summary>
        /// kilojoule per gram
        /// </summary>
        [EnumStringValue("Q31")]
        Q31,

        /// <summary>
        /// femtolitre
        /// </summary>
        [EnumStringValue("Q32")]
        Q32,

        /// <summary>
        /// picolitre
        /// </summary>
        [EnumStringValue("Q33")]
        Q33,

        /// <summary>
        /// nanolitre
        /// </summary>
        [EnumStringValue("Q34")]
        Q34,

        /// <summary>
        /// megawatts per minute
        /// </summary>
        [EnumStringValue("Q35")]
        Q35,

        /// <summary>
        /// square metre per cubic metre
        /// </summary>
        [EnumStringValue("Q36")]
        Q36,

        /// <summary>
        /// Standard cubic metre per day
        /// </summary>
        [EnumStringValue("Q37")]
        Q37,

        /// <summary>
        /// Standard cubic metre per hour
        /// </summary>
        [EnumStringValue("Q38")]
        Q38,

        /// <summary>
        /// Normalized cubic metre per day
        /// </summary>
        [EnumStringValue("Q39")]
        Q39,

        /// <summary>
        /// Normalized cubic metre per hour
        /// </summary>
        [EnumStringValue("Q40")]
        Q40,

        /// <summary>
        /// Joule per normalised cubic metre
        /// </summary>
        [EnumStringValue("Q41")]
        Q41,

        /// <summary>
        /// Joule per standard cubic metre
        /// </summary>
        [EnumStringValue("Q42")]
        Q42,

        /// <summary>
        /// page - facsimile
        /// </summary>
        [EnumStringValue("QA")]
        QA,

        /// <summary>
        /// quire
        /// </summary>
        [EnumStringValue("QR")]
        QR,

        /// <summary>
        /// dry quart (US)
        /// </summary>
        [EnumStringValue("QTD")]
        QTD,

        /// <summary>
        /// quart (UK)
        /// </summary>
        [EnumStringValue("QTI")]
        QTI,

        /// <summary>
        /// liquid quart (US)
        /// </summary>
        [EnumStringValue("QTL")]
        QTL,

        /// <summary>
        /// quarter (UK)
        /// </summary>
        [EnumStringValue("QTR")]
        QTR,

        /// <summary>
        /// pica
        /// </summary>
        [EnumStringValue("R1")]
        R1,

        /// <summary>
        /// thousand cubic metre
        /// </summary>
        [EnumStringValue("R9")]
        R9,

        /// <summary>
        /// running or operating hour
        /// </summary>
        [EnumStringValue("RH")]
        RH,

        /// <summary>
        /// room
        /// </summary>
        [EnumStringValue("ROM")]
        ROM,

        /// <summary>
        /// pound per ream
        /// </summary>
        [EnumStringValue("RP")]
        RP,

        /// <summary>
        /// revolutions per minute
        /// </summary>
        [EnumStringValue("RPM")]
        RPM,

        /// <summary>
        /// revolutions per second
        /// </summary>
        [EnumStringValue("RPS")]
        RPS,

        /// <summary>
        /// revenue ton mile
        /// </summary>
        [EnumStringValue("RT")]
        RT,

        /// <summary>
        /// square foot per second
        /// </summary>
        [EnumStringValue("S3")]
        S3,

        /// <summary>
        /// square metre per second
        /// </summary>
        [EnumStringValue("S4")]
        S4,

        /// <summary>
        /// score
        /// </summary>
        [EnumStringValue("SCO")]
        SCO,

        /// <summary>
        /// scruple
        /// </summary>
        [EnumStringValue("SCR")]
        SCR,

        /// <summary>
        /// segment
        /// </summary>
        [EnumStringValue("SG")]
        SG,

        /// <summary>
        /// siemens
        /// </summary>
        [EnumStringValue("SIE")]
        SIE,

        /// <summary>
        /// Standard cubic metre
        /// </summary>
        [EnumStringValue("SM3")]
        SM3,

        /// <summary>
        /// mile (statute mile)
        /// </summary>
        [EnumStringValue("SMI")]
        SMI,

        /// <summary>
        /// square
        /// </summary>
        [EnumStringValue("SQ")]
        SQ,

        /// <summary>
        /// square, roofing
        /// </summary>
        [EnumStringValue("SQR")]
        SQR,

        /// <summary>
        /// strip
        /// </summary>
        [EnumStringValue("SR")]
        SR,

        /// <summary>
        /// stick
        /// </summary>
        [EnumStringValue("STC")]
        STC,

        /// <summary>
        /// stone (UK)
        /// </summary>
        [EnumStringValue("STI")]
        STI,

        /// <summary>
        /// stick, cigarette
        /// </summary>
        [EnumStringValue("STK")]
        STK,

        /// <summary>
        /// standard litre
        /// </summary>
        [EnumStringValue("STL")]
        STL,

        /// <summary>
        /// ton (US) or short ton (UK/US)
        /// </summary>
        [EnumStringValue("STN")]
        STN,

        /// <summary>
        /// straw
        /// </summary>
        [EnumStringValue("STW")]
        STW,

        /// <summary>
        /// skein
        /// </summary>
        [EnumStringValue("SW")]
        SW,

        /// <summary>
        /// shipment
        /// </summary>
        [EnumStringValue("SX")]
        SX,

        /// <summary>
        /// syringe
        /// </summary>
        [EnumStringValue("SYR")]
        SYR,

        /// <summary>
        /// telecommunication line in service
        /// </summary>
        [EnumStringValue("T0")]
        T0,

        /// <summary>
        /// kiloampere hour (thousand ampere hour)
        /// </summary>
        [EnumStringValue("TAH")]
        TAH,

        /// <summary>
        /// total acid number
        /// </summary>
        [EnumStringValue("TAN")]
        TAN,

        /// <summary>
        /// thousand square inch
        /// </summary>
        [EnumStringValue("TI")]
        TI,

        /// <summary>
        /// metric ton, including container
        /// </summary>
        [EnumStringValue("TIC")]
        TIC,

        /// <summary>
        /// metric ton, including inner packaging
        /// </summary>
        [EnumStringValue("TIP")]
        TIP,

        /// <summary>
        /// tonne kilometre
        /// </summary>
        [EnumStringValue("TKM")]
        TKM,

        /// <summary>
        /// kilogram of imported meat, less offal
        /// </summary>
        [EnumStringValue("TMS")]
        TMS,

        /// <summary>
        /// teeth per inch
        /// </summary>
        [EnumStringValue("TPI")]
        TPI,

        /// <summary>
        /// ten pair
        /// </summary>
        [EnumStringValue("TPR")]
        TPR,

        /// <summary>
        /// thousand cubic metre per day
        /// </summary>
        [EnumStringValue("TQD")]
        TQD,

        /// <summary>
        /// trillion (EUR)
        /// </summary>
        [EnumStringValue("TRL")]
        TRL,

        /// <summary>
        /// ten set
        /// </summary>
        [EnumStringValue("TST")]
        TST,

        /// <summary>
        /// ten thousand sticks
        /// </summary>
        [EnumStringValue("TTS")]
        TTS,

        /// <summary>
        /// treatment
        /// </summary>
        [EnumStringValue("U1")]
        U1,

        /// <summary>
        /// tablet
        /// </summary>
        [EnumStringValue("U2")]
        U2,

        /// <summary>
        /// telecommunication line in service average
        /// </summary>
        [EnumStringValue("UB")]
        UB,

        /// <summary>
        /// telecommunication port
        /// </summary>
        [EnumStringValue("UC")]
        UC,

        /// <summary>
        /// volt - ampere per kilogram
        /// </summary>
        [EnumStringValue("VA")]
        VA,

        /// <summary>
        /// volt
        /// </summary>
        [EnumStringValue("VLT")]
        VLT,

        /// <summary>
        /// percent volume
        /// </summary>
        [EnumStringValue("VP")]
        VP,

        /// <summary>
        /// wet kilo
        /// </summary>
        [EnumStringValue("W2")]
        W2,

        /// <summary>
        /// watt per kilogram
        /// </summary>
        [EnumStringValue("WA")]
        WA,

        /// <summary>
        /// wet pound
        /// </summary>
        [EnumStringValue("WB")]
        WB,

        /// <summary>
        /// cord
        /// </summary>
        [EnumStringValue("WCD")]
        WCD,

        /// <summary>
        /// wet ton
        /// </summary>
        [EnumStringValue("WE")]
        WE,

        /// <summary>
        /// weber
        /// </summary>
        [EnumStringValue("WEB")]
        WEB,

        /// <summary>
        /// wine gallon
        /// </summary>
        [EnumStringValue("WG")]
        WG,

        /// <summary>
        /// watt hour
        /// </summary>
        [EnumStringValue("WHR")]
        WHR,

        /// <summary>
        /// working month
        /// </summary>
        [EnumStringValue("WM")]
        WM,

        /// <summary>
        /// standard
        /// </summary>
        [EnumStringValue("WSD")]
        WSD,

        /// <summary>
        /// watt
        /// </summary>
        [EnumStringValue("WTT")]
        WTT,

        /// <summary>
        /// Gunter's chain
        /// </summary>
        [EnumStringValue("X1")]
        X1,

        /// <summary>
        /// square yard
        /// </summary>
        [EnumStringValue("YDK")]
        YDK,

        /// <summary>
        /// cubic yard
        /// </summary>
        [EnumStringValue("YDQ")]
        YDQ,

        /// <summary>
        /// yard
        /// </summary>
        [EnumStringValue("YRD")]
        YRD,

        /// <summary>
        /// hanging container
        /// </summary>
        [EnumStringValue("Z11")]
        Z11,

        /// <summary>
        /// Drum, steel
        /// </summary>
        [EnumStringValue("X1A")]
        X1A,

        /// <summary>
        /// Drum, aluminium
        /// </summary>
        [EnumStringValue("X1B")]
        X1B,

        /// <summary>
        /// Drum, plywood
        /// </summary>
        [EnumStringValue("X1D")]
        X1D,

        /// <summary>
        /// Container, flexible
        /// </summary>
        [EnumStringValue("X1F")]
        X1F,

        /// <summary>
        /// Drum, fibre
        /// </summary>
        [EnumStringValue("X1G")]
        X1G,

        /// <summary>
        /// Drum, wooden
        /// </summary>
        [EnumStringValue("X1W")]
        X1W,

        /// <summary>
        /// Barrel, wooden
        /// </summary>
        [EnumStringValue("X2C")]
        X2C,

        /// <summary>
        /// Jerrican, steel
        /// </summary>
        [EnumStringValue("X3A")]
        X3A,

        /// <summary>
        /// Jerrican, plastic
        /// </summary>
        [EnumStringValue("X3H")]
        X3H,

        /// <summary>
        /// Bag, super bulk
        /// </summary>
        [EnumStringValue("X43")]
        X43,

        /// <summary>
        /// Bag, polybag
        /// </summary>
        [EnumStringValue("X44")]
        X44,

        /// <summary>
        /// Box, steel
        /// </summary>
        [EnumStringValue("X4A")]
        X4A,

        /// <summary>
        /// Box, aluminium
        /// </summary>
        [EnumStringValue("X4B")]
        X4B,

        /// <summary>
        /// Box, natural wood
        /// </summary>
        [EnumStringValue("X4C")]
        X4C,

        /// <summary>
        /// Box, plywood
        /// </summary>
        [EnumStringValue("X4D")]
        X4D,

        /// <summary>
        /// Box, reconstituted wood
        /// </summary>
        [EnumStringValue("X4F")]
        X4F,

        /// <summary>
        /// Box, fibreboard
        /// </summary>
        [EnumStringValue("X4G")]
        X4G,

        /// <summary>
        /// Box, plastic
        /// </summary>
        [EnumStringValue("X4H")]
        X4H,

        /// <summary>
        /// Bag, woven plastic
        /// </summary>
        [EnumStringValue("X5H")]
        X5H,

        /// <summary>
        /// Bag, textile
        /// </summary>
        [EnumStringValue("X5L")]
        X5L,

        /// <summary>
        /// Bag, paper
        /// </summary>
        [EnumStringValue("X5M")]
        X5M,

        /// <summary>
        /// Composite packaging, plastic receptacle
        /// </summary>
        [EnumStringValue("X6H")]
        X6H,

        /// <summary>
        /// Composite packaging, glass receptacle
        /// </summary>
        [EnumStringValue("X6P")]
        X6P,

        /// <summary>
        /// Case, car
        /// </summary>
        [EnumStringValue("X7A")]
        X7A,

        /// <summary>
        /// Case, wooden
        /// </summary>
        [EnumStringValue("X7B")]
        X7B,

        /// <summary>
        /// Crate, wooden
        /// </summary>
        [EnumStringValue("X8B")]
        X8B,

        /// <summary>
        /// Bundle, wooden
        /// </summary>
        [EnumStringValue("X8C")]
        X8C,

        /// <summary>
        /// Intermediate bulk container, rigid plastic
        /// </summary>
        [EnumStringValue("XAA")]
        XAA,

        /// <summary>
        /// Receptacle, fibre
        /// </summary>
        [EnumStringValue("XAB")]
        XAB,

        /// <summary>
        /// Receptacle, paper
        /// </summary>
        [EnumStringValue("XAC")]
        XAC,

        /// <summary>
        /// Receptacle, wooden
        /// </summary>
        [EnumStringValue("XAD")]
        XAD,

        /// <summary>
        /// Aerosol
        /// </summary>
        [EnumStringValue("XAE")]
        XAE,

        /// <summary>
        /// Pallet, modular, collars 80cms * 60cms
        /// </summary>
        [EnumStringValue("XAF")]
        XAF,

        /// <summary>
        /// Pallet, shrinkwrapped
        /// </summary>
        [EnumStringValue("XAG")]
        XAG,

        /// <summary>
        /// Pallet, 100cms * 110cms
        /// </summary>
        [EnumStringValue("XAH")]
        XAH,

        /// <summary>
        /// Clamshell
        /// </summary>
        [EnumStringValue("XAI")]
        XAI,

        /// <summary>
        /// Cone
        /// </summary>
        [EnumStringValue("XAJ")]
        XAJ,

        /// <summary>
        /// Ball
        /// </summary>
        [EnumStringValue("XAL")]
        XAL,

        /// <summary>
        /// Atomizer
        /// </summary>
        [EnumStringValue("XAT")]
        XAT,

        /// <summary>
        /// Capsule
        /// </summary>
        [EnumStringValue("XAV")]
        XAV,

        /// <summary>
        /// Belt
        /// </summary>
        [EnumStringValue("XB4")]
        XB4,

        /// <summary>
        /// Bobbin
        /// </summary>
        [EnumStringValue("XBB")]
        XBB,

        /// <summary>
        /// Bunch
        /// </summary>
        [EnumStringValue("XBH")]
        XBH,

        /// <summary>
        /// Bin
        /// </summary>
        [EnumStringValue("XBI")]
        XBI,

        /// <summary>
        /// Bale, compressed
        /// </summary>
        [EnumStringValue("XBL")]
        XBL,

        /// <summary>
        /// Basin
        /// </summary>
        [EnumStringValue("XBM")]
        XBM,

        /// <summary>
        /// Bale, non-compressed
        /// </summary>
        [EnumStringValue("XBN")]
        XBN,

        /// <summary>
        /// Balloon, protected
        /// </summary>
        [EnumStringValue("XBP")]
        XBP,

        /// <summary>
        /// Bottle, protected cylindrical
        /// </summary>
        [EnumStringValue("XBQ")]
        XBQ,

        /// <summary>
        /// Bar
        /// </summary>
        [EnumStringValue("XBR")]
        XBR,

        /// <summary>
        /// Bottle, non-protected, bulbous
        /// </summary>
        [EnumStringValue("XBS")]
        XBS,

        /// <summary>
        /// Bolt
        /// </summary>
        [EnumStringValue("XBT")]
        XBT,

        /// <summary>
        /// Butt
        /// </summary>
        [EnumStringValue("XBU")]
        XBU,

        /// <summary>
        /// Bottle, protected bulbous
        /// </summary>
        [EnumStringValue("XBV")]
        XBV,

        /// <summary>
        /// Box, for liquids
        /// </summary>
        [EnumStringValue("XBW")]
        XBW,

        /// <summary>
        /// Board, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XBY")]
        XBY,

        /// <summary>
        /// Bars, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XBZ")]
        XBZ,

        /// <summary>
        /// Crate, beer
        /// </summary>
        [EnumStringValue("XCB")]
        XCB,

        /// <summary>
        /// Churn
        /// </summary>
        [EnumStringValue("XCC")]
        XCC,

        /// <summary>
        /// Can, with handle and spout
        /// </summary>
        [EnumStringValue("XCD")]
        XCD,

        /// <summary>
        /// Creel
        /// </summary>
        [EnumStringValue("XCE")]
        XCE,

        /// <summary>
        /// Coffer
        /// </summary>
        [EnumStringValue("XCF")]
        XCF,

        /// <summary>
        /// Cage
        /// </summary>
        [EnumStringValue("XCG")]
        XCG,

        /// <summary>
        /// Coffin
        /// </summary>
        [EnumStringValue("XCJ")]
        XCJ,

        /// <summary>
        /// Card
        /// </summary>
        [EnumStringValue("XCM")]
        XCM,

        /// <summary>
        /// Carboy, non-protected
        /// </summary>
        [EnumStringValue("XCO")]
        XCO,

        /// <summary>
        /// Carboy, protected
        /// </summary>
        [EnumStringValue("XCP")]
        XCP,

        /// <summary>
        /// Cover
        /// </summary>
        [EnumStringValue("XCV")]
        XCV,

        /// <summary>
        /// Canvas
        /// </summary>
        [EnumStringValue("XCZ")]
        XCZ,

        /// <summary>
        /// Crate, multiple layer, plastic
        /// </summary>
        [EnumStringValue("XDA")]
        XDA,

        /// <summary>
        /// Crate, multiple layer, wooden
        /// </summary>
        [EnumStringValue("XDB")]
        XDB,

        /// <summary>
        /// Cage, Commonwealth Handling Equipment Pool  (CHEP)
        /// </summary>
        [EnumStringValue("XDG")]
        XDG,

        /// <summary>
        /// Box, Commonwealth Handling Equipment Pool (CHEP), Eurobox
        /// </summary>
        [EnumStringValue("XDH")]
        XDH,

        /// <summary>
        /// Drum, iron
        /// </summary>
        [EnumStringValue("XDI")]
        XDI,

        /// <summary>
        /// Demijohn, non-protected
        /// </summary>
        [EnumStringValue("XDJ")]
        XDJ,

        /// <summary>
        /// Crate, bulk, cardboard
        /// </summary>
        [EnumStringValue("XDK")]
        XDK,

        /// <summary>
        /// Crate, bulk, plastic
        /// </summary>
        [EnumStringValue("XDL")]
        XDL,

        /// <summary>
        /// Crate, bulk, wooden
        /// </summary>
        [EnumStringValue("XDM")]
        XDM,

        /// <summary>
        /// Dispenser
        /// </summary>
        [EnumStringValue("XDN")]
        XDN,

        /// <summary>
        /// Demijohn, protected
        /// </summary>
        [EnumStringValue("XDP")]
        XDP,

        /// <summary>
        /// Tray, one layer no cover, plastic
        /// </summary>
        [EnumStringValue("XDS")]
        XDS,

        /// <summary>
        /// Tray, one layer no cover, wooden
        /// </summary>
        [EnumStringValue("XDT")]
        XDT,

        /// <summary>
        /// Tray, one layer no cover, polystyrene
        /// </summary>
        [EnumStringValue("XDU")]
        XDU,

        /// <summary>
        /// Tray, one layer no cover, cardboard
        /// </summary>
        [EnumStringValue("XDV")]
        XDV,

        /// <summary>
        /// Tray, two layers no cover, plastic tray
        /// </summary>
        [EnumStringValue("XDW")]
        XDW,

        /// <summary>
        /// Tray, two layers no cover, wooden
        /// </summary>
        [EnumStringValue("XDX")]
        XDX,

        /// <summary>
        /// Tray, two layers no cover, cardboard
        /// </summary>
        [EnumStringValue("XDY")]
        XDY,

        /// <summary>
        /// Bag, plastic
        /// </summary>
        [EnumStringValue("XEC")]
        XEC,

        /// <summary>
        /// Case, with pallet base
        /// </summary>
        [EnumStringValue("XED")]
        XED,

        /// <summary>
        /// Case, with pallet base, wooden
        /// </summary>
        [EnumStringValue("XEE")]
        XEE,

        /// <summary>
        /// Case, with pallet base, cardboard
        /// </summary>
        [EnumStringValue("XEF")]
        XEF,

        /// <summary>
        /// Case, with pallet base, plastic
        /// </summary>
        [EnumStringValue("XEG")]
        XEG,

        /// <summary>
        /// Case, with pallet base, metal
        /// </summary>
        [EnumStringValue("XEH")]
        XEH,

        /// <summary>
        /// Case, isothermic
        /// </summary>
        [EnumStringValue("XEI")]
        XEI,

        /// <summary>
        /// Flexibag
        /// </summary>
        [EnumStringValue("XFB")]
        XFB,

        /// <summary>
        /// Crate, fruit
        /// </summary>
        [EnumStringValue("XFC")]
        XFC,

        /// <summary>
        /// Crate, framed
        /// </summary>
        [EnumStringValue("XFD")]
        XFD,

        /// <summary>
        /// Flexitank
        /// </summary>
        [EnumStringValue("XFE")]
        XFE,

        /// <summary>
        /// Firkin
        /// </summary>
        [EnumStringValue("XFI")]
        XFI,

        /// <summary>
        /// Footlocker
        /// </summary>
        [EnumStringValue("XFO")]
        XFO,

        /// <summary>
        /// Filmpack
        /// </summary>
        [EnumStringValue("XFP")]
        XFP,

        /// <summary>
        /// Frame
        /// </summary>
        [EnumStringValue("XFR")]
        XFR,

        /// <summary>
        /// Foodtainer
        /// </summary>
        [EnumStringValue("XFT")]
        XFT,

        /// <summary>
        /// Cart, flatbed
        /// </summary>
        [EnumStringValue("XFW")]
        XFW,

        /// <summary>
        /// Bag, flexible container
        /// </summary>
        [EnumStringValue("XFX")]
        XFX,

        /// <summary>
        /// Bottle, gas
        /// </summary>
        [EnumStringValue("XGB")]
        XGB,

        /// <summary>
        /// Girder
        /// </summary>
        [EnumStringValue("XGI")]
        XGI,

        /// <summary>
        /// Container, gallon
        /// </summary>
        [EnumStringValue("XGL")]
        XGL,

        /// <summary>
        /// Tray, containing horizontally stacked flat items
        /// </summary>
        [EnumStringValue("XGU")]
        XGU,

        /// <summary>
        /// Bag, gunny
        /// </summary>
        [EnumStringValue("XGY")]
        XGY,

        /// <summary>
        /// Girders, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XGZ")]
        XGZ,

        /// <summary>
        /// Basket, with handle, plastic
        /// </summary>
        [EnumStringValue("XHA")]
        XHA,

        /// <summary>
        /// Basket, with handle, wooden
        /// </summary>
        [EnumStringValue("XHB")]
        XHB,

        /// <summary>
        /// Basket, with handle, cardboard
        /// </summary>
        [EnumStringValue("XHC")]
        XHC,

        /// <summary>
        /// Hogshead
        /// </summary>
        [EnumStringValue("XHG")]
        XHG,

        /// <summary>
        /// Hanger
        /// </summary>
        [EnumStringValue("XHN")]
        XHN,

        /// <summary>
        /// Hamper
        /// </summary>
        [EnumStringValue("XHR")]
        XHR,

        /// <summary>
        /// Package, display, wooden
        /// </summary>
        [EnumStringValue("XIA")]
        XIA,

        /// <summary>
        /// Package, display, cardboard
        /// </summary>
        [EnumStringValue("XIB")]
        XIB,

        /// <summary>
        /// Package, display, plastic
        /// </summary>
        [EnumStringValue("XIC")]
        XIC,

        /// <summary>
        /// Package, display, metal
        /// </summary>
        [EnumStringValue("XID")]
        XID,

        /// <summary>
        /// Package, show
        /// </summary>
        [EnumStringValue("XIE")]
        XIE,

        /// <summary>
        /// Package, flow
        /// </summary>
        [EnumStringValue("XIF")]
        XIF,

        /// <summary>
        /// Package, paper wrapped
        /// </summary>
        [EnumStringValue("XIG")]
        XIG,

        /// <summary>
        /// Drum, plastic
        /// </summary>
        [EnumStringValue("XIH")]
        XIH,

        /// <summary>
        /// Package, cardboard, with bottle grip-holes
        /// </summary>
        [EnumStringValue("XIK")]
        XIK,

        /// <summary>
        /// Tray, rigid, lidded stackable (CEN TS 14482:2002)
        /// </summary>
        [EnumStringValue("XIL")]
        XIL,

        /// <summary>
        /// Ingot
        /// </summary>
        [EnumStringValue("XIN")]
        XIN,

        /// <summary>
        /// Ingots, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XIZ")]
        XIZ,

        /// <summary>
        /// Bag, jumbo
        /// </summary>
        [EnumStringValue("XJB")]
        XJB,

        /// <summary>
        /// Jerrican, rectangular
        /// </summary>
        [EnumStringValue("XJC")]
        XJC,

        /// <summary>
        /// Jug
        /// </summary>
        [EnumStringValue("XJG")]
        XJG,

        /// <summary>
        /// Jutebag
        /// </summary>
        [EnumStringValue("XJT")]
        XJT,

        /// <summary>
        /// Jerrican, cylindrical
        /// </summary>
        [EnumStringValue("XJY")]
        XJY,

        /// <summary>
        /// Kit
        /// </summary>
        [EnumStringValue("XKI")]
        XKI,

        /// <summary>
        /// Luggage
        /// </summary>
        [EnumStringValue("XLE")]
        XLE,

        /// <summary>
        /// Log
        /// </summary>
        [EnumStringValue("XLG")]
        XLG,

        /// <summary>
        /// Lot
        /// </summary>
        [EnumStringValue("XLT")]
        XLT,

        /// <summary>
        /// Lug
        /// </summary>
        [EnumStringValue("XLU")]
        XLU,

        /// <summary>
        /// Liftvan
        /// </summary>
        [EnumStringValue("XLV")]
        XLV,

        /// <summary>
        /// Logs, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XLZ")]
        XLZ,

        /// <summary>
        /// Crate, metal
        /// </summary>
        [EnumStringValue("XMA")]
        XMA,

        /// <summary>
        /// Bag, multiply
        /// </summary>
        [EnumStringValue("XMB")]
        XMB,

        /// <summary>
        /// Crate, milk
        /// </summary>
        [EnumStringValue("XMC")]
        XMC,

        /// <summary>
        /// Container, metal
        /// </summary>
        [EnumStringValue("XME")]
        XME,

        /// <summary>
        /// Receptacle, metal
        /// </summary>
        [EnumStringValue("XMR")]
        XMR,

        /// <summary>
        /// Receptacle, plastic wrapped
        /// </summary>
        [EnumStringValue("XMW")]
        XMW,

        /// <summary>
        /// Matchbox
        /// </summary>
        [EnumStringValue("XMX")]
        XMX,

        /// <summary>
        /// Not available
        /// </summary>
        [EnumStringValue("XNA")]
        XNA,

        /// <summary>
        /// Unpacked or unpackaged, single unit
        /// </summary>
        [EnumStringValue("XNF")]
        XNF,

        /// <summary>
        /// Unpacked or unpackaged, multiple units
        /// </summary>
        [EnumStringValue("XNG")]
        XNG,

        /// <summary>
        /// Nest
        /// </summary>
        [EnumStringValue("XNS")]
        XNS,

        /// <summary>
        /// Net
        /// </summary>
        [EnumStringValue("XNT")]
        XNT,

        /// <summary>
        /// Net, tube, plastic
        /// </summary>
        [EnumStringValue("XNU")]
        XNU,

        /// <summary>
        /// Net, tube, textile
        /// </summary>
        [EnumStringValue("XNV")]
        XNV,

        /// <summary>
        /// Two sided cage on wheels with fixing strap
        /// </summary>
        [EnumStringValue("XO1")]
        XO1,

        /// <summary>
        /// Trolley
        /// </summary>
        [EnumStringValue("XO2")]
        XO2,

        /// <summary>
        /// Oneway pallet ISO 0 - 1/2 EURO Pallet
        /// </summary>
        [EnumStringValue("XO3")]
        XO3,

        /// <summary>
        /// Oneway pallet ISO 1 - 1/1 EURO Pallet
        /// </summary>
        [EnumStringValue("XO4")]
        XO4,

        /// <summary>
        /// Oneway pallet ISO 2 - 2/1 EURO Pallet
        /// </summary>
        [EnumStringValue("XO5")]
        XO5,

        /// <summary>
        /// Pallet with exceptional dimensions
        /// </summary>
        [EnumStringValue("XO6")]
        XO6,

        /// <summary>
        /// Wooden pallet  40 cm x 80 cm
        /// </summary>
        [EnumStringValue("XO7")]
        XO7,

        /// <summary>
        /// Plastic pallet SRS 60 cm x 80 cm
        /// </summary>
        [EnumStringValue("XO8")]
        XO8,

        /// <summary>
        /// Plastic pallet SRS 80 cm x 120 cm
        /// </summary>
        [EnumStringValue("XO9")]
        XO9,

        /// <summary>
        /// Pallet, CHEP 40 cm x 60 cm
        /// </summary>
        [EnumStringValue("XOA")]
        XOA,

        /// <summary>
        /// Pallet, CHEP 80 cm x 120 cm
        /// </summary>
        [EnumStringValue("XOB")]
        XOB,

        /// <summary>
        /// Pallet, CHEP 100 cm x 120 cm
        /// </summary>
        [EnumStringValue("XOC")]
        XOC,

        /// <summary>
        /// Pallet, AS 4068-1993
        /// </summary>
        [EnumStringValue("XOD")]
        XOD,

        /// <summary>
        /// Pallet, ISO T11
        /// </summary>
        [EnumStringValue("XOE")]
        XOE,

        /// <summary>
        /// Platform, unspecified weight or dimension
        /// </summary>
        [EnumStringValue("XOF")]
        XOF,

        /// <summary>
        /// Pallet ISO 0 - 1/2 EURO Pallet
        /// </summary>
        [EnumStringValue("XOG")]
        XOG,

        /// <summary>
        /// Pallet ISO 1 - 1/1 EURO Pallet
        /// </summary>
        [EnumStringValue("XOH")]
        XOH,

        /// <summary>
        /// Pallet ISO 2 – 2/1 EURO Pallet
        /// </summary>
        [EnumStringValue("XOI")]
        XOI,

        /// <summary>
        /// 1/4 EURO Pallet
        /// </summary>
        [EnumStringValue("XOJ")]
        XOJ,

        /// <summary>
        /// 1/8 EURO Pallet
        /// </summary>
        [EnumStringValue("XOL")]
        XOL,

        /// <summary>
        /// Synthetic pallet ISO 1
        /// </summary>
        [EnumStringValue("XOM")]
        XOM,

        /// <summary>
        /// Synthetic pallet ISO 2
        /// </summary>
        [EnumStringValue("XON")]
        XON,

        /// <summary>
        /// Wholesaler pallet
        /// </summary>
        [EnumStringValue("XOP")]
        XOP,

        /// <summary>
        /// Pallet 80 X 100 cm
        /// </summary>
        [EnumStringValue("XOQ")]
        XOQ,

        /// <summary>
        /// Pallet 60 X 100 cm
        /// </summary>
        [EnumStringValue("XOR")]
        XOR,

        /// <summary>
        /// Oneway pallet
        /// </summary>
        [EnumStringValue("XOS")]
        XOS,

        /// <summary>
        /// Octabin
        /// </summary>
        [EnumStringValue("XOT")]
        XOT,

        /// <summary>
        /// Returnable pallet
        /// </summary>
        [EnumStringValue("XOV")]
        XOV,

        /// <summary>
        /// Large bag, pallet sized
        /// </summary>
        [EnumStringValue("XOW")]
        XOW,

        /// <summary>
        /// A wheeled pallet with raised rim (81 x 67 x 135)
        /// </summary>
        [EnumStringValue("XOX")]
        XOX,

        /// <summary>
        /// A Wheeled pallet with raised rim (81 x 72 x 135)
        /// </summary>
        [EnumStringValue("XOY")]
        XOY,

        /// <summary>
        /// Wheeled pallet with raised rim ( 81 x 60 x 16)
        /// </summary>
        [EnumStringValue("XOZ")]
        XOZ,

        /// <summary>
        /// CHEP pallet 60 cm x 80 cm
        /// </summary>
        [EnumStringValue("XP1")]
        XP1,

        /// <summary>
        /// Pan
        /// </summary>
        [EnumStringValue("XP2")]
        XP2,

        /// <summary>
        /// LPR pallet 60 cm x 80 cm
        /// </summary>
        [EnumStringValue("XP3")]
        XP3,

        /// <summary>
        /// LPR pallet 80 cm x 120 cm
        /// </summary>
        [EnumStringValue("XP4")]
        XP4,

        /// <summary>
        /// Pallet, box Combined open-ended box and pallet
        /// </summary>
        [EnumStringValue("XPB")]
        XPB,

        /// <summary>
        /// Parcel
        /// </summary>
        [EnumStringValue("XPC")]
        XPC,

        /// <summary>
        /// Pallet, modular, collars 80cms * 100cms
        /// </summary>
        [EnumStringValue("XPD")]
        XPD,

        /// <summary>
        /// Pallet, modular, collars 80cms * 120cms
        /// </summary>
        [EnumStringValue("XPE")]
        XPE,

        /// <summary>
        /// Pen
        /// </summary>
        [EnumStringValue("XPF")]
        XPF,

        /// <summary>
        /// Plate
        /// </summary>
        [EnumStringValue("XPG")]
        XPG,

        /// <summary>
        /// Pitcher
        /// </summary>
        [EnumStringValue("XPH")]
        XPH,

        /// <summary>
        /// Pipe
        /// </summary>
        [EnumStringValue("XPI")]
        XPI,

        /// <summary>
        /// Punnet
        /// </summary>
        [EnumStringValue("XPJ")]
        XPJ,

        /// <summary>
        /// Plank
        /// </summary>
        [EnumStringValue("XPN")]
        XPN,

        /// <summary>
        /// Receptacle, plastic
        /// </summary>
        [EnumStringValue("XPR")]
        XPR,

        /// <summary>
        /// Pipes, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XPV")]
        XPV,

        /// <summary>
        /// Plates, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XPY")]
        XPY,

        /// <summary>
        /// Planks, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XPZ")]
        XPZ,

        /// <summary>
        /// Drum, steel, non-removable head
        /// </summary>
        [EnumStringValue("XQA")]
        XQA,

        /// <summary>
        /// Drum, steel, removable head
        /// </summary>
        [EnumStringValue("XQB")]
        XQB,

        /// <summary>
        /// Drum, aluminium, non-removable head
        /// </summary>
        [EnumStringValue("XQC")]
        XQC,

        /// <summary>
        /// Drum, aluminium, removable head
        /// </summary>
        [EnumStringValue("XQD")]
        XQD,

        /// <summary>
        /// Drum, plastic, non-removable head
        /// </summary>
        [EnumStringValue("XQF")]
        XQF,

        /// <summary>
        /// Drum, plastic, removable head
        /// </summary>
        [EnumStringValue("XQG")]
        XQG,

        /// <summary>
        /// Barrel, wooden, bung type
        /// </summary>
        [EnumStringValue("XQH")]
        XQH,

        /// <summary>
        /// Barrel, wooden, removable head
        /// </summary>
        [EnumStringValue("XQJ")]
        XQJ,

        /// <summary>
        /// Jerrican, steel, non-removable head
        /// </summary>
        [EnumStringValue("XQK")]
        XQK,

        /// <summary>
        /// Jerrican, steel, removable head
        /// </summary>
        [EnumStringValue("XQL")]
        XQL,

        /// <summary>
        /// Jerrican, plastic, non-removable head
        /// </summary>
        [EnumStringValue("XQM")]
        XQM,

        /// <summary>
        /// Jerrican, plastic, removable head
        /// </summary>
        [EnumStringValue("XQN")]
        XQN,

        /// <summary>
        /// Box, wooden, natural wood, ordinary
        /// </summary>
        [EnumStringValue("XQP")]
        XQP,

        /// <summary>
        /// Box, wooden, natural wood, with sift proof walls
        /// </summary>
        [EnumStringValue("XQQ")]
        XQQ,

        /// <summary>
        /// Box, plastic, expanded
        /// </summary>
        [EnumStringValue("XQR")]
        XQR,

        /// <summary>
        /// Box, plastic, solid
        /// </summary>
        [EnumStringValue("XQS")]
        XQS,

        /// <summary>
        /// Ring
        /// </summary>
        [EnumStringValue("XRG")]
        XRG,

        /// <summary>
        /// Rack, clothing hanger
        /// </summary>
        [EnumStringValue("XRJ")]
        XRJ,

        /// <summary>
        /// Rack
        /// </summary>
        [EnumStringValue("XRK")]
        XRK,

        /// <summary>
        /// Rednet
        /// </summary>
        [EnumStringValue("XRT")]
        XRT,

        /// <summary>
        /// Rods, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XRZ")]
        XRZ,

        /// <summary>
        /// Slab
        /// </summary>
        [EnumStringValue("XSB")]
        XSB,

        /// <summary>
        /// Crate, shallow
        /// </summary>
        [EnumStringValue("XSC")]
        XSC,

        /// <summary>
        /// Spindle
        /// </summary>
        [EnumStringValue("XSD")]
        XSD,

        /// <summary>
        /// Sea-chest
        /// </summary>
        [EnumStringValue("XSE")]
        XSE,

        /// <summary>
        /// Skid
        /// </summary>
        [EnumStringValue("XSI")]
        XSI,

        /// <summary>
        /// Case, skeleton
        /// </summary>
        [EnumStringValue("XSK")]
        XSK,

        /// <summary>
        /// Slipsheet
        /// </summary>
        [EnumStringValue("XSL")]
        XSL,

        /// <summary>
        /// Sheetmetal
        /// </summary>
        [EnumStringValue("XSM")]
        XSM,

        /// <summary>
        /// Sheet, plastic wrapping
        /// </summary>
        [EnumStringValue("XSP")]
        XSP,

        /// <summary>
        /// Case, steel
        /// </summary>
        [EnumStringValue("XSS")]
        XSS,

        /// <summary>
        /// Suitcase
        /// </summary>
        [EnumStringValue("XSU")]
        XSU,

        /// <summary>
        /// Envelope, steel
        /// </summary>
        [EnumStringValue("XSV")]
        XSV,

        /// <summary>
        /// Shrinkwrapped
        /// </summary>
        [EnumStringValue("XSW")]
        XSW,

        /// <summary>
        /// Set
        /// </summary>
        [EnumStringValue("XSX")]
        XSX,

        /// <summary>
        /// Sleeve
        /// </summary>
        [EnumStringValue("XSY")]
        XSY,

        /// <summary>
        /// Sheets, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XSZ")]
        XSZ,

        /// <summary>
        /// Tablet
        /// </summary>
        [EnumStringValue("XT1")]
        XT1,

        /// <summary>
        /// Tub
        /// </summary>
        [EnumStringValue("XTB")]
        XTB,

        /// <summary>
        /// Tea-chest
        /// </summary>
        [EnumStringValue("XTC")]
        XTC,

        /// <summary>
        /// Tube, collapsible
        /// </summary>
        [EnumStringValue("XTD")]
        XTD,

        /// <summary>
        /// Tyre
        /// </summary>
        [EnumStringValue("XTE")]
        XTE,

        /// <summary>
        /// Tank container, generic
        /// </summary>
        [EnumStringValue("XTG")]
        XTG,

        /// <summary>
        /// Tierce
        /// </summary>
        [EnumStringValue("XTI")]
        XTI,

        /// <summary>
        /// Tank, rectangular
        /// </summary>
        [EnumStringValue("XTK")]
        XTK,

        /// <summary>
        /// Tub, with lid
        /// </summary>
        [EnumStringValue("XTL")]
        XTL,

        /// <summary>
        /// Tun
        /// </summary>
        [EnumStringValue("XTO")]
        XTO,

        /// <summary>
        /// Trunk
        /// </summary>
        [EnumStringValue("XTR")]
        XTR,

        /// <summary>
        /// Truss
        /// </summary>
        [EnumStringValue("XTS")]
        XTS,

        /// <summary>
        /// Bag, tote
        /// </summary>
        [EnumStringValue("XTT")]
        XTT,

        /// <summary>
        /// Tube, with nozzle
        /// </summary>
        [EnumStringValue("XTV")]
        XTV,

        /// <summary>
        /// Pallet, triwall
        /// </summary>
        [EnumStringValue("XTW")]
        XTW,

        /// <summary>
        /// Tank, cylindrical
        /// </summary>
        [EnumStringValue("XTY")]
        XTY,

        /// <summary>
        /// Tubes, in bundle/bunch/truss
        /// </summary>
        [EnumStringValue("XTZ")]
        XTZ,

        /// <summary>
        /// Uncaged
        /// </summary>
        [EnumStringValue("XUC")]
        XUC,

        /// <summary>
        /// Bulk, gas (at 1031 mbar and 15°C)
        /// </summary>
        [EnumStringValue("XVG")]
        XVG,

        /// <summary>
        /// Vanpack
        /// </summary>
        [EnumStringValue("XVK")]
        XVK,

        /// <summary>
        /// Bulk, liquid
        /// </summary>
        [EnumStringValue("XVL")]
        XVL,

        /// <summary>
        /// Vehicle
        /// </summary>
        [EnumStringValue("XVN")]
        XVN,

        /// <summary>
        /// Bulk, solid, large particles (“nodules”)
        /// </summary>
        [EnumStringValue("XVO")]
        XVO,

        /// <summary>
        /// Vacuum-packed
        /// </summary>
        [EnumStringValue("XVP")]
        XVP,

        /// <summary>
        /// Bulk, liquefied gas (at abnormal temperature/pressure)
        /// </summary>
        [EnumStringValue("XVQ")]
        XVQ,

        /// <summary>
        /// Bulk, solid, granular particles (“grains”)
        /// </summary>
        [EnumStringValue("XVR")]
        XVR,

        /// <summary>
        /// Bulk, scrap metal
        /// </summary>
        [EnumStringValue("XVS")]
        XVS,

        /// <summary>
        /// Bulk, solid, fine particles (“powders”)
        /// </summary>
        [EnumStringValue("XVY")]
        XVY,

        /// <summary>
        /// Intermediate bulk container
        /// </summary>
        [EnumStringValue("XWA")]
        XWA,

        /// <summary>
        /// Wickerbottle
        /// </summary>
        [EnumStringValue("XWB")]
        XWB,

        /// <summary>
        /// Intermediate bulk container, steel
        /// </summary>
        [EnumStringValue("XWC")]
        XWC,

        /// <summary>
        /// Intermediate bulk container, aluminium
        /// </summary>
        [EnumStringValue("XWD")]
        XWD,

        /// <summary>
        /// Intermediate bulk container, metal
        /// </summary>
        [EnumStringValue("XWF")]
        XWF,

        /// <summary>
        /// Intermediate bulk container, steel, pressurised &gt; 10 kpa
        /// </summary>
        [EnumStringValue("XWG")]
        XWG,

        /// <summary>
        /// Intermediate bulk container, aluminium, pressurised &gt; 10 kpa
        /// </summary>
        [EnumStringValue("XWH")]
        XWH,

        /// <summary>
        /// Intermediate bulk container, metal, pressure 10 kpa
        /// </summary>
        [EnumStringValue("XWJ")]
        XWJ,

        /// <summary>
        /// Intermediate bulk container, steel, liquid
        /// </summary>
        [EnumStringValue("XWK")]
        XWK,

        /// <summary>
        /// Intermediate bulk container, aluminium, liquid
        /// </summary>
        [EnumStringValue("XWL")]
        XWL,

        /// <summary>
        /// Intermediate bulk container, metal, liquid
        /// </summary>
        [EnumStringValue("XWM")]
        XWM,

        /// <summary>
        /// Intermediate bulk container, woven plastic, without coat/liner
        /// </summary>
        [EnumStringValue("XWN")]
        XWN,

        /// <summary>
        /// Intermediate bulk container, woven plastic, coated
        /// </summary>
        [EnumStringValue("XWP")]
        XWP,

        /// <summary>
        /// Intermediate bulk container, woven plastic, with liner
        /// </summary>
        [EnumStringValue("XWQ")]
        XWQ,

        /// <summary>
        /// Intermediate bulk container, woven plastic, coated and liner
        /// </summary>
        [EnumStringValue("XWR")]
        XWR,

        /// <summary>
        /// Intermediate bulk container, plastic film
        /// </summary>
        [EnumStringValue("XWS")]
        XWS,

        /// <summary>
        /// Intermediate bulk container, textile with out coat/liner
        /// </summary>
        [EnumStringValue("XWT")]
        XWT,

        /// <summary>
        /// Intermediate bulk container, natural wood, with inner liner
        /// </summary>
        [EnumStringValue("XWU")]
        XWU,

        /// <summary>
        /// Intermediate bulk container, textile, coated
        /// </summary>
        [EnumStringValue("XWV")]
        XWV,

        /// <summary>
        /// Intermediate bulk container, textile, with liner
        /// </summary>
        [EnumStringValue("XWW")]
        XWW,

        /// <summary>
        /// Intermediate bulk container, textile, coated and liner
        /// </summary>
        [EnumStringValue("XWX")]
        XWX,

        /// <summary>
        /// Intermediate bulk container, plywood, with inner liner
        /// </summary>
        [EnumStringValue("XWY")]
        XWY,

        /// <summary>
        /// Intermediate bulk container, reconstituted wood, with inner liner
        /// </summary>
        [EnumStringValue("XWZ")]
        XWZ,

        /// <summary>
        /// Bag, woven plastic, without inner coat/liner
        /// </summary>
        [EnumStringValue("XXA")]
        XXA,

        /// <summary>
        /// Bag, woven plastic, sift proof
        /// </summary>
        [EnumStringValue("XXB")]
        XXB,

        /// <summary>
        /// Bag, woven plastic, water resistant
        /// </summary>
        [EnumStringValue("XXC")]
        XXC,

        /// <summary>
        /// Bag, textile, without inner coat/liner
        /// </summary>
        [EnumStringValue("XXF")]
        XXF,

        /// <summary>
        /// Bag, textile, sift proof
        /// </summary>
        [EnumStringValue("XXG")]
        XXG,

        /// <summary>
        /// Bag, textile, water resistant
        /// </summary>
        [EnumStringValue("XXH")]
        XXH,

        /// <summary>
        /// Bag, paper, multi-wall
        /// </summary>
        [EnumStringValue("XXJ")]
        XXJ,

        /// <summary>
        /// Bag, paper, multi-wall, water resistant
        /// </summary>
        [EnumStringValue("XXK")]
        XXK,

        /// <summary>
        /// Composite packaging, plastic receptacle in steel drum
        /// </summary>
        [EnumStringValue("XYA")]
        XYA,

        /// <summary>
        /// Composite packaging, plastic receptacle in steel crate box
        /// </summary>
        [EnumStringValue("XYB")]
        XYB,

        /// <summary>
        /// Composite packaging, plastic receptacle in aluminium drum
        /// </summary>
        [EnumStringValue("XYC")]
        XYC,

        /// <summary>
        /// Composite packaging, plastic receptacle in aluminium crate
        /// </summary>
        [EnumStringValue("XYD")]
        XYD,

        /// <summary>
        /// Composite packaging, plastic receptacle in wooden box
        /// </summary>
        [EnumStringValue("XYF")]
        XYF,

        /// <summary>
        /// Composite packaging, plastic receptacle in plywood drum
        /// </summary>
        [EnumStringValue("XYG")]
        XYG,

        /// <summary>
        /// Composite packaging, plastic receptacle in plywood box
        /// </summary>
        [EnumStringValue("XYH")]
        XYH,

        /// <summary>
        /// Composite packaging, plastic receptacle in fibre drum
        /// </summary>
        [EnumStringValue("XYJ")]
        XYJ,

        /// <summary>
        /// Composite packaging, plastic receptacle in fibreboard box
        /// </summary>
        [EnumStringValue("XYK")]
        XYK,

        /// <summary>
        /// Composite packaging, plastic receptacle in plastic drum
        /// </summary>
        [EnumStringValue("XYL")]
        XYL,

        /// <summary>
        /// Composite packaging, plastic receptacle in solid plastic box
        /// </summary>
        [EnumStringValue("XYM")]
        XYM,

        /// <summary>
        /// Composite packaging, glass receptacle in steel drum
        /// </summary>
        [EnumStringValue("XYN")]
        XYN,

        /// <summary>
        /// Composite packaging, glass receptacle in steel crate box
        /// </summary>
        [EnumStringValue("XYP")]
        XYP,

        /// <summary>
        /// Composite packaging, glass receptacle in aluminium drum
        /// </summary>
        [EnumStringValue("XYQ")]
        XYQ,

        /// <summary>
        /// Composite packaging, glass receptacle in aluminium crate
        /// </summary>
        [EnumStringValue("XYR")]
        XYR,

        /// <summary>
        /// Composite packaging, glass receptacle in wooden box
        /// </summary>
        [EnumStringValue("XYS")]
        XYS,

        /// <summary>
        /// Composite packaging, glass receptacle in plywood drum
        /// </summary>
        [EnumStringValue("XYT")]
        XYT,

        /// <summary>
        /// Composite packaging, glass receptacle in wickerwork hamper
        /// </summary>
        [EnumStringValue("XYV")]
        XYV,

        /// <summary>
        /// Composite packaging, glass receptacle in fibre drum
        /// </summary>
        [EnumStringValue("XYW")]
        XYW,

        /// <summary>
        /// Composite packaging, glass receptacle in fibreboard box
        /// </summary>
        [EnumStringValue("XYX")]
        XYX,

        /// <summary>
        /// Composite packaging, glass receptacle in expandable plastic pack
        /// </summary>
        [EnumStringValue("XYY")]
        XYY,

        /// <summary>
        /// Composite packaging, glass receptacle in solid plastic pack
        /// </summary>
        [EnumStringValue("XYZ")]
        XYZ,

        /// <summary>
        /// Intermediate bulk container, paper, multi-wall
        /// </summary>
        [EnumStringValue("XZA")]
        XZA,

        /// <summary>
        /// Bag, large
        /// </summary>
        [EnumStringValue("XZB")]
        XZB,

        /// <summary>
        /// Intermediate bulk container, paper, multi-wall, water resistant
        /// </summary>
        [EnumStringValue("XZC")]
        XZC,

        /// <summary>
        /// Intermediate bulk container, rigid plastic, with structural equipment, solids
        /// </summary>
        [EnumStringValue("XZD")]
        XZD,

        /// <summary>
        /// Intermediate bulk container, rigid plastic, freestanding, solids
        /// </summary>
        [EnumStringValue("XZF")]
        XZF,

        /// <summary>
        /// Intermediate bulk container, rigid plastic, with structural equipment, pressurised
        /// </summary>
        [EnumStringValue("XZG")]
        XZG,

        /// <summary>
        /// Intermediate bulk container, rigid plastic, freestanding, pressurised
        /// </summary>
        [EnumStringValue("XZH")]
        XZH,

        /// <summary>
        /// Intermediate bulk container, rigid plastic, with structural equipment, liquids
        /// </summary>
        [EnumStringValue("XZJ")]
        XZJ,

        /// <summary>
        /// Intermediate bulk container, rigid plastic, freestanding, liquids
        /// </summary>
        [EnumStringValue("XZK")]
        XZK,

        /// <summary>
        /// Intermediate bulk container, composite, rigid plastic, solids
        /// </summary>
        [EnumStringValue("XZL")]
        XZL,

        /// <summary>
        /// Intermediate bulk container, composite, flexible plastic, solids
        /// </summary>
        [EnumStringValue("XZM")]
        XZM,

        /// <summary>
        /// Intermediate bulk container, composite, rigid plastic, pressurised
        /// </summary>
        [EnumStringValue("XZN")]
        XZN,

        /// <summary>
        /// Intermediate bulk container, composite, flexible plastic, pressurised
        /// </summary>
        [EnumStringValue("XZP")]
        XZP,

        /// <summary>
        /// Intermediate bulk container, composite, rigid plastic, liquids
        /// </summary>
        [EnumStringValue("XZQ")]
        XZQ,

        /// <summary>
        /// Intermediate bulk container, composite, flexible plastic, liquids
        /// </summary>
        [EnumStringValue("XZR")]
        XZR,

        /// <summary>
        /// Intermediate bulk container, composite
        /// </summary>
        [EnumStringValue("XZS")]
        XZS,

        /// <summary>
        /// Intermediate bulk container, fibreboard
        /// </summary>
        [EnumStringValue("XZT")]
        XZT,

        /// <summary>
        /// Intermediate bulk container, flexible
        /// </summary>
        [EnumStringValue("XZU")]
        XZU,

        /// <summary>
        /// Intermediate bulk container, metal, other than steel
        /// </summary>
        [EnumStringValue("XZV")]
        XZV,

        /// <summary>
        /// Intermediate bulk container, natural wood
        /// </summary>
        [EnumStringValue("XZW")]
        XZW,

        /// <summary>
        /// Intermediate bulk container, plywood
        /// </summary>
        [EnumStringValue("XZX")]
        XZX,

        /// <summary>
        /// Intermediate bulk container, reconstituted wood
        /// </summary>
        [EnumStringValue("XZY")]
        XZY,

        /// <summary>
        /// Mutually defined
        /// </summary>
        [EnumStringValue("XZZ")]
        XZZ
    }
}
