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
	/// PoiFilterAsset, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IPoiFilterAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Filter: 'PoiFilter' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { Tags: null, PerformOppositeActionAsDefault: false, Include: false } in Roboto.<br/>
		/// </remarks>
		IPoiFilter Filter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
