using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace YandexAdsEditor
{
    // Other plugins (including Google Mobile Ads) can declare both pods and their SPM replacements.
    internal static class YandexMobileAdsIosDependencyPolicy
    {
        internal static void Validate(IEnumerable<string> files)
        {
            var documents = files.Select(file => new { File = file, Xml = XDocument.Load(file) }).ToArray();
            var pods = new HashSet<string>(documents.SelectMany(document => document.Xml.Descendants("iosPod"))
                .Select(pod => (string)pod.Attribute("name")), StringComparer.Ordinal);
            var products = documents.SelectMany(document => document.Xml.Descendants("remoteSwiftPackage")
                .Elements("swiftPackage").Select(product => new { document.File, Product = product })).ToArray();
            var replacements = new HashSet<string>(products.SelectMany(product => ReplacedPods(product.Product)), StringComparer.Ordinal);
            var missing = pods.FirstOrDefault(name => !replacements.Contains(name));
            if (missing != null)
                throw new InvalidOperationException("Dependency '" + missing + "' has no Swift package replacement. " +
                    "Update or remove the plugin declaring this pod before exporting iOS.");

            var duplicate = products.GroupBy(product => (string)product.Product.Attribute("name"))
                .FirstOrDefault(group => group.Count() > 1);
            if (duplicate != null)
                throw new InvalidOperationException("Duplicate Swift product '" + duplicate.Key + "' in " +
                    string.Join(", ", duplicate.Select(product => product.File).ToArray()) +
                    ". Remove the duplicate installation (including Assets and UPM copies); EDM drops target information for duplicates.");
        }

        private static IEnumerable<string> ReplacedPods(XElement product)
        {
            return ((string)product.Attribute("replacesPod") ?? "").Split(',')
                .Select(name => name.Trim()).Where(name => name.Length != 0);
        }
    }
}
