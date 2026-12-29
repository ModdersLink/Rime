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
	/// ActiveCameraAttachData, declared in Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IActiveCameraAttachData :
		IEntityAttachData
	{
		/// <remarks>
		/// LocalPlayerId: 'LocalPlayerId' in Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Morrison.<br/>
		/// Default: 0 in Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		LocalPlayerId LocalPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
