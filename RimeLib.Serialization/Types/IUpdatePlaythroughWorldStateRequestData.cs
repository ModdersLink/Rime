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
	/// UpdatePlaythroughWorldStateRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IUpdatePlaythroughWorldStateRequestData
	{
		/// <remarks>
		/// parameters: 'UpdatePlaythroughWorldStateQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { playthroughId: "" } in Contact.<br/>
		/// </remarks>
		IUpdatePlaythroughWorldStateQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// payload: 'WorldStateUpdateDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IWorldStateUpdateDto? payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
