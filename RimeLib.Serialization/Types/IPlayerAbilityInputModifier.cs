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
	/// PlayerAbilityInputModifier, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Walrus, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IPlayerAbilityInputModifier
	{
		/// <summary>
		/// The type of PlayerAbilityInputModifier.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ActionUnion(int, EntryInputAction);

		/// <remarks>
		/// Action: 'Int32' in Casablanca, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 899534898 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Float32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutoffTime: 'PlayerAbilityInputModifierTime' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { Min: 0.0, Max: -1.0 } in Casablanca, Kingston, Walrus, { Max: -1.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IPlayerAbilityInputModifierTime CutoffTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyInputModifiersDuringActive: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool ApplyInputModifiersDuringActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyInputModifiersDuringActivation: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool ApplyInputModifiersDuringActivation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyInputModifiersDuringRecharging: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool ApplyInputModifiersDuringRecharging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyInputModifiersDuringReady: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool ApplyInputModifiersDuringReady
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
