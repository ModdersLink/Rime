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
	/// UIVeniceResourceTable, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIVeniceResourceTable :
		IUIResourceTable
	{
		/// <remarks>
		/// UIStateAtlas: 'UIStateTextureAtlas' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Atlas: null, TextureLookups: null } in DAI.<br/>
		/// </remarks>
		IUIStateTextureAtlas UIStateAtlas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIStateTextures: 'NonAtlasedTextureResourceEntry[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<INonAtlasedTextureResourceEntry> UIStateTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionscriptLibrary: 'UIAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IUIAsset? ActionscriptLibrary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
