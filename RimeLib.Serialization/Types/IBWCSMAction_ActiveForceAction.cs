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
	/// BWCSMAction_ActiveForceAction, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBWCSMAction_ActiveForceAction :
		IBWCSMAction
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
		/// LocalPlayerCSMActionOnly: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool LocalPlayerCSMActionOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
