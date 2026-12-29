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
	/// MeshVariationResolveRules, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IMeshVariationResolveRules :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MeshVariationResolveTiers: 'MeshVariationResolveTier[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IMeshVariationResolveTier> MeshVariationResolveTiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
