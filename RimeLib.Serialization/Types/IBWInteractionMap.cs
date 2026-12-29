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
	/// BWInteractionMap, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of SystemSettings.Name: "BWInteractionMap" in DAI.<br/>
	/// </remarks>
	public interface IBWInteractionMap :
		ISystemSettings
	{
		/// <remarks>
		/// InteractionData: 'BWInteractionData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IBWInteractionData> InteractionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
