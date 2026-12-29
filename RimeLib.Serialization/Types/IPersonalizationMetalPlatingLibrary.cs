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
	/// PersonalizationMetalPlatingLibrary, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationMetalPlatingLibrary :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Metals: 'PersonalizationMetalPlating[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationMetalPlating?> Metals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
