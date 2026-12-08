using System;
using Nox.CCK.Mods.Cores;
using Nox.CCK.Mods.Events;
using Nox.CCK.Mods.Initializers;
using Nox.CCK.Utils;
using Nox.Network;
using Nox.Servers.Runtime.Clients;
using Nox.UI;
using Nox.Users;

namespace Nox.Servers.Runtime {
	public class Client : IClientModInitializer {
		internal static IUiAPI UiAPI
			=> Instance.CoreAPI.ModAPI
				.GetMod("ui")
				.GetInstance<IUiAPI>();

		internal static IUserAPI UserAPI
			=> Instance.CoreAPI.ModAPI
				.GetMod("users")
				.GetInstance<IUserAPI>();

		internal static INetworkAPI NetworkAPI
			=> Instance.CoreAPI.ModAPI
				.GetMod("network")
				.GetInstance<INetworkAPI>();

		public static T GetAsset<T>(ResourceIdentifier path) where T : UnityEngine.Object
			=> Instance.CoreAPI.AssetAPI.GetAsset<T>(path);

		private EventSubscription[] _events = Array.Empty<EventSubscription>();
		private uint[]              _documents = Array.Empty<uint>();

		internal static Client Instance;
		internal IClientModCoreAPI CoreAPI;

		public void OnInitializeClient(IClientModCoreAPI api) {
			Instance = this;
			CoreAPI = api;

			var documents = UiAPI?.Documents;

			if (documents != null)
				_documents = new[] {
					documents.Register(HostWidget.Generator())
				};
		}

		public void OnDisposeClient() {
			foreach (var document in _documents)
				UiAPI?.Documents?.Unregister(document);

			_documents = Array.Empty<uint>();

			foreach (var e in _events)
				CoreAPI.EventAPI.Unsubscribe(e);
			_events = Array.Empty<EventSubscription>();
			CoreAPI = null;
			Instance = null;
		}
	}
}
