using System;

namespace Module_5_Builder
{
    public class ReportStyle
    {
        public bool UppercaseHeader { get; set; }
        public string TitlePrefix { get; set; }
        public string ContentPrefix { get; set; }
    }
    public class Report
    {
        public string Header { get; set; }
        public string Content { get; set; }
        public string Footer { get; set; }

        public string Output { get; set; }
        public string Format { get; set; }

        public void Show()
        {
            Console.WriteLine(Output);
        }

        public void UpdateContent(string newContent)
        {
            Content = newContent;
        }
    }

    public interface IReportBuilder
    {
        void SetHeader(string header);
        void SetContent(string content);
        void SetFooter(string footer);

        void SetStyle(ReportStyle style);

        Report GetReport();
    }
    public class TextReportBuilder : IReportBuilder
    {
        private Report _report;
        private ReportStyle _style;

        public TextReportBuilder()
        {
            _report = new Report();
            _style = new ReportStyle();
        }

        public void SetHeader(string header) { _report.Header = header; }
        public void SetContent(string content) { _report.Content = content; }
        public void SetFooter(string footer) { _report.Footer = footer; }

        public void SetStyle(ReportStyle style)
        {
            _style = style ?? new ReportStyle();
        }

        public Report GetReport()
        {
            string header = _report.Header ?? "";
            string content = _report.Content ?? "";
            string footer = _report.Footer ?? "";

            if (!string.IsNullOrEmpty(_style.TitlePrefix)) header = _style.TitlePrefix + header;
            if (_style.UppercaseHeader) header = header.ToUpper();
            if (!string.IsNullOrEmpty(_style.ContentPrefix)) content = _style.ContentPrefix + content;

            _report.Format = "Text";
            _report.Output =
                "===== " + header + " =====\n" +
                content + "\n" +
                "----- " + footer + " -----";

            Report result = _report;
            _report = new Report();
            _style = new ReportStyle();
            return result;
        }
    }
    public class HtmlReportBuilder : IReportBuilder
    {
        private Report _report;
        private ReportStyle _style;

        public HtmlReportBuilder()
        {
            _report = new Report();
            _style = new ReportStyle();
        }

        public void SetHeader(string header) { _report.Header = header; }
        public void SetContent(string content) { _report.Content = content; }
        public void SetFooter(string footer) { _report.Footer = footer; }

        public void SetStyle(ReportStyle style)
        {
            _style = style ?? new ReportStyle();
        }

        public Report GetReport()
        {
            string header = _report.Header ?? "";
            string content = _report.Content ?? "";
            string footer = _report.Footer ?? "";

            if (!string.IsNullOrEmpty(_style.TitlePrefix)) header = _style.TitlePrefix + header;
            if (_style.UppercaseHeader) header = header.ToUpper();
            if (!string.IsNullOrEmpty(_style.ContentPrefix)) content = _style.ContentPrefix + content;

            _report.Format = "Html";
            _report.Output =
                "<html>\n" +
                "  <body>\n" +
                "    <h1>" + header + "</h1>\n" +
                "    <p>" + content + "</p>\n" +
                "    <footer>" + footer + "</footer>\n" +
                "  </body>\n" +
                "</html>\n";

            Report result = _report;
            _report = new Report();
            _style = new ReportStyle();
            return result;
        }
    }

    public class XmlReportBuilder : IReportBuilder
    {
        private Report _report;
        private ReportStyle _style;

        public XmlReportBuilder()
        {
            _report = new Report();
            _style = new ReportStyle();
        }

        public void SetHeader(string header) { _report.Header = header; }
        public void SetContent(string content) { _report.Content = content; }
        public void SetFooter(string footer) { _report.Footer = footer; }

        public void SetStyle(ReportStyle style)
        {
            _style = style ?? new ReportStyle();
        }

        private string EscapeXml(string s)
        {
            if (s == null) return "";
            return s.Replace("&", "&amp;")
                    .Replace("<", "&lt;")
                    .Replace(">", "&gt;")
                    .Replace("\"", "&quot;")
                    .Replace("'", "&apos;");
        }

        public Report GetReport()
        {
            string header = _report.Header ?? "";
            string content = _report.Content ?? "";
            string footer = _report.Footer ?? "";

            if (!string.IsNullOrEmpty(_style.TitlePrefix)) header = _style.TitlePrefix + header;
            if (_style.UppercaseHeader) header = header.ToUpper();
            if (!string.IsNullOrEmpty(_style.ContentPrefix)) content = _style.ContentPrefix + content;

            _report.Format = "Xml";
            _report.Output =
                "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" +
                "<report>\n" +
                "  <header>" + EscapeXml(header) + "</header>\n" +
                "  <content>" + EscapeXml(content) + "</content>\n" +
                "  <footer>" + EscapeXml(footer) + "</footer>\n" +
                "</report>";

            Report result = _report;
            _report = new Report();
            _style = new ReportStyle();
            return result;
        }
    }

    public class ReportDirector
    {
        public void ConstructReport(IReportBuilder builder, string header, string content, string footer, ReportStyle style)
        {
            builder.SetStyle(style);
            builder.SetHeader(header);
            builder.SetContent(content);
            builder.SetFooter(footer);
        }
    }
}
