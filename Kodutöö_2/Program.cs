using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Xml;
using System.Xml.Linq;
//using System.Xml.Serialization;
//using static System.Net.WebRequestMethods;
namespace Kodutöö_2
{
      public class RssItem
       {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Publication {  get; set; } = string.Empty;
        public string PubDate { get; set; } = string.Empty;
        public string Link {  get; set; } = string.Empty;
       }
      internal class Program
      {
      
        static async Task Main(string[] args)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            using HttpClient client = new HttpClient();
            string[] sources = { "https://feeds.feedburner.com/aripaev-rss", "https://www.postimees.ee/rss", "https://www.err.ee/rss" };

            using FileStream filestream = new FileStream(path + "output.html", FileMode.Create);
            StreamWriter streamWriter = new(filestream, Encoding.UTF8);
            using StreamWriter writer = streamWriter;
                await writer.WriteLineAsync("<!DOCTYPE html>");
                await writer.WriteLineAsync("<html lang=\"et\">");
                await writer.WriteLineAsync("<head><meta charset=\"UTF-8\"><title>Teine Kodutöö</title></head>");
                await writer.WriteLineAsync("<body>");
                await writer.WriteLineAsync("   <div class=\"rss-feed\">");
                await writer.WriteLineAsync("<ul>");

            var uudised = new List<RssItem>();

            foreach (string source in sources)
            {
                Console.WriteLine(source);
                string xml = await client.GetStringAsync(source);

                XDocument doc = XDocument.Parse(xml);

                uudised.AddRange(doc.Descendants("item")
                    .Select(item => new RssItem
                    {
                        Title = (string?)item.Element("title") ?? "No Title",
                        Description = (string?)item.Element("description") ?? string.Empty,
                        Publication = (string?)doc.Root?.Element("channel")?.Element("title") ?? "Tundmatu väljaanne",
                        PubDate = (string?)item.Element("pubDate") ?? string.Empty,
                        Link = (string?)item.Element("link") ?? string.Empty
                    }));
            }

            var result = uudised
            .OrderByDescending(p => DateTime.TryParse(p.PubDate, out DateTime date)
                ? date
                : DateTime.MinValue)
            .Take(20)
            .ToList();
            Console.WriteLine(result.Count());

            foreach (RssItem uudis in result)
                {
                    await writer.WriteLineAsync("<li>");
                    await writer.WriteLineAsync("   <article>");
                    await writer.WriteLineAsync($"       <h2><a href =\"{uudis.Link}\">{WebUtility.HtmlEncode(uudis.Title)}</a></h2>");
                    await writer.WriteLineAsync($"       <p>{WebUtility.HtmlEncode(uudis.Description)}</p>");
                    await writer.WriteLineAsync($"       <p>{WebUtility.HtmlEncode(uudis.Publication)}</p>");
                    await writer.WriteLineAsync($"       <small>{WebUtility.HtmlEncode(uudis.PubDate)}</small>");
                    await writer.WriteLineAsync("   </article>");
                    await writer.WriteLineAsync("</li>");
                }

            await writer.WriteLineAsync("</ul>");
            await writer.WriteLineAsync("  </div>");
            await writer.WriteLineAsync("</body>");
            await writer.WriteLineAsync("</html>");
        }
    }
}
