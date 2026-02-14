using Newtonsoft.Json.Linq;

namespace GoogleTrends
{
    public partial class Form1 : Form
    {
        private const string API_KEY = "your rapid api key";
        private const string API_HOST = "your rapid api host";
        private readonly HttpClient httpClient;
        public Form1()
        {
            InitializeComponent();
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("x-rapidapi-key", API_KEY);
            httpClient.DefaultRequestHeaders.Add("x-rapidapi-host", API_HOST);
            this.FormClosing += (s, e) => httpClient?.Dispose();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCountries.Items.AddRange(new object[]
            {
                "US - United States",
                "GB - United Kingdom",
                "IN - India",
                "CA - Canada",
                "AU - Australia",
                "DE - Germany",
                "FR - France",
                "JP - Japan",
                "RU - Russia",
                "BR - Brazil",
                "TR - Turkey",
                "IT - Italy",
                "ES - Spain",
                "MX - Mexico",
                "KR - South Korea"
            });

            if (cmbCountries.Items.Count > 0)
            {
                cmbCountries.SelectedIndex = 0;
            }
        }

        private async void cmbCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCountries.SelectedItem == null)
                return;

            lsbTrends.Items.Clear();
            lsbTrends.Items.Add("Uploading...");
            cmbCountries.Enabled = false;

            try
            {
                string selectedCountry = cmbCountries.SelectedItem.ToString();
                string countryCode = selectedCountry.Split('-')[0].Trim();

                await LoadTrendsAsync(countryCode);
            }
            catch (Exception ex)
            {
                lsbTrends.Items.Clear();
                lsbTrends.Items.Add($"Error: {ex.Message}");
                MessageBox.Show($"An error occurred while retrieving data.: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cmbCountries.Enabled = true;
            }
        }
        private async Task LoadTrendsAsync(string geoCode)
        {
            try
            {
                string url = $"https://{API_HOST}/trendhours.php?geo={geoCode}&hours=4";

                System.Diagnostics.Debug.WriteLine($"API URL: {url}");
                HttpResponseMessage response = await httpClient.GetAsync(url);
                System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");
                string responseBody = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"Response: {responseBody}");
                if (!response.IsSuccessStatusCode)
                {
                    lsbTrends.Items.Clear();
                    lsbTrends.Items.Add($"API Error: {response.StatusCode}");
                    lsbTrends.Items.Add($"Detail: {responseBody}");
                    return;
                }

                JObject jsonData = JObject.Parse(responseBody);

                lsbTrends.Items.Clear();               
                if (jsonData["trends"] != null && jsonData["trends"] is JArray trendsArray)
                {
                    if (trendsArray.Count == 0)
                    {
                        lsbTrends.Items.Add("No trends were found for this country at the moment.");
                        return;
                    }

                    int count = 0;
                    foreach (var trend in trendsArray)
                    {
                        string title = trend["title"]?.ToString();
                        string traffic = trend["approx_traffic"]?.ToString();

                        if (!string.IsNullOrEmpty(title))
                        {
                            count++;
                            string displayText = $"{count}. {title}";

                            if (!string.IsNullOrEmpty(traffic))
                            {
                                displayText += $" ({traffic})";
                            }

                            lsbTrends.Items.Add(displayText);
                        }
                    }
                }
                else
                {
                    lsbTrends.Items.Add("The data format is not as expected.");
                    lsbTrends.Items.Add($"JSON scheme: {jsonData.ToString()}");
                }
            }
            catch (HttpRequestException ex)
            {
                lsbTrends.Items.Clear();
                lsbTrends.Items.Add($"Connection Error: {ex.Message}");
                MessageBox.Show($"An error occurred while connecting to the API.:\n{ex.Message}\n\nPlease check your internet connection and API subscription.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lsbTrends.Items.Clear();
                lsbTrends.Items.Add($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Exception: {ex}");
            }
        }
    }
}
