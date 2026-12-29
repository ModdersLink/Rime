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
	/// ProceduralAwareness2InternalTargetComponentData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IProceduralAwareness2InternalTargetComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// InternalTargetPosition: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec3 InternalTargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'ProceduralAwareness2InternalTargetComponentBinding' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { TargetPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana.<br/>
		/// </remarks>
		IProceduralAwareness2InternalTargetComponentBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
