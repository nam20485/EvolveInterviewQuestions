using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YbcParserLib
{
    public class YbcBendOperationsRecord
    {
        public const string EXAMPLE_RECORD =
            "Y\tB\tC\tR\n" +
            "12.500\t0\t90\t3.5\n" +
            "8.000\t45\t45\t3.5\n" +
            "6.250\t-30\t22.5\t3.5\n" +
            "1.25\t120\t36\t0.065\n" +
            "1.000\t28.000\t0.125";

        private const string YBC_RECORD_HEADER = "Y\tB\tC\tR";
        private const char FIELD_SEPARATOR = '\t';

        public double Diameter { get; private set; }
        public double OverallLength { get; private set; }
        public double WallThickness { get; private set; }

        public List<YbcBendOperation> BendOperations { get; private set; } = [];

        private YbcBendOperationsRecord()
        {
        }

        public YbcBendOperationsRecord(
            double diameter,
            double overallLength,
            double wallThickness,
            IEnumerable<YbcBendOperation> bendOperations)
        {
            if (bendOperations is null)
            {
                throw new ArgumentNullException(nameof(bendOperations));
            }

            Diameter = diameter;
            OverallLength = overallLength;
            WallThickness = wallThickness;
            BendOperations = bendOperations.ToList();

            if (BendOperations.Count == 0)
            {
                throw new ArgumentException("A YBC record must contain at least one bend operation.", nameof(bendOperations));
            }
        }

        public static YbcBendOperationsRecord Parse(Stream s)
        {
            if (s is null)
            {
                throw new ArgumentNullException(nameof(s));
            }

            using var reader = new StreamReader(s, Encoding.UTF8);
            var content = reader.ReadToEnd();
            return ParseContent(content);
        }

        public static YbcBendOperationsRecord Parse(string s)
        {
            return ParseContent(s);
        }

        private static YbcBendOperationsRecord ParseContent(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                throw new ArgumentNullException(nameof(s));
            }

            YbcBendOperationsRecord record = new();

            // Keep empty lines so a blank entry in the middle still fails validation.
            // ("Any line that fails to match its expected shape ... makes the file invalid.")
            var lines = s.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            // Commonly, file writers leave one newline at the end, so tolerate that.
            if (lines.Length > 0 && lines[lines.Length - 1].Length == 0)
            {
                Array.Resize(ref lines, lines.Length - 1);
            }

            if (lines.Length < 3)
            {
                throw new FormatException($"Invalid YbcBendOperationsRecord (missing lines): {s}");
            }

            if (lines.First() != YBC_RECORD_HEADER)
            {
                throw new FormatException($"Invalid YbcBendOperationsRecord (missing header): {s}");
            }

            var recordFooter = lines.Last();
            var tokens = recordFooter.Split(FIELD_SEPARATOR);
            if (tokens.Length != 3)
            {
                throw new FormatException($"Invalid YbcBendOperationsRecord footer: {recordFooter}");
            }

            record.Diameter = double.Parse(tokens[0]);
            record.OverallLength = double.Parse(tokens[1]);
            record.WallThickness = double.Parse(tokens[2]);

            for (int i = 1; i < lines.Length - 1; i++)
            {
                record.BendOperations.Add(YbcBendOperation.Read(lines[i]));
            }

            return record;
        }

        public string Write()
        {
            var record = new StringBuilder();
            // header
            record.Append(YBC_RECORD_HEADER);
            record.Append(Environment.NewLine);

            // bend operations
            foreach (var bendOp in BendOperations)
            {
                record.Append(bendOp.Write());
                record.Append(Environment.NewLine);
            }

            // footer
            record.Append(Diameter);
            record.Append(FIELD_SEPARATOR);
            record.Append(OverallLength);
            record.Append(FIELD_SEPARATOR);
            record.Append(WallThickness);
            return record.ToString();
        }

        public void Write(string filePath)
        {
            File.WriteAllText(filePath, Write());
        }

        public class YbcBendOperation
        {
            public double Length { get; private set; }
            public double PreBendRotation { get; private set; }

            public double Angle { get; private set; }
            public double Radius { get; private set; }

            public YbcBendOperation(double length, double preBendRotation, double angle, double radius)
            {
                Length = length;
                PreBendRotation = NormalizeRotation(preBendRotation);
                Angle = angle;
                Radius = radius;
            }

            public static YbcBendOperation Read(string s)
            {
                var fields = s.Split(FIELD_SEPARATOR);
                if (fields.Length != 4)
                {
                    throw new FormatException($"Invalid YbcBendOperation record (incorrect field count): {s}");
                }

                // TODO: For production, centralize numeric parsing and reject NaN/Infinity explicitly.
                var length = double.Parse(fields[0]);
                var preBendRotation = double.Parse(fields[1]);
                var angle = double.Parse(fields[2]);
                var radius = double.Parse(fields[3]);
                return new YbcBendOperation(length, preBendRotation, angle, radius);
            }

            private static double NormalizeRotation(double v)
            {
                // Rotation before bend degrees Floating-point. Must be normalized to the range [-180, 180].
                v %= 360.0;
                if (v > 180.0) v -= 360.0;
                if (v < -180.0) v += 360.0;
                return v;
            }

            public string Write()
            {
                return $"{Length}{FIELD_SEPARATOR}{PreBendRotation}{FIELD_SEPARATOR}{Angle}{FIELD_SEPARATOR}{Radius}";
            }
        }
    }
}
