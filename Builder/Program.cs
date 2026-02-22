using System;

namespace Module_5_Builder
{
    class Program
    {
        static void Main(string[] args)
        {
            ReportDirector director = new ReportDirector();
            ReportStyle style = new ReportStyle();
            style.UppercaseHeader = true;
            style.TitlePrefix = "[WORK] ";
            style.ContentPrefix = "- ";

            IReportBuilder textBuilder = new TextReportBuilder();
            director.ConstructReport(textBuilder, "Текстовый отчет", "Продажи выросли на 10%", "Конец", style);
            Report textReport = textBuilder.GetReport();
            textReport.Show();

            Console.WriteLine();

            IReportBuilder htmlBuilder = new HtmlReportBuilder();
            director.ConstructReport(htmlBuilder, "HTML отчет", "Пользователей: 1200", "Footer", style);
            Report htmlReport = htmlBuilder.GetReport();
            htmlReport.Show();

            IReportBuilder xmlBuilder = new XmlReportBuilder();
            director.ConstructReport(xmlBuilder, "Отчет XML", "Данные по продажам", "Конец", style);
            Report xmlReport = xmlBuilder.GetReport();
            xmlReport.Show();
        }
    }
}