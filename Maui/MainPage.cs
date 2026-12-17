namespace Maui
{
    public class MainPage : ContentPage
    {
        readonly Button _counterButton;
        int _count;
        readonly Image _photoImage;
        readonly Button _captureButton;
        readonly Button _uploadButton;
        string? _lastPhotoPath;
        static readonly HttpClient _httpClient = new HttpClient();

        public MainPage()
        {
            Title = "Home";

            var logo = new Image
            {
                Source = "dotnet_bot.png",
                HeightRequest = 185,
                Margin = new Thickness(0, 20, 0, 0),
                Aspect = Aspect.AspectFit
            };
            SemanticProperties.SetDescription(logo, "dot net bot riding a rocket");

            var headline = new Label
            {
                Text = "晚晴的第一個 iPhone App!"
            };
            headline.SetDynamicResource(VisualElement.StyleProperty, "Headline");
            SemanticProperties.SetHeadingLevel(headline, SemanticHeadingLevel.Level1);

            var subtitle = new Label
            {
                Text = "Welcome to \n.NET Multi-platform App UI"
            };
            subtitle.SetDynamicResource(VisualElement.StyleProperty, "SubHeadline");
            SemanticProperties.SetHeadingLevel(subtitle, SemanticHeadingLevel.Level2);
            SemanticProperties.SetDescription(subtitle, "Welcome to dot net Multi platform App U I");

            _counterButton = new Button
            {
                Text = "Click me",
                HorizontalOptions = LayoutOptions.Fill
            };
            SemanticProperties.SetHint(_counterButton, "Counts the number of times you click");
            _counterButton.Clicked += OnCounterClicked;

            _captureButton = new Button
            {
                Text = "拍名片",
                HorizontalOptions = LayoutOptions.Fill
            };
            _captureButton.Clicked += OnCaptureClicked;

            _uploadButton = new Button
            {
                Text = "上傳到電腦",
                HorizontalOptions = LayoutOptions.Fill
            };
            _uploadButton.Clicked += OnUploadClicked;

            _photoImage = new Image
            {
                HeightRequest = 220,
                Aspect = Aspect.AspectFit
            };

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Padding = new Thickness(30, 0),
                    Spacing = 25,
                    Children =
                    {       
                        logo,
                        headline,
                        subtitle,
                        _counterButton,
                        _captureButton,
                        _uploadButton,
                        _photoImage
                    }
                }
            };
        }

        void OnCounterClicked(object? sender, EventArgs e)
        {
            _count++;

            _counterButton.Text = _count == 1
                ? $"Clicked {_count} time"
                : $"Clicked {_count} times";

            SemanticScreenReader.Announce(_counterButton.Text);
        }
    
        async void OnCaptureClicked(object? sender, EventArgs e)
{
    try
    {
        if (!Microsoft.Maui.Media.MediaPicker.Default.IsCaptureSupported)
        {
            await DisplayAlertAsync("無法拍照", "這台裝置不支援拍照", "好");
            return;
        }

        var photo = await Microsoft.Maui.Media.MediaPicker.Default.CapturePhotoAsync();
        if (photo is null)
            return;

        var localPath = Path.Combine(
            Microsoft.Maui.Storage.FileSystem.CacheDirectory,
            photo.FileName);

        using (var sourceStream = await photo.OpenReadAsync())
        using (var localStream = File.OpenWrite(localPath))
        {
            await sourceStream.CopyToAsync(localStream);
        }

        _lastPhotoPath = localPath;
        _photoImage.Source = ImageSource.FromFile(localPath);
    }
    catch (Exception ex)
    {
        await DisplayAlertAsync("拍照失敗", ex.Message, "好");
    }
}

        async void OnUploadClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_lastPhotoPath) || !File.Exists(_lastPhotoPath))
            {
                await DisplayAlertAsync("尚未拍照", "請先拍照，再上傳到電腦", "好");
                return;
            }

            try
            {
                using var content = new MultipartFormDataContent();
                using var fileStream = File.OpenRead(_lastPhotoPath);
                using var streamContent = new StreamContent(fileStream);
                content.Add(streamContent, "file", Path.GetFileName(_lastPhotoPath));

                var response = await _httpClient.PostAsync("http://172.20.10.3:5050/upload", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlertAsync("上傳成功", "照片已上傳到電腦", "好");
                }
                else
                {
                    await DisplayAlertAsync("上傳失敗", $"伺服器回應 {(int)response.StatusCode}：{responseBody}", "好");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("上傳失敗", ex.Message, "好");
            }
        }

    }
}
