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
	/// IntListData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, ValueType in Kingston.<br/>
	/// </remarks>
	public interface IIntListData
	{
		/// <summary>
		/// The type of IntListData.Value, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Glacier.<br/>
		/// ITweakableInt: 'TweakableInt' from Kingston.<br/>
		/// </remarks>
		public union ValueUnion(int, ITweakableInt);

		/// <remarks>
		/// Value: 'Int32' in Glacier, 'TweakableInt' in Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: 0 in Glacier, { SettingReference: { Item: null }, FallbackValue: 0 } in Kingston.<br/>
		/// </remarks>
		ValueUnion Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockIdentifier: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint UnlockIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
