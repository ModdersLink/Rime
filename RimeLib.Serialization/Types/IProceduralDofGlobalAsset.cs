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
	/// ProceduralDofGlobalAsset, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IProceduralDofGlobalAsset :
		IAsset
	{
		/// <summary>
		/// The type of ProceduralDofGlobalAsset.Apertures, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITextureBaseAsset?&gt;: 'TextureBaseAsset[]' from Contact.<br/>
		/// IList&lt;ITextureAsset?&gt;: 'TextureAsset[]' from DAI.<br/>
		/// </remarks>
		public union AperturesUnion(IList<ITextureBaseAsset?>, IList<ITextureAsset?>);

		/// <remarks>
		/// ProceduralSettings: 'ProceduralDofParameterSet[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IProceduralDofParameterSet> ProceduralSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackSettings: 'DofParameters' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// Default: { FocusDistance: 2.0, Filter: 4, DofMaxBlur: 1.5, DofNearEnd: 2.0, DofNearStart: 1.0, DofFarStart: 1.0, DofFarEnd: 30.0, Aperture: null } in Contact, DAI.<br/>
		/// </remarks>
		IDofParameters FallbackSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Apertures: 'TextureBaseAsset[]' in Contact, 'TextureAsset[]' in DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		AperturesUnion Apertures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
