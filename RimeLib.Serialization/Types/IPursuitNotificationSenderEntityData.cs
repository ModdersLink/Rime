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
	/// PursuitNotificationSenderEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IPursuitNotificationSenderEntityData :
		IBaseRaceNotificationSenderEntityData
	{
		/// <remarks>
		/// MessageType: 'PursuitNotificationTypes' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		PursuitNotificationTypes MessageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
