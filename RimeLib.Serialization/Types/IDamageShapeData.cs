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
	/// DamageShapeData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IDamageShapeData :
		IGameDataContainer
	{
		/// <remarks>
		/// Buff: 'BuffData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IBuffData? Buff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerMethod: 'DamageShapeTriggerMethod' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		DamageShapeTriggerMethod TriggerMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Packed: 0 } in PVZGW3.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
