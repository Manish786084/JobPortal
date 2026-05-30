using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace JobPortalDemo.Controllers
{
    public class ChatData
    {
        public string Prompt { get; set; }
        public string Response { get; set; }
    }

    public class AIController : Controller
    {
        private readonly string apiKey = "AIzaSyDdaWYb5sRAX7awUYAFpOGBU_aamYPwacA"; // Replace with your Gemini API Key
        private readonly string apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key=";

        // In-memory chat history
        private static List<ChatData> chatHistory = new List<ChatData>();

        [HttpGet]
        public ActionResult Chat()
        {
            ViewBag.History = chatHistory;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Chat(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                ViewBag.Response = "Prompt cannot be empty.";
                ViewBag.History = chatHistory;
                return View();
            }

            var requestPayload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var json = JsonConvert.SerializeObject(requestPayload);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(apiUrl + apiKey, content);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic result = JsonConvert.DeserializeObject(responseString);
                        string aiResponse = result.candidates[0].content.parts[0].text.ToString();

                        // Format response
                        var lines = aiResponse.Split('\n');
                        var formatted = new StringBuilder();
                        bool inCode = false;
                        bool inList = false;

                        foreach (var line in lines)
                        {
                            string trimmed = line.Trim();

                            if (trimmed.StartsWith("```"))
                            {
                                if (!inCode) { formatted.AppendLine("<pre><code>"); inCode = true; }
                                else { formatted.AppendLine("</code></pre>"); inCode = false; }
                                continue;
                            }

                            if (inCode)
                            {
                                formatted.AppendLine(System.Net.WebUtility.HtmlEncode(line));
                                continue;
                            }

                            if (trimmed.EndsWith(":") && trimmed.Length < 100)
                            {
                                formatted.AppendLine($"<h4 style='color:#007bff;margin-top:12px'>{System.Net.WebUtility.HtmlEncode(trimmed.Replace(":", ""))}</h4>");
                                continue;
                            }

                            if (trimmed.StartsWith("-") || trimmed.StartsWith("*"))
                            {
                                if (!inList) { formatted.AppendLine("<ul>"); inList = true; }
                                formatted.AppendLine($"<li>{System.Net.WebUtility.HtmlEncode(trimmed.Substring(1).Trim())}</li>");
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(trimmed))
                            {
                                if (inList) { formatted.AppendLine("</ul>"); inList = false; }
                                continue;
                            }

                            string boldProcessed = Regex.Replace(
                                System.Net.WebUtility.HtmlEncode(trimmed),
                                @"\*\*(.+?)\*\*",
                                "<strong>$1</strong>"
                            );

                            formatted.AppendLine($"<p>{boldProcessed}</p>");
                        }

                        if (inList) formatted.AppendLine("</ul>");
                        if (inCode) formatted.AppendLine("</code></pre>");

                        string formattedResponse = formatted.ToString();

                        // Save to history
                        chatHistory.Add(new ChatData
                        {
                            Prompt = prompt,
                            Response = formattedResponse
                        });
                    }
                    else
                    {
                        chatHistory.Add(new ChatData
                        {
                            Prompt = prompt,
                            Response = "API Error: " + response.StatusCode
                        });
                    }
                }
                catch (Exception ex)
                {
                    chatHistory.Add(new ChatData
                    {
                        Prompt = prompt,
                        Response = "Error: " + ex.Message
                    });
                }

                ViewBag.History = chatHistory;
                return View();
            }
        }
    }
}