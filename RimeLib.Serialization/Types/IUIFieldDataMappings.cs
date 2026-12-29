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
	/// UIFieldDataMappings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IUIFieldDataMappings :
		IAsset
	{
		/// <remarks>
		/// DataMappings: 'UIFieldDataMappingPair[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IUIFieldDataMappingPair> DataMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
