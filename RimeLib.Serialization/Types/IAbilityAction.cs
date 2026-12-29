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
	/// AbilityAction, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Walrus, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAbilityAction
	{
		/// <summary>
		/// The type of AbilityAction.Action, which differs between games.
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
		/// CutoffTime: 'Float32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float CutoffTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutoffTimeMode: 'AbilityInputCutoffTimeMode' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		AbilityInputCutoffTimeMode CutoffTimeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
