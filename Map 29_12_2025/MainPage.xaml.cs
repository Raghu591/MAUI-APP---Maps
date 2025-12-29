using Android.Webkit;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps; 
using Microsoft.Maui.Devices.Sensors;

namespace Map_29_12_2025
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            LoadMap();
            
        }

        private async void LoadMap()
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status != PermissionStatus.Granted)
                return;

            var location = await Geolocation.GetLastKnownLocationAsync()
                           ?? await Geolocation.GetLocationAsync(
                               new GeolocationRequest(GeolocationAccuracy.Medium));

            if (location == null)
                return;

            var center = new Location(location.Latitude, location.Longitude);

            MyMap.MoveToRegion(
                MapSpan.FromCenterAndRadius(center, Distance.FromKilometers(1)));

            MyMap.Pins.Add(new Pin
            {
                Label = "You are here",
                Location = center,
                Type = PinType.Place
            });
        }

        private async Task PermitionRequest()
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location == null)
                {
                    location = new Location(17.3850, 78.4867); // fallback
                }

                // Move camera
                MyMap.MoveToRegion(
                    MapSpan.FromCenterAndRadius(
                        location,
                        Distance.FromKilometers(1)));

                // Add pin
                MyMap.Pins.Add(new Pin
                {
                    Label = "Current Location",
                    Address = "You are here",
                    Location = location,
                    Type = PinType.Place
                });
                //var map = new Microsoft.Maui.Controls.Maps.Map(MapSpan.FromCenterAndRadius(
                //new Location(37.7749, -122.4194), Distance.FromMiles(5)))
                //{
                //    IsShowingUser = false,
                //    VerticalOptions = LayoutOptions.FillAndExpand
                //};

                //Content = new Grid
                //{
                //    Children = { map }
                //};

            }
        }
            //private void OnCounterClicked(object? sender, EventArgs e)
            //{
            //    count++;

            //    if (count == 1)
            //        CounterBtn.Text = $"Clicked {count} time";
            //    else
            //        CounterBtn.Text = $"Clicked {count} times";

            //    SemanticScreenReader.Announce(CounterBtn.Text);
            //} 
        }
}
