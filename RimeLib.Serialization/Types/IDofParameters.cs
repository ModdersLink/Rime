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
	/// DofParameters, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface IDofParameters
	{
		/// <summary>
		/// The type of DofParameters.Aperture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Contact.<br/>
		/// ITextureAsset?: 'TextureAsset' from DAI.<br/>
		/// </remarks>
		public union ApertureUnion(ITextureBaseAsset?, ITextureAsset?);

		/// <remarks>
		/// FocusDistance: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 2.0 in Contact, DAI.<br/>
		/// </remarks>
		float FocusDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filter: 'BlurFilter' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 4 in Contact, DAI.<br/>
		/// </remarks>
		BlurFilter Filter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofMaxBlur: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 1.5 in Contact, DAI.<br/>
		/// </remarks>
		float DofMaxBlur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofNearEnd: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 2.0 in Contact, DAI.<br/>
		/// </remarks>
		float DofNearEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofNearStart: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 1.0 in Contact, DAI.<br/>
		/// </remarks>
		float DofNearStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofFarStart: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 1.0 in Contact, DAI.<br/>
		/// </remarks>
		float DofFarStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofFarEnd: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 30.0 in Contact, DAI.<br/>
		/// </remarks>
		float DofFarEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Aperture: 'TextureBaseAsset' in Contact, 'TextureAsset' in DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ApertureUnion Aperture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
