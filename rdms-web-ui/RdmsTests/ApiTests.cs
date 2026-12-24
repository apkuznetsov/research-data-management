using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace RdmsTests
{
    public class ApiTests : IClassFixture<RdmsWebAppFactory>
    {
        private readonly RdmsWebAppFactory _factory;

        public ApiTests(RdmsWebAppFactory factory) => _factory = factory;

        private async Task<HttpClient> ClientAsync()
        {
            await _factory.InitializeDatabaseAsync();
            return _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true,
            });
        }

        private static string ExtractToken(string html)
        {
            var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
            Assert.True(match.Success, "antiforgery token not found on the page");
            return match.Groups[1].Value;
        }

        private static async Task LoginAsAdminAsync(HttpClient client)
        {
            var token = ExtractToken(await client.GetStringAsync("/Account/Login"));
            var login = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["Email"] = RdmsWebAppFactory.SeedEmail,
                    ["Password"] = RdmsWebAppFactory.SeedPassword,
                    ["__RequestVerificationToken"] = token,
                }));
            Assert.Equal(HttpStatusCode.Found, login.StatusCode);
        }

        [Fact]
        public async Task AnonymousRequest_IsRedirectedToLogin()
        {
            var client = await ClientAsync();
            var response = await client.GetAsync("/Experiments");
            Assert.Equal(HttpStatusCode.Found, response.StatusCode);
            Assert.StartsWith("/Account/Login", response.Headers.Location!.PathAndQuery);
        }

        [Fact]
        public async Task PrivacyPage_IsAnonymous()
        {
            var client = await ClientAsync();
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Home/Privacy")).StatusCode);
        }

        [Fact]
        public async Task Logout_IsPostOnly()
        {
            var client = await ClientAsync();
            await LoginAsAdminAsync(client);
            Assert.Equal(HttpStatusCode.MethodNotAllowed, (await client.GetAsync("/Account/Logout")).StatusCode);
        }

        [Fact]
        public async Task SeededAdmin_CanLogInAndOpenExperiments()
        {
            var client = await ClientAsync();
            await LoginAsAdminAsync(client);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Experiments")).StatusCode);
        }

        [Fact]
        public async Task MeasurementRequest_WithoutExternalBinaries_Returns503()
        {
            var client = await ClientAsync();
            await LoginAsAdminAsync(client);

            var sensorsPage = await client.GetStringAsync("/Sensors/Create");
            var createSensor = await client.PostAsync("/Sensors/Create", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["Name"] = "test-sensor",
                    ["Metadata"] = "x",
                    ["DataType"] = "{\"type\":\"object\"}",
                    ["CommunicationProtocolId"] = Regex.Match(sensorsPage, "<option value=\"(\\d+)\"").Groups[1].Value,
                    ["IpAddress"] = "127.0.0.1",
                    ["Port"] = "2048",
                    ["__RequestVerificationToken"] = ExtractToken(sensorsPage),
                }));
            Assert.Equal(HttpStatusCode.Found, createSensor.StatusCode);

            var experimentsPage = await client.GetStringAsync("/Experiments/Create");
            var createExperiment = await client.PostAsync("/Experiments/Create", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["Name"] = "test-experiment",
                    ["Metadata"] = "x",
                    ["SensorId"] = Regex.Match(experimentsPage, "<option value=\"(\\d+)\"").Groups[1].Value,
                    ["__RequestVerificationToken"] = ExtractToken(experimentsPage),
                }));
            Assert.Equal(HttpStatusCode.Found, createExperiment.StatusCode);

            var experimentId = Regex.Match(
                await client.GetStringAsync("/Experiments"), "/Tests/Experiment/(\\d+)").Groups[1].Value;

            var testPage = await client.GetStringAsync($"/Tests/Create/{experimentId}");
            var measurement = await client.PostAsync("/Tests/Create", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["Name"] = "run-1",
                    ["Metadata"] = "x",
                    ["DurationSeconds"] = "60",
                    ["ExperimentId"] = experimentId,
                    ["ExperimentName"] = "test-experiment",
                    ["ExperimentSensorName"] = "test-sensor",
                    ["__RequestVerificationToken"] = ExtractToken(testPage),
                }));
            Assert.Equal(HttpStatusCode.ServiceUnavailable, measurement.StatusCode);
        }
    }
}
