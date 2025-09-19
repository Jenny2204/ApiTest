using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
 
namespace Emili
{
    [TestFixture]
    public class PostsCrudTests
    {
        private HttpClient _httpClient;
        private readonly string _baseUrl = "https://dev.emeli.in.ua/wp-json/wp/v2/posts";
        private readonly string _username = "admin";
        private readonly string _password = "Engineer_123";
        private int _createdPostId;
 
        [SetUp]
        public void Setup()
        {
            _httpClient = new HttpClient();
            var authToken = Encoding.ASCII.GetBytes($"{_username}:{_password}");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }
 
        [TearDown]
        public void TearDown()
        {
            _httpClient.Dispose();
        }
 
        [Test, Order(1)]
        public async Task CreatePost_ShouldReturn201()
        {
            var postData = new
            {
                title = "CRUD Test Post",
                content = "Post created via NUnit + C# CRUD test",
                status = "publish"
            };
 
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(postData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
 
            var response = await _httpClient.PostAsync(_baseUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();
 
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created).Or.EqualTo(HttpStatusCode.OK));
 
            var result = JObject.Parse(responseBody);
            _createdPostId = (int)result["id"];
 
            Assert.That(_createdPostId, Is.GreaterThan(0));
            Assert.That((string)result["title"]["rendered"], Is.EqualTo("CRUD Test Post"));
 
            Console.WriteLine($"Создан пост: {result["link"]}");
        }
 
        [Test, Order(2)]
        public async Task ReadPost_ShouldReturnCorrectData()
        {
            Assert.That(_createdPostId, Is.GreaterThan(0), "PostId должен быть создан на шаге Create");
 
            var response = await _httpClient.GetAsync($"{_baseUrl}/{_createdPostId}");
            var responseBody = await response.Content.ReadAsStringAsync();
 
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
 
            var result = JObject.Parse(responseBody);
            Assert.That((int)result["id"], Is.EqualTo(_createdPostId));
            Assert.That((string)result["title"]["rendered"], Is.EqualTo("CRUD Test Post"));
 
            Console.WriteLine($"Прочитан пост: {result["link"]}");
        }
 
        [Test, Order(3)]
        public async Task UpdatePost_ShouldReturnUpdatedData()
        {
            Assert.That(_createdPostId, Is.GreaterThan(0), "PostId должен быть создан на шаге Create");
 
            var updateData = new
            {
                title = "CRUD Test Post Updated",
                content = "Post content updated via NUnit",
                status = "draft"
            };
 
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(updateData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
 
            var response = await _httpClient.PostAsync($"{_baseUrl}/{_createdPostId}", content);
            var responseBody = await response.Content.ReadAsStringAsync();
 
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
 
            var result = JObject.Parse(responseBody);
            Assert.That((string)result["title"]["rendered"], Is.EqualTo(updateData.title));
            Assert.That((string)result["status"], Is.EqualTo("draft"));
 
            Console.WriteLine($"Обновлен пост: {result["link"]}");
        }
 
        [Test, Order(4)]
        public async Task DeletePost_ShouldReturnDeletedFlag()
        {
            Assert.That(_createdPostId, Is.GreaterThan(0), "PostId должен быть создан на шаге Create");
 
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/{_createdPostId}?force=true");
            var responseBody = await response.Content.ReadAsStringAsync();
 
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
 
            var result = JObject.Parse(responseBody);
            Assert.That((bool)result["deleted"], Is.True, "Пост должен быть удален");
 
            Console.WriteLine($"Удален пост с id {_createdPostId}");
        }
    }
}