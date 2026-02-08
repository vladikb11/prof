using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostmanController : ControllerBase
    {
        [HttpGet("generate-simple-collection")]
        public IActionResult GenerateSimpleCollection()
        {
            var controllers = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.IsSubclassOf(typeof(ControllerBase)) &&
                           t.Name != "GC`1" &&
                           t.Name.EndsWith("Controller"))
                .Select(c => c.Name.Replace("Controller", ""))
                .ToList();

            // Создаем коллекцию вручную как строку JSON
            var collectionJson = BuildCollectionJson(controllers);

            return Content(collectionJson, "application/json");
        }

        private string BuildCollectionJson(List<string> controllers)
        {
            var items = new List<string>();

            foreach (var controller in controllers)
            {
                var folderJson = $@"
                {{
                    ""name"": ""{controller}"",
                    ""item"": [
                        {{
                            ""name"": ""GET All {controller}"",
                            ""request"": {{
                                ""method"": ""GET"",
                                ""header"": [
                                    {{
                                        ""key"": ""Content-Type"",
                                        ""value"": ""application/json""
                                    }}
                                ],
                                ""url"": {{
                                    ""raw"": ""{{{{baseUrl}}}}/api/{controller}"",
                                    ""host"": [""{{{{baseUrl}}}}""],
                                    ""path"": [""api"", ""{controller}""]
                                }}
                            }},
                            ""event"": [
                                {{
                                    ""listen"": ""test"",
                                    ""script"": {{
                                        ""exec"": [
                                            ""pm.test('Status code is 200', function() {{"",
                                            ""    pm.response.to.have.status(200);"",
                                            ""}});"",
                                            """",
                                            ""pm.test('Response is JSON array', function() {{"",
                                            ""    pm.response.to.be.json;"",
                                            ""    const response = pm.response.json();"",
                                            ""    pm.expect(Array.isArray(response)).to.be.true;"",
                                            ""}});""
                                        ],
                                        ""type"": ""text/javascript""
                                    }}
                                }}
                            ]
                        }},
                        {{
                            ""name"": ""GET {controller} by ID"",
                            ""request"": {{
                                ""method"": ""GET"",
                                ""header"": [
                                    {{
                                        ""key"": ""Content-Type"",
                                        ""value"": ""application/json""
                                    }}
                                ],
                                ""url"": {{
                                    ""raw"": ""{{{{baseUrl}}}}/api/{controller}/1"",
                                    ""host"": [""{{{{baseUrl}}}}""],
                                    ""path"": [""api"", ""{controller}"", ""1""]
                                }}
                            }},
                            ""event"": [
                                {{
                                    ""listen"": ""test"",
                                    ""script"": {{
                                        ""exec"": [
                                            ""pm.test('Successful request', function() {{"",
                                            ""    pm.expect(pm.response.code).to.be.oneOf([200, 404]);"",
                                            ""}});""
                                        ],
                                        ""type"": ""text/javascript""
                                    }}
                                }}
                            ]
                        }},
                        {{
                            ""name"": ""POST Create {controller}"",
                            ""request"": {{
                                ""method"": ""POST"",
                                ""header"": [
                                    {{
                                        ""key"": ""Content-Type"",
                                        ""value"": ""application/json""
                                    }}
                                ],
                                ""url"": {{
                                    ""raw"": ""{{{{baseUrl}}}}/api/{controller}"",
                                    ""host"": [""{{{{baseUrl}}}}""],
                                    ""path"": [""api"", ""{controller}""]
                                }},
                                ""body"": {{
                                    ""mode"": ""raw"",
                                    ""raw"": ""{{\\n  \\\""name\\\"": \\\""Test {controller}\\\""\\n}}""
                                }}
                            }},
                            ""event"": [
                                {{
                                    ""listen"": ""test"",
                                    ""script"": {{
                                        ""exec"": [
                                            ""pm.test('Created successfully', function() {{"",
                                            ""    pm.response.to.have.status(201);"",
                                            ""}});""
                                        ],
                                        ""type"": ""text/javascript""
                                    }}
                                }}
                            ]
                        }},
                        {{
                            ""name"": ""PUT Update {controller}"",
                            ""request"": {{
                                ""method"": ""PUT"",
                                ""header"": [
                                    {{
                                        ""key"": ""Content-Type"",
                                        ""value"": ""application/json""
                                    }}
                                ],
                                ""url"": {{
                                    ""raw"": ""{{{{baseUrl}}}}/api/{controller}/1"",
                                    ""host"": [""{{{{baseUrl}}}}""],
                                    ""path"": [""api"", ""{controller}"", ""1""]
                                }},
                                ""body"": {{
                                    ""mode"": ""raw"",
                                    ""raw"": ""{{\\n  \\\""name\\\"": \\\""Updated {controller}\\\""\\n}}""
                                }}
                            }},
                            ""event"": [
                                {{
                                    ""listen"": ""test"",
                                    ""script"": {{
                                        ""exec"": [
                                            ""pm.test('Updated successfully', function() {{"",
                                            ""    pm.response.to.have.status(204);"",
                                            ""}});""
                                        ],
                                        ""type"": ""text/javascript""
                                    }}
                                }}
                            ]
                        }},
                        {{
                            ""name"": ""DELETE {controller}"",
                            ""request"": {{
                                ""method"": ""DELETE"",
                                ""header"": [
                                    {{
                                        ""key"": ""Content-Type"",
                                        ""value"": ""application/json""
                                    }}
                                ],
                                ""url"": {{
                                    ""raw"": ""{{{{baseUrl}}}}/api/{controller}/1"",
                                    ""host"": [""{{{{baseUrl}}}}""],
                                    ""path"": [""api"", ""{controller}"", ""1""]
                                }}
                            }},
                            ""event"": [
                                {{
                                    ""listen"": ""test"",
                                    ""script"": {{
                                        ""exec"": [
                                            ""pm.test('Deleted successfully', function() {{"",
                                            ""    pm.response.to.have.status(204);"",
                                            ""}});""
                                        ],
                                        ""type"": ""text/javascript""
                                    }}
                                }}
                            ]
                        }}
                    ]
                }}";

                items.Add(folderJson);
            }

            return $@"
{{
    ""info"": {{
        ""_postman_id"": ""{Guid.NewGuid()}"",
        ""name"": ""GC API Collection"",
        ""schema"": ""https://schema.getpostman.com/json/collection/v2.1.0/collection.json""
    }},
    ""item"": [
        {string.Join(",", items)}
    ],
    ""variable"": [
        {{
            ""key"": ""baseUrl"",
            ""value"": ""http://localhost:5000""
        }}
    ]
}}";
        }
    }
}