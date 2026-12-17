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
using System.Text;

namespace ZUGFeRD
{
    /// <summary>
    /// Enumeration of the different ZUGFeRD versions supported by ZUGFeRD-csharp
    /// </summary>
    public enum ZUGFeRDVersion
    {
        /// <summary>
        /// Version 1.x - first public ZUGFeRD version
        /// </summary>
        Version1 = 100,

        /// <summary>
        /// Version 2.0 - second major ZUGFeRD version 
        /// </summary>
        Version20 = 200,

        /// <summary>
        /// Version 2.3 - unified with french factur-x 1.0, supports XRechnung
        /// </summary>
        Version23 = 230,

        /// <summary>Version 2.5.2 / Factur-X 1.09.2 (CII output).</summary>
        Version252 = 252,

        /// <summary>Version 2.6 / Factur-X 1.10 (CII output). Not detectable from the XML, so reading reports Version23.</summary>
        Version26 = 260
    }




    internal static class ZUGFeRDVersionExtensions
    {
        public static ZUGFeRDVersion FromString(this ZUGFeRDVersion _, string s)
        {
            return EnumExtensions.StringToEnum<ZUGFeRDVersion>(s);
        } // !FromString()


        public static string EnumToString(this ZUGFeRDVersion c)
        {
            return EnumExtensions.EnumToString<ZUGFeRDVersion>(c);
        } // !ToString()


        public static string GetDottedVersion(this ZUGFeRDVersion c)
        {
            switch (c)
            {
                case ZUGFeRDVersion.Version1: return "1.0";
                case ZUGFeRDVersion.Version20: return "2.0";
                case ZUGFeRDVersion.Version23: return "2.3";
                case ZUGFeRDVersion.Version252: return "2.5.2";
                case ZUGFeRDVersion.Version26: return "2.6";
                default: return string.Empty;
            }
        } // !GetDottedVersion()


        /// <summary>True for the CII targets that carry the 2.5.2 additions (2.5.2 and later).</summary>
        public static bool IsAtLeast252(this ZUGFeRDVersion c)
        {
            return c == ZUGFeRDVersion.Version252 || c == ZUGFeRDVersion.Version26;
        } // !IsAtLeast252()
    }
}
