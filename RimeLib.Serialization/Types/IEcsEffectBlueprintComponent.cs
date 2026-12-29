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
	/// EcsEffectBlueprintComponent, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsEffectBlueprintComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Effect: 'EffectBlueprint' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEffectBlueprint? Effect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtendableStoragePrototype: 'EcsPropertyBagEdit' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Exposed in FC25, Madden25.<br/>
		/// Default: { Values: null, EditType: 0 } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEcsPropertyBagEdit ExtendableStoragePrototype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoStart: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool AutoStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectParameters: 'EcsEffectBlueprintParameters' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { EmitterParameterVec: { x: 0.0, y: 0.0, z: 0.0 }, EmitterParameter4: 0.0, EmitterParameterVecAverage: 0.0, EmitterParameter3: 0.0, EmitterParameter2: 0.0, EmitterParameter1: 0.0, EmitterParameterVecDistance: 0.0 } in Dingo, { EmitterParameterVec: { X: 0.0, Y: 0.0, Z: 0.0 }, EmitterParameter3: 0.0, EmitterParameter4: 0.0, EmitterParameter1: 0.0, EmitterParameterVecAverage: 0.0, EmitterParameter2: 0.0, EmitterParameterVecDistance: 0.0 } in Dingo_1.0.32.5, { EmitterParameterVec: { x: 0.0, y: 0.0, z: 0.0 }, EmitterParameterVecDistance: 0.0, EmitterParameter1: 0.0, EmitterParameterVecAverage: 0.0, EmitterParameter4: 0.0, EmitterParameter2: 0.0, EmitterParameter3: 0.0 } in FC25, FC26, Madden25, Madden26, { EmitterParameterVec: { X: 0.0, Y: 0.0, Z: 0.0 }, EmitterParameter1: 0.0, EmitterParameterVecDistance: 0.0, EmitterParameter3: 0.0, EmitterParameterVecAverage: 0.0, EmitterParameter2: 0.0, EmitterParameter4: 0.0 } in Glacier.<br/>
		/// </remarks>
		IEcsEffectBlueprintParameters EffectParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
