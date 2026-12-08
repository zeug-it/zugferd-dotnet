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
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ZUGFeRD.PDF
{
    /// <summary>Independently validates all PDF/A-3b requirements, not only the XMP identification.</summary>
    public interface IPdfA3Verifier
    {
        /// <summary>Validates the supplied read-only PDF from position zero. Returns true only for a complete conforming document.</summary>
        Task<bool> IsPdfA3BAsync(Stream pdf, CancellationToken cancellationToken);
    }
}
