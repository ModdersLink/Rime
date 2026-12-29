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
	/// LoadInventoryParticipantStateEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface ILoadInventoryParticipantStateEntityData :
		IParticipantStateEntityData,
		ISyncedParticipantStateEntityData
	{
		/// <remarks>
		/// RetryUntilSuccess: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool RetryUntilSuccess
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
