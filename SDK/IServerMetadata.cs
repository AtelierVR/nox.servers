namespace Nox.Servers {
	public interface IServerMetadata {
		/// <summary>Instance display name.</summary>
		public string Title { get; }

		/// <summary>Instance description, or null.</summary>
		public string Description { get; }

		/// <summary>URL to the instance icon, or null.</summary>
		public string Icon { get; }

		/// <summary>URL of the image the client shows behind its authentication card, or null.</summary>
		public string Background { get; }

		/// <summary>Contact info (email or URL), or null.</summary>
		public string Contact { get; }
	}
}
