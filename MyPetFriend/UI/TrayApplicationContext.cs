namespace MyPetFriend.UI
{
    internal class TrayApplicationContext : ApplicationContext
    {
        private readonly NotifyIcon _notifyIcon;
        private readonly IServiceProvider _serviceProvider;

        public TrayApplicationContext(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Close", null, CloseApp);

            _notifyIcon = new()
            {
                Icon = new Icon("Icon/Icon.ico"),
                ContextMenuStrip = menu,
                Visible = true,
                Text = "My Pet Friend"
            };
        }

        private void CloseApp(object? sender, EventArgs e)
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            Application.ExitThread();
            //Environment.Exit(0);
        }
    }
}
