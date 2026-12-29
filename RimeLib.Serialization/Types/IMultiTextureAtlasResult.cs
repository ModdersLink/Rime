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
	/// MultiTextureAtlasResult, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMultiTextureAtlasResult :
		IAsset
	{
		/// <remarks>
		/// OnDemandTextures: 'OnDemandTextureInfo[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IOnDemandTextureInfo> OnDemandTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubAtlases: 'MultiTextureAtlasPart[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMultiTextureAtlasPart> SubAtlases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
