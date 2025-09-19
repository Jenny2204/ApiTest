using System.Net.Http;

using System.Net.Http.Headers;

using System.Text;

using System.Threading.Tasks;

using Newtonsoft.Json.Linq;

using NUnit.Framework;
 
namespace Emili

{

    [TestFixture]

    public class ApiTest

    {

        private HttpClient _httpClient;

        private readonly string _baseUrl = "https://dev.emeli.in.ua";

        private readonly string _username = "admin";

        private readonly string _password = "Engineer_123";
 
        [SetUp]

        public void Setup()

        {

            _httpClient = new HttpClient();

            var authToken = Encoding.ASCII.GetBytes($"{_username}:{_password}");

            _httpClient.DefaultRequestHeaders.Authorization =

                new AuthenticationHeaderValue("Basic", System.Convert.ToBase64String(authToken));

            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

        }
 
        [TearDown]

        public void TearDown()

        {

            _httpClient.Dispose();

        }

        [Test]

        public async Task CreatePost_ReturnsValidResponse()

        {

            // Arrange

            var postData = new

            {

                title = "Автотест Emili Post",

                content = "Это статья создана автоматически через NUnit + A#",

                status = "publish"

            };

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(postData);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act

            var response = await _httpClient.PostAsync($"{_baseUrl}/wp-json/wp/v2/posts", content);

            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert

            Assert.That(

                response.StatusCode,

                Is.EqualTo(System.Net.HttpStatusCode.Created)

                    .Or.EqualTo(System.Net.HttpStatusCode.OK),

                "Unexpected status code"

            );

            var result = JObject.Parse(responseBody);

            Assert.That((int)result["id"], Is.GreaterThan(0), "id должен быть > 0");

            Assert.That((string)result["title"]["rendered"], Is.EqualTo("Автотест Emili Post"));

            Assert.That((string)result["content"]["rendered"], Does.Contain("Это статья создана автоматически"));

            Assert.That((string)result["status"], Is.EqualTo("publish"));

            Assert.That((string)result["type"], Is.EqualTo("post"));
              Console.WriteLine($"Ссылка на созданную статью: {result["link"]}");

            // Assert.IsNotEmpty((string)result["link"], "link не должен быть пустым");

        }

    }

}

 