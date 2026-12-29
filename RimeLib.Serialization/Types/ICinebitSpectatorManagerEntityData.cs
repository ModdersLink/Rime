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
	/// CinebitSpectatorManagerEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICinebitSpectatorManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// POICategory: 'CinebitSpectatorPOICategory' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 2 in Incom.<br/>
		/// </remarks>
		CinebitSpectatorPOICategory POICategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Camera: 'CinebitSpectatorCameraData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitSpectatorCameraData? Camera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// POITargetHandler: 'POICinebitSpectatorTargetHandlerData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IPOICinebitSpectatorTargetHandlerData? POITargetHandler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraTargetHandler: 'CameraCinebitSpectatorTargetHandlerData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICameraCinebitSpectatorTargetHandlerData? CameraTargetHandler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
