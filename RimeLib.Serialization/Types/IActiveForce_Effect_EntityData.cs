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
	/// ActiveForce_Effect_EntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IActiveForce_Effect_EntityData :
		IEntityData
	{
		/// <remarks>
		/// EffectAsset: 'ActiveForce_Effect_Asset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IActiveForce_Effect_Asset? EffectAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectSetup: 'ActiveForce_Effect_Setup' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StartPos: 0, Priority: 0, Group: 0, LRumble: 1, RRumble: 2, LTrigger: 3, RTrigger: 4, Modifier: 0, Strength: 1.0, Repeats: false } in Contact.<br/>
		/// </remarks>
		IActiveForce_Effect_Setup EffectSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Strength: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float Strength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SilentSuffix: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int SilentSuffix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledFromStart: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool EnabledFromStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
