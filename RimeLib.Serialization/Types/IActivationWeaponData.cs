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
	/// ActivationWeaponData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IActivationWeaponData :
		IStarshipWeaponData
	{
		/// <remarks>
		/// LocalActivationEffect: 'StarshipWeaponEffectData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null } in Incom.<br/>
		/// </remarks>
		IStarshipWeaponEffectData LocalActivationEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoteActivationEffect: 'StarshipWeaponEffectData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null } in Incom.<br/>
		/// </remarks>
		IStarshipWeaponEffectData RemoteActivationEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAffectorInputsOnSelf: 'ApplyAffectorInput[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IApplyAffectorInput?> ApplyAffectorInputsOnSelf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAffectorInputsOnTargets: 'ApplyAffectorInput[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IApplyAffectorInput?> ApplyAffectorInputsOnTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveAffectorsOnDeactivate: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool RemoveAffectorsOnDeactivate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
