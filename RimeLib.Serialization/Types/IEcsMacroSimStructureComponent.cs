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
	/// EcsMacroSimStructureComponent, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsMacroSimStructureComponent :
		IEcsComponent
	{
		/// <remarks>
		/// MacroSimProperties: 'MacroSimProperties' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { MassBias: 0.5, _field_0x5f39579f: 0.0, _field_0x95b6d9d0: 0.0, MaxAngularImpulse: 0.1, MaxImpulse: 0.1, Stiffness: 0.0, CollisionCullingMode: 0, EnablePlasticity: false } in Dingo, { Stiffness: 0.0, MaxLinearDeformation: 0.0, MaxAngularDeformation: 0.0, MaxImpulse: 0.1, CollisionCullingMode: 0, MaxAngularImpulse: 0.1, MassBias: 0.5, EnablePlasticity: false } in Dingo_1.0.32.5, { MassBias: 0.5, MaxImpulse: 0.1, Stiffness: 0.0, MaxLinearDeformation: 0.0, CollisionCullingMode: 0, MaxAngularImpulse: 0.1, MaxAngularDeformation: 0.0, EnablePlasticity: false } in FC25, FC26, Madden25, Madden26, { MassBias: 0.5, MaxImpulse: 0.1, MaxAngularDeformation: 0.0, CollisionCullingMode: 0, Stiffness: 0.0, MaxAngularImpulse: 0.1, MaxLinearDeformation: 0.0, EnablePlasticity: false } in Glacier.<br/>
		/// </remarks>
		IMacroSimProperties MacroSimProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
