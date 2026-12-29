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
	/// CustomizationItemData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ICustomizationItemData :
		IRaceItemData
	{
		/// <remarks>
		/// PerformanceModifier: 'RaceVehiclePerformanceModifierData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IRaceVehiclePerformanceModifierData? PerformanceModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshBlueprintPermutations: 'MeshBlueprintPermutation[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IMeshBlueprintPermutation> MeshBlueprintPermutations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformanceModifierIndex: 'UInt32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		uint PerformanceModifierIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsesItemConstraints: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool UsesItemConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPlayerFacing: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: true in Excalibur, Roboto.<br/>
		/// </remarks>
		bool IsPlayerFacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WideCollision: 'Boolean' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: false in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		bool WideCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshGuids: 'Guid[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<Guid> MeshGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
