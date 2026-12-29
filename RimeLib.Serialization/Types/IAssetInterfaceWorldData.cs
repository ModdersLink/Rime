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
	/// AssetInterfaceWorldData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAssetInterfaceWorldData :
		ISubWorldDataComponent
	{
		/// <remarks>
		/// FBAntAssetsInterface: 'AntRef' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { AssetRef: null } in FC25, FC26.<br/>
		/// </remarks>
		IAntRef FBAntAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomChooserPolicyAssets: 'AntRef[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IAntRef> RandomChooserPolicyAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
