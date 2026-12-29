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
	/// EcsCharacterSimulationComponent, declared in Beyond, Excalibur, FC26, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IEcsCharacterSimulationComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Shapes: 'CharacterShapeData[]' in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ICharacterShapeData> Shapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterMass: 'Float32' in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Blittable in FC26, Glacier.<br/>
		/// Default: 100.0 in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
		/// </remarks>
		float CharacterMass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushableObjectMass: 'Float32' in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Blittable in FC26, Glacier.<br/>
		/// Default: 100.0 in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
		/// </remarks>
		float PushableObjectMass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterPose: 'FBCharacterPoseType' in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Blittable in FC26, Glacier.<br/>
		/// Default: 475999738 in Beyond, Excalibur, FC26, Glacier, Morrison.<br/>
		/// </remarks>
		FBCharacterPoseType CharacterPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
