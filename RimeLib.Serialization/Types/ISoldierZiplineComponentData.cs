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
	/// SoldierZiplineComponentData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface ISoldierZiplineComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AimingConstraints: 'AimingConstraintsData' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in Havana.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'ZiplineBinding' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { OnZipLine: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZiplineCatch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana.<br/>
		/// </remarks>
		IZiplineBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAttachPoseType: 'CharacterPoseType' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		CharacterPoseType AutoAttachPoseType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrolleyMesh: 'ObjectBlueprint' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IObjectBlueprint? TrolleyMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
