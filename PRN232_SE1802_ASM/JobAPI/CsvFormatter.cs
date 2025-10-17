using System.Globalization;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace JobAPI
{
    public class CsvOutputFormatter : TextOutputFormatter
    {
        public CsvOutputFormatter()
        {
            SupportedMediaTypes.Add("text/csv");
            SupportedEncodings.Add(Encoding.UTF8);
            SupportedEncodings.Add(Encoding.Unicode);
        }

        protected override bool CanWriteType(Type? type) => type != null;

        public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
        {
            var sb = new StringBuilder();
            var (items, elementType) = Materialize(context.Object);

            if (IsSimple(elementType))
            {
                sb.AppendLine("Value");
                foreach (var it in items)
                    sb.AppendLine(EscapeCsv(ToStringInvariant(it)));
            }
            else
            {
                var props = elementType
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => IsSimple(p.PropertyType))
                    .ToArray();

                sb.AppendLine(string.Join(",", props.Select(p => p.Name)));

                foreach (var it in items)
                {
                    var row = props.Select(p => EscapeCsv(ToStringInvariant(p.GetValue(it))));
                    sb.AppendLine(string.Join(",", row));
                }
            }

            await context.HttpContext.Response.WriteAsync(sb.ToString(), selectedEncoding);
        }

        private static (IEnumerable<object?> items, Type elementType) Materialize(object? obj)
        {
            if (obj is null) return (Array.Empty<object?>(), typeof(object));

            if (obj is IEnumerable<object?> seqObj) return (seqObj, GuessElementType(seqObj));
            if (obj is System.Collections.IEnumerable seq)
            {
                var list = new List<object?>();
                foreach (var x in seq) list.Add(x);
                return (list, GuessElementType(list));
            }

            return (new[] { obj }, obj.GetType());
        }

        private static Type GuessElementType(IEnumerable<object?> seq)
            => seq.FirstOrDefault()?.GetType() ?? typeof(object);

        private static bool IsSimple(Type t)
        {
            var u = Nullable.GetUnderlyingType(t) ?? t;
            return u == typeof(string) || u == typeof(int) || u == typeof(double) || u == typeof(decimal) || u == typeof(DateTime);
        }

        private static string ToStringInvariant(object? v)
        {
            if (v is null) return string.Empty;
            if (v is double d) return d.ToString(CultureInfo.InvariantCulture);
            if (v is decimal dec) return dec.ToString(CultureInfo.InvariantCulture);
            if (v is DateTime dt) return dt.ToString("s");
            return v.ToString() ?? string.Empty;
        }

        private static string EscapeCsv(string s)
        {
            if (s.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
                return $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }
    }
}
