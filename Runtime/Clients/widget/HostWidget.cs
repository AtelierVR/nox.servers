using Nox.UI.Declarative;
using Nox.UI.Widgets;
using UnityEngine;

namespace Nox.Servers.Runtime.Clients {
	public class HostWidget : IWidgetDocument {
		public static string GetDefaultPath()
			=> "host";

		public static IWidgetGenerator Generator()
			=> new WidgetGenerator(
				context => string.IsNullOrEmpty(Address)
					? null
					: new HostWidget(context)
			);

		private readonly IContext _context;

		public HostWidget(IContext context)
			=> _context = context;

		public static string Address
			=> (Client.UserAPI?.Current)?.Server;

		public string Path
			=> GetDefaultPath();

		public Vector2Int Size
			=> Vector2Int.one;

		public int Priority
			=> 70;

		public INode Root
			=> UiWidgetCard.Action("icons/host.png", OnClick);

		private void OnClick()
			=> _context?.Tab?.Navigate(
				ServerPage.GetStaticKey(),
				("address", Address)
			);
	}
}
