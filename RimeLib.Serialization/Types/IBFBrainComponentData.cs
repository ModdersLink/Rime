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
	/// BFBrainComponentData, declared in Glacier, Havana, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Havana, Warsaw.<br/>
	/// </remarks>
	public interface IBFBrainComponentData :
		IBrainComponentData,
		IGameComponentData
	{
		/// <remarks>
		/// TargetPositionOverride: 'Vec3' in Havana, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Havana, Warsaw.<br/>
		/// </remarks>
		IVec3 TargetPositionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Suppression: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 0.0 in Havana, Warsaw.<br/>
		/// </remarks>
		float Suppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldFire: 'Boolean' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: false in Havana, Warsaw.<br/>
		/// </remarks>
		bool HoldFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchAreaDisabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool SearchAreaDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeTacticDisabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool ChargeTacticDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverTacticDisabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool CoverTacticDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatRepositionTacticDisabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool CombatRepositionTacticDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
