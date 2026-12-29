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
	/// MESoldierCameraComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMESoldierCameraComponentData :
		ISoldierCameraComponentData
	{
		/// <remarks>
		/// CameraBinding: 'MESoldierCameraComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { DisableCombatCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CinebotCameraAimingYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CinebotCameraAimingPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CinebotCameraAimingRoll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		new IMESoldierCameraComponentBinding CameraBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraModeTable: 'CameraModeTable' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICameraModeTable? CameraModeTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeciesProvider: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? SpeciesProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
