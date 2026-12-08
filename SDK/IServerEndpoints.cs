namespace Nox.Servers {
	public interface IServerEndpoints {
		/// <summary>URL of the /.well-known/nox document.</summary>
		public string WellKnown { get; }

		/// <summary>WebFinger template URL with {uri} placeholder.</summary>
		public string Webfinger { get; }

		/// <summary>NodeInfo links document URL.</summary>
		public string Nodeinfo { get; }

		/// <summary>Address of the rules (terms of service) document, or null.</summary>
		public string Rules { get; }

		/// <summary>Address of the terms of service document, or null.</summary>
		public string Terms { get; }

		/// <summary>Address of the privacy policy document, or null.</summary>
		public string Privacy { get; }

		/// <summary>Address of the server configuration answer, or null.</summary>
		public string Config { get; }
	}
}
