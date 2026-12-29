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
	/// SpecialMoveFeature, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISpecialMoveFeature
	{
		/// <summary>
		/// The type of SpecialMoveFeature.HoldDown_SpecialMoveAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union HoldDown_SpecialMoveActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of SpecialMoveFeature.Toggle_SpecialMoveAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union Toggle_SpecialMoveActionUnion(int, EntryInputAction);

		/// <remarks>
		/// HoldDown_SpecialMoveAction: 'Int32' in Casablanca, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 899534898 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		HoldDown_SpecialMoveActionUnion HoldDown_SpecialMoveAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Toggle_SpecialMoveAction: 'Int32' in Casablanca, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 899534898 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		Toggle_SpecialMoveActionUnion Toggle_SpecialMoveAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
