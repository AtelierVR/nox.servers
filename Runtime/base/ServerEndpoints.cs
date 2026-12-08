using System;
using System.Collections.Generic;

namespace Nox.Servers.Runtime.Base {
	[Serializable]
	public class ServerEndpoints : Dictionary<string, string>, IServerEndpoints {
		private ServerEndpoints(IDictionary<string, string> dictionary) : base(dictionary) { }

		public string WellKnown
			=> TryGetValue("wellknown", out var v)
				? v
				: null;

		public string Webfinger
			=> TryGetValue("webfinger", out var v)
				? v
				: null;

		public string Nodeinfo
			=> TryGetValue("nodeinfo", out var v)
				? v
				: null;

		public string Rules
			=> TryGetValue("rules", out var v)
				? v
				: null;

		public string Terms
			=> TryGetValue("terms", out var v)
				? v
				: null;

		public string Privacy
			=> TryGetValue("privacy", out var v)
				? v
				: null;

		public string Config
			=> TryGetValue("configs", out var v)
				? v
				: null;

		public static ServerEndpoints From(Dictionary<string, string> dict)
			=> dict != null
				? new ServerEndpoints(dict)
				: null;
	}
}
