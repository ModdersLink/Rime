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
	/// AbilityCategoryInputMapping, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Walrus, ValueType in Kingston.<br/>
	/// </remarks>
	public interface IAbilityCategoryInputMapping
	{
		/// <summary>
		/// The type of AbilityCategoryInputMapping.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// </remarks>
		public union ActionUnion(int, EntryInputAction);

		/// <remarks>
		/// Category: 'PlayerAbilityCategory' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus, none in Kingston.<br/>
		/// Default: 31 in Casablanca, Walrus.<br/>
		/// </remarks>
		IPlayerAbilityCategory? Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'Int32' in Casablanca, Walrus, 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 899534898 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutoffTime: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float CutoffTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutoffTimeMode: 'AbilityInputCutoffTimeMode' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		AbilityInputCutoffTimeMode CutoffTimeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleCutoffTimeMode: 'AbilityInputCutoffTimeMode' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		AbilityInputCutoffTimeMode CycleCutoffTimeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleCutoffTime: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float CycleCutoffTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleAction: 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 899534898 in Kingston.<br/>
		/// </remarks>
		EntryInputAction CycleAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
