///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// FBUIMovieElementEntityData, declared in Contact, Incom, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IFBUIMovieElementEntityData :
		IUIElementEntityData
	{
		/// <summary>
		/// The type of FBUIMovieElementEntityData.Volume, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Contact.<br/>
		/// float: 'Float32' from Incom, Roboto, Walrus.<br/>
		/// </remarks>
		public union VolumeUnion(bool, float);

		/// <remarks>
		/// Movie: 'MovieTextureBaseAsset' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: none in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		IMovieTextureBaseAsset? Movie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Loop: 'Boolean' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: false in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		bool Loop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoStart: 'Boolean' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: false in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		bool AutoStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Preload: 'Boolean' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: false in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		bool Preload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fullscreen: 'Boolean' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: false in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		bool Fullscreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Volume: 'Boolean' in Contact, 'Float32' in Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: false in Contact, 1.0 in Incom, Roboto, Walrus.<br/>
		/// </remarks>
		VolumeUnion Volume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
