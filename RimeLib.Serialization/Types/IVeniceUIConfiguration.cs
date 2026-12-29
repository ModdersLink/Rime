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
	/// VeniceUIConfiguration, declared in Casablanca, DAI, Havana, Kingston, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
	/// Default of Asset.Name: "VeniceUI" in Casablanca, DAI, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IVeniceUIConfiguration :
		IAsset
	{
		/// <remarks>
		/// MinTimeBetweenSaves: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Kingston.<br/>
		/// </remarks>
		float MinTimeBetweenSaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaveWaitAfterRenderApply: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Kingston.<br/>
		/// </remarks>
		float SaveWaitAfterRenderApply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MetaDataAssetPath: 'CString' in Venice.<br/>
		/// Flags: LayoutImmutable in Venice.<br/>
		/// Default: "" in Venice.<br/>
		/// </remarks>
		string MetaDataAssetPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
