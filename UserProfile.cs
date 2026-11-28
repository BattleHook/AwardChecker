using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace AwardChecker
{
    public sealed class UserProfile
    {
        public string Callsign { get; set; } = "";
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string Email { get; set; } = "";

        public static UserProfile Load(string path)
        {
            if (!File.Exists(path)) return new UserProfile();
            var xml = XElement.Load(path);
            if (xml.Name != "AwardCheckerUserProfile")
                throw new InvalidDataException("Not an AwardChecker user profile.");
            return new UserProfile
            {
                Callsign = (string?)xml.Element("Callsign") ?? "",
                Name = (string?)xml.Element("Name") ?? "",
                Address = ((string?)xml.Element("Address") ?? "").Replace("\n", "\r\n"),
                Email = (string?)xml.Element("Email") ?? ""
            };
        }

        public void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                new XElement("AwardCheckerUserProfile", new XElement("Callsign", Callsign),
                    new XElement("Name", Name), new XElement("Address", Address), new XElement("Email", Email)).Save(temp);
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        internal static string PostalAddress(MyLocation location) => string.Join(Environment.NewLine,
            new[] { location.Street, string.Join(" ", new[] { location.PostalCode, location.City }
                .Where(s => !string.IsNullOrWhiteSpace(s))), location.Country }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
    }
}
