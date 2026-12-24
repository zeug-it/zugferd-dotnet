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
using System.Collections.Concurrent;
using System.Xml;
using System.Xml.Linq;
using Saxon.Api;

namespace ZUGFeRD.Validation;

public enum SchematronSeverity { Error, Warning, Information }

public sealed record SchematronFinding(string Id, string Flag, SchematronSeverity Severity,
    string Message, string Location, string Test, bool IsReport);

public sealed record SchematronResult(ZUGFeRDVersion Version, Profile Profile,
    IReadOnlyList<SchematronFinding> Findings)
{
    public bool IsValid => Findings.All(f => f.Severity != SchematronSeverity.Error);
}

/// <summary>Executes the bundled, official Factur-X 1.09.2 (ZUGFeRD 2.5.2) and 1.10.0 (ZUGFeRD 2.6) business rules.</summary>
public static class SchematronValidator
{
    private static readonly XNamespace Ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
    private static readonly XNamespace Rsm = "urn:un:unece:uncefact:data:standard:CrossIndustryInvoice:100";
    private static readonly XNamespace Svrl = "http://purl.oclc.org/dsdl/svrl";
    private static readonly ConcurrentDictionary<(ZUGFeRDVersion, Profile), Lazy<CompiledRules>> Cache = new();
    // SaxonCS 13.1 interns namespace URIs process-wide without a lock but compares them by reference: compiling
    // two rule sets at once can leave one with a stale instance that never matches any element of an invoice.
    private static readonly Lock CompileLock = new();
    private static readonly (Profile Profile, string Name, string Guideline)[] Profiles =
    [
        (Profile.Minimum, "MINIMUM", "urn:factur-x.eu:1p0:minimum"),
        (Profile.BasicWL, "BASIC-WL", "urn:factur-x.eu:1p0:basicwl"),
        (Profile.Basic, "BASIC", "urn:cen.eu:en16931:2017#compliant#urn:factur-x.eu:1p0:basic"),
        (Profile.Comfort, "EN16931", "urn:cen.eu:en16931:2017"),
        (Profile.Extended, "EXTENDED", "urn:cen.eu:en16931:2017#conformant#urn:factur-x.eu:1p0:extended")
    ];

    /// <summary>Validates original XML from the stream's current position; leaves the stream open.
    /// Rejects unsupported versions, syntax and profile mismatches. Parser/transform failures throw.</summary>
    public static SchematronResult Validate(Stream xml, ZUGFeRDVersion version = ZUGFeRDVersion.Version252,
        Profile? profile = null)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var prefix = version switch
        {
            ZUGFeRDVersion.Version252 => "",
            ZUGFeRDVersion.Version26 => "1.10.0.",
            _ => throw new NotSupportedException("Only the bundled ZUGFeRD 2.5.2 / Factur-X 1.09.2 and ZUGFeRD 2.6 / Factur-X 1.10.0 rules are supported.")
        };
        using var reader = XmlReader.Create(xml, ReaderSettings());
        var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
        if (document.Root?.Name != Rsm + "CrossIndustryInvoice")
            throw new NotSupportedException("Schematron validation requires CII CrossIndustryInvoice XML; UBL is unsupported.");
        var ids = document.Root.Elements(Rsm + "ExchangedDocumentContext")
            .Elements(Ram + "GuidelineSpecifiedDocumentContextParameter").Elements(Ram + "ID").ToArray();
        var selected = Profiles.SingleOrDefault(p => ids.Length == 1 && p.Guideline == ids[0].Value.Trim());
        if (selected.Name == null)
            throw new NotSupportedException("BT-24 must identify one of the five Factur-X profiles; XRechnung is unsupported.");
        if (profile.HasValue && profile.Value != selected.Profile)
            throw new ArgumentException("The requested profile does not match BT-24.", nameof(profile));
        var rules = Cache.GetOrAdd((version, selected.Profile), _ => new Lazy<CompiledRules>(() => Compile(prefix, selected.Name))).Value;
        using var input = document.CreateReader();
        var transform = rules.Executable.Load();
        transform.InitialContextNode = rules.Processor.NewDocumentBuilder().Build(input);
        var output = new XdmDestination();
        transform.Destination = output;
        transform.Run();
        var report = XDocument.Parse(output.XdmNode.ToString());
        if (report.Root?.Name != Svrl + "schematron-output")
            throw new InvalidOperationException("The rule engine did not produce an SVRL report.");
        var findings = report.Descendants().Where(e => e.Name == Svrl + "failed-assert" || e.Name == Svrl + "successful-report").Select(e =>
        {
            var flag = (string?)e.Attribute("flag") ?? "";
            var isReport = e.Name == Svrl + "successful-report";
            var severity = flag.ToLowerInvariant() switch
            {
                "warning" => SchematronSeverity.Warning,
                "info" or "information" => SchematronSeverity.Information,
                "error" or "fatal" => SchematronSeverity.Error,
                "" when isReport => SchematronSeverity.Information,
                _ => SchematronSeverity.Error
            };
            return new SchematronFinding((string?)e.Attribute("id") ?? "", flag, severity,
                e.Element(Svrl + "text")?.Value.Trim() ?? "", (string?)e.Attribute("location") ?? "",
                (string?)e.Attribute("test") ?? "", isReport);
        }).ToArray();
        return new SchematronResult(version, selected.Profile, Array.AsReadOnly(findings));
    }

    private static XmlReaderSettings ReaderSettings() => new()
    {
        DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, CloseInput = false,
        MaxCharactersInDocument = 32 * 1024 * 1024
    };

    private static Stream Resource(string name) => typeof(SchematronValidator).Assembly
        .GetManifestResourceStream("Rules." + name)
        ?? throw new InvalidOperationException("Missing bundled Schematron resource: " + name);

    private static CompiledRules Compile(string prefix, string name)
    {
        using var serialized = CompileLock.EnterScope();
        var processor = new Processor();
        var baseUri = new Uri("https://schematron.invalid/" + name + "/");
        var codedb = "FACTUR-X_" + name + "_codedb.xml";
        using var codes = Resource(prefix + codedb);
        using var codesReader = XmlReader.Create(codes, ReaderSettings());
        var codeNode = processor.NewDocumentBuilder().Build(codesReader);
        processor.SetResourceResolver(request =>
        {
            if (request.Uri != new Uri(baseUri, codedb) || request.Nature != ResourceRequest.XML_NATURE)
                throw new XmlException("External resource resolution is prohibited.");
            return new NodeResource(codeNode);
        }, false);
        var compiler = processor.NewXsltCompiler();
        compiler.BaseUri = baseUri;
        using var stylesheet = Resource(prefix + "FACTUR-X_" + name + ".xslt");
        using var stylesheetReader = XmlReader.Create(stylesheet, ReaderSettings(), new Uri(baseUri, "rules.xslt").AbsoluteUri);
        return new CompiledRules(processor, compiler.Compile(stylesheetReader));
    }

    private sealed record CompiledRules(Processor Processor, XsltExecutable Executable);
}
