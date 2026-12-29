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
	/// WorldAnchorCollationSystemAsset, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWorldAnchorCollationSystemAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Categories: 'WorldAnchorCollationCategory[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IWorldAnchorCollationCategory?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
